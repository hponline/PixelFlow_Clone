using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// LevelCreatorWindow içindeki turret kartlarını (board) çizer ve sürükle-bırak girdisini işler.
///   - Kart gövdesinden sürükle : sıra değiştir (id sırası oyundaki sıradır)
///   - Porttan başka karta sürükle : link kur
///   - Tıkla : seç (partner vurgulanır, link çizgisi çizilir)
///   - Kilit ikonu : Locked / Unlocked
///   - Sağ tık : Unlink, Lock/Unlock
/// Veri değişiklikleri TurretDraftOps üzerinden yapılır. Editor-only.
/// </summary>
public class TurretBoardView
{
    enum DragMode { None, Pending, Reorder, Link, LockPress }

    const string HelpText =
        "Porttan (kartın sağ alt dairesi) başka karta sürükle: link  |  Kart gövdesinden sürükle: sıra değiştir  |  " +
        "Tıkla: seç  |  Kilit ikonu: Locked/Unlocked  |  Sağ tık: Unlink  |  Esc: sürüklemeyi iptal";

    const int BoardColumns = 3;
    const float CardHeight = 80f;
    const float MinCardWidth = 72f;
    const float MaxCardWidth = 160f;
    const float CardGap = 8f;
    const float HitSize = 18f;      // port ve kilit tıklama alanı
    const float PortRadius = 6f;
    const float EdgeMargin = 4f;
    const float DragThreshold = 4f;
    const float ViewPadding = 28f;  // scrollbar + kenar boşluğu payı
    const float DimAlpha = 0.3f;
    const float GhostAlpha = 0.85f;

    static readonly Color LockedColor = new Color(0.9f, 0.28f, 0.31f);
    static readonly Color PartnerColor = new Color(1f, 0.85f, 0.3f);
    static readonly Color HoverTargetColor = new Color(0.3f, 0.85f, 0.4f);
    static readonly Color MarkerColor = new Color(0.25f, 0.6f, 1f);
    static readonly Color LineColor = new Color(1f, 0.85f, 0.3f);
    static readonly Color DarkText = new Color(0.1f, 0.1f, 0.1f);

    // --- Seçim / filtre ---
    int selectedIndex = -1;
    readonly HashSet<TileType> filter = new();

    // --- Sürükleme ---
    DragMode dragMode = DragMode.None;
    int dragIndex = -1;
    Vector2 dragStart;
    Vector2 mousePos;

    // --- Frame başına layout ---
    Rect boardArea;
    float cardWidth = MinCardWidth;
    EditorWindow host;

    // --- Stiller / ikon ---
    GUIStyle idStyle, ammoStyle, badgeStyle, lockFallbackStyle;
    GUIContent lockIcon;

    /// <summary>Grid veya turret listesi yeniden üretildiğinde çağrılır.</summary>
    public void Reset()
    {
        selectedIndex = -1;
        filter.Clear();
        EndDrag();
    }

    public void Draw(List<TurretDraft> drafts, Func<TileType, Color> colorOf, EditorWindow hostWindow)
    {
        if (drafts == null)
            return;

        host = hostWindow;
        EnsureStyles();
        SanitizeState(drafts.Count);

        int lockedCount = drafts.Count(d => d.State == TurretUnlockState.Locked);
        EditorGUILayout.LabelField($"Turretler ({drafts.Count})", EditorStyles.boldLabel);
        EditorGUILayout.LabelField(
            $"{TurretDraftOps.CountLinkedPairs(drafts)} linkli çift · {lockedCount} Locked", EditorStyles.miniLabel);
        DrawFilterRow(drafts, colorOf);
        EditorGUILayout.HelpBox(HelpText, MessageType.None);

        if (drafts.Count == 0)
            return;

        int controlId = GUIUtility.GetControlID(FocusType.Passive);

        float usableWidth = EditorGUIUtility.currentViewWidth - ViewPadding;
        cardWidth = Mathf.Clamp((usableWidth - CardGap * (BoardColumns - 1)) / BoardColumns, MinCardWidth, MaxCardWidth);
        float boardWidth = BoardColumns * cardWidth + (BoardColumns - 1) * CardGap;
        int rows = Mathf.CeilToInt(drafts.Count / (float)BoardColumns);
        float height = rows * CardHeight + (rows - 1) * CardGap;
        boardArea = GUILayoutUtility.GetRect(boardWidth, height);

        Event e = Event.current;

        // Mouse up kaçırıldıysa (pencere dışı vb.) takılı kalmış sürüklemeyi bırak
        if (e.type == EventType.Repaint && dragMode != DragMode.None && GUIUtility.hotControl != controlId)
            EndDrag();

        HandleInput(e, controlId, drafts);

        if (e.type == EventType.Repaint)
            Paint(drafts, colorOf);
    }

    #region Filter

    void DrawFilterRow(List<TurretDraft> drafts, Func<TileType, Color> colorOf)
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Filtre", GUILayout.Width(36));

        foreach (TileType color in drafts.Select(d => d.Color).Distinct().OrderBy(c => c))
        {
            Rect r = GUILayoutUtility.GetRect(20f, 20f, GUILayout.Width(20f), GUILayout.Height(20f));

            if (GUI.Button(r, new GUIContent(string.Empty, color.ToString())))
            {
                if (!filter.Remove(color))
                    filter.Add(color);
            }

            if (Event.current.type == EventType.Repaint)
            {
                EditorGUI.DrawRect(Expand(r, -3f), colorOf(color));
                if (filter.Contains(color))
                    DrawOutline(r, 2f, Color.white);
            }
        }

        GUILayout.FlexibleSpace();

        // Buton sayısı event'ler arasında sabit kalsın diye gizlenmez, devre dışı bırakılır
        using (new EditorGUI.DisabledScope(filter.Count == 0))
        {
            if (GUILayout.Button("Temizle", GUILayout.Width(60f)))
                filter.Clear();
        }

        EditorGUILayout.EndHorizontal();
    }

    #endregion

    #region Input

    void HandleInput(Event e, int controlId, List<TurretDraft> drafts)
    {
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape && dragMode != DragMode.None)
        {
            CancelDrag(controlId);
            e.Use();
            return;
        }

        switch (e.GetTypeForControl(controlId))
        {
            case EventType.MouseDown:
                OnMouseDown(e, controlId, drafts.Count);
                break;

            case EventType.MouseDrag:
                OnMouseDrag(e, controlId);
                break;

            case EventType.MouseUp:
                OnMouseUp(e, controlId, drafts);
                break;

            case EventType.ContextClick:
                OnContextClick(e, drafts);
                break;
        }
    }

    void OnMouseDown(Event e, int controlId, int count)
    {
        // Başka bir kontrol hot ise (ör. Export butonu basılıyken) araya girme
        bool otherControlHot = GUIUtility.hotControl != 0 && GUIUtility.hotControl != controlId;
        if (e.button != 0 || otherControlHot || !boardArea.Contains(e.mousePosition))
            return;

        int hit = HitCard(e.mousePosition, count);
        if (hit == -1)
        {
            selectedIndex = -1;
            host.Repaint();
            e.Use();
            return;
        }

        Rect card = CardRect(hit);
        dragIndex = hit;
        dragStart = e.mousePosition;
        mousePos = e.mousePosition;

        if (PortRect(card).Contains(e.mousePosition))
            dragMode = DragMode.Link;
        else if (LockRect(card).Contains(e.mousePosition))
            dragMode = DragMode.LockPress;
        else
            dragMode = DragMode.Pending;

        GUIUtility.hotControl = controlId;
        e.Use();
        host.Repaint();
    }

    void OnMouseDrag(Event e, int controlId)
    {
        if (GUIUtility.hotControl != controlId || dragMode == DragMode.None)
            return;

        mousePos = e.mousePosition;

        if (dragMode == DragMode.Pending && (mousePos - dragStart).sqrMagnitude >= DragThreshold * DragThreshold)
            dragMode = DragMode.Reorder;

        e.Use();
        host.Repaint();
    }

    void OnMouseUp(Event e, int controlId, List<TurretDraft> drafts)
    {
        // hotControl yalnızca bu board'a aitse okunur/yazılır; başka kontrolün hot durumuna dokunulmaz
        if (GUIUtility.hotControl != controlId)
            return;

        Vector2 pos = e.mousePosition;
        int count = drafts.Count;

        switch (dragMode)
        {
            case DragMode.Pending:
                {
                    // Tıklama: seç, seçili karta tekrar tıklayınca seçimi kaldır
                    selectedIndex = selectedIndex == dragIndex ? -1 : dragIndex;
                    break;
                }

            case DragMode.LockPress:
                {
                    if (LockRect(CardRect(dragIndex)).Contains(pos))
                        ToggleLock(drafts[dragIndex]);
                    break;
                }

            case DragMode.Link:
                {
                    int target = HitCard(pos, count);
                    if (target != -1 && target != dragIndex && TurretDraftOps.Link(drafts, dragIndex, target))
                        selectedIndex = dragIndex;
                    break;
                }

            case DragMode.Reorder:
                {
                    int fromIndex = dragIndex;
                    int insertIndex = GetInsertIndex(pos, count, out _);
                    if (TurretDraftOps.Move(drafts, fromIndex, insertIndex))
                        selectedIndex = insertIndex > fromIndex ? insertIndex - 1 : insertIndex;
                    break;
                }
        }

        EndDrag();
        GUIUtility.hotControl = 0;
        e.Use();
        host.Repaint();
    }

    void OnContextClick(Event e, List<TurretDraft> drafts)
    {
        if (!boardArea.Contains(e.mousePosition))
            return;

        int hit = HitCard(e.mousePosition, drafts.Count);
        if (hit == -1)
            return;

        TurretDraft draft = drafts[hit];
        var menu = new GenericMenu();

        if (draft.LinkedTo != -1)
        {
            menu.AddItem(new GUIContent("Unlink"), false, () =>
            {
                TurretDraftOps.Unlink(drafts, drafts.IndexOf(draft));
                host.Repaint();
            });
        }
        else
        {
            menu.AddDisabledItem(new GUIContent("Unlink"));
        }

        menu.AddItem(new GUIContent(draft.State == TurretUnlockState.Locked ? "Unlock" : "Lock"), false, () =>
        {
            ToggleLock(draft);
            host.Repaint();
        });

        menu.ShowAsContext();
        e.Use();
    }

    static void ToggleLock(TurretDraft draft)
    {
        draft.State = draft.State == TurretUnlockState.Locked
            ? TurretUnlockState.Unlocked
            : TurretUnlockState.Locked;
    }

    void SanitizeState(int count)
    {
        if (selectedIndex >= count)
            selectedIndex = -1;

        if (dragMode != DragMode.None && (dragIndex < 0 || dragIndex >= count))
            EndDrag();
    }

    void EndDrag()
    {
        dragMode = DragMode.None;
        dragIndex = -1;
    }

    void CancelDrag(int controlId)
    {
        EndDrag();
        if (GUIUtility.hotControl == controlId)
            GUIUtility.hotControl = 0;
        host.Repaint();
    }

    #endregion

    #region Layout helpers

    Rect CardRect(int index)
    {
        int col = index % BoardColumns;
        int row = index / BoardColumns;
        return new Rect(
            boardArea.x + col * (cardWidth + CardGap),
            boardArea.y + row * (CardHeight + CardGap),
            cardWidth,
            CardHeight);
    }

    static Rect PortRect(Rect card)
    {
        return new Rect(card.xMax - EdgeMargin - HitSize, card.yMax - EdgeMargin - HitSize, HitSize, HitSize);
    }

    static Rect LockRect(Rect card)
    {
        return new Rect(card.x + EdgeMargin, card.yMax - EdgeMargin - HitSize, HitSize, HitSize);
    }

    int HitCard(Vector2 pos, int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (CardRect(i).Contains(pos))
                return i;
        }
        return -1;
    }

    /// <summary>
    /// Fareye en yakın kartı bulur, farenin kartın sol/sağ yarısında olmasına göre
    /// ekleme boşluğu indeksini (0..count) döndürür. Boşluk ve kart dışı alanlarda da çalışır.
    /// </summary>
    int GetInsertIndex(Vector2 pos, int count, out Rect marker)
    {
        int nearest = 0;
        float best = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            float distance = (CardRect(i).center - pos).sqrMagnitude;
            if (distance < best)
            {
                best = distance;
                nearest = i;
            }
        }

        Rect r = CardRect(nearest);
        bool after = pos.x >= r.center.x;

        marker = after
            ? new Rect(r.xMax + 1f, r.y, 3f, r.height)
            : new Rect(r.x - 4f, r.y, 3f, r.height);

        return after ? nearest + 1 : nearest;
    }

    #endregion

    #region Painting

    void EnsureStyles()
    {
        if (idStyle != null)
            return;

        idStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 11,
            alignment = TextAnchor.UpperLeft,
            clipping = TextClipping.Clip,
            wordWrap = false
        };
        ammoStyle = new GUIStyle(idStyle) { fontSize = 20, alignment = TextAnchor.MiddleCenter };
        badgeStyle = new GUIStyle(idStyle) { fontSize = 10, alignment = TextAnchor.MiddleCenter };
        lockFallbackStyle = new GUIStyle(idStyle) { fontSize = 11, alignment = TextAnchor.MiddleCenter };
    }

    void Paint(List<TurretDraft> drafts, Func<TileType, Color> colorOf)
    {
        string[] labels = TurretDraftOps.BuildPairLabels(drafts);
        int partner = TurretDraftOps.GetPartnerIndex(drafts, selectedIndex);

        for (int i = 0; i < drafts.Count; i++)
        {
            Rect rect = CardRect(i);
            TurretDraft draft = drafts[i];

            bool filteredOut = filter.Count > 0 && !filter.Contains(draft.Color);
            bool dragSource = dragMode == DragMode.Reorder && i == dragIndex;
            float alpha = filteredOut || dragSource ? DimAlpha : 1f;

            DrawCard(rect, draft, colorOf(draft.Color), labels[i], alpha);

            if (i == selectedIndex)
                DrawOutline(Expand(rect, 2f), 2f, Color.white);
            else if (i == partner)
                DrawOutline(Expand(rect, 2f), 2f, PartnerColor);

            if (dragMode == DragMode.Link && i != dragIndex && rect.Contains(mousePos))
                DrawOutline(Expand(rect, 2f), 2f, HoverTargetColor);

            EditorGUIUtility.AddCursorRect(PortRect(rect), MouseCursor.Link);
            EditorGUIUtility.AddCursorRect(LockRect(rect), MouseCursor.Link);
        }

        // Seçili kartın partnerine link çizgisi
        if (selectedIndex != -1 && partner != -1 && dragMode != DragMode.Link)
            DrawLink(PortRect(CardRect(selectedIndex)).center, PortRect(CardRect(partner)).center, LineColor);

        // Link sürüklenirken kaynaktan fareye çizgi
        if (dragMode == DragMode.Link)
            DrawLink(PortRect(CardRect(dragIndex)).center, mousePos, LineColor);

        // Sıra sürüklenirken ekleme çizgisi + hayalet kart
        if (dragMode == DragMode.Reorder)
        {
            GetInsertIndex(mousePos, drafts.Count, out Rect marker);
            EditorGUI.DrawRect(marker, MarkerColor);

            Rect ghost = new Rect(
                mousePos.x - cardWidth * 0.5f,
                mousePos.y - CardHeight * 0.5f,
                cardWidth,
                CardHeight);
            TurretDraft dragged = drafts[dragIndex];
            DrawCard(ghost, dragged, colorOf(dragged.Color), labels[dragIndex], GhostAlpha);
        }
    }

    void DrawCard(Rect r, TurretDraft draft, Color background, string pairLabel, float alpha)
    {
        Color text = ContrastText(background);
        background.a = alpha;
        text.a = alpha;

        EditorGUI.DrawRect(r, background);

        if (draft.State == TurretUnlockState.Locked)
        {
            Color locked = LockedColor;
            locked.a = alpha;
            DrawOutline(r, 2f, locked);
        }

        idStyle.normal.textColor = text;
        GUI.Label(new Rect(r.x + 4f, r.y + 4f, r.width - 30f, 16f), $"#{draft.Id}", idStyle);

        ammoStyle.normal.textColor = text;
        GUI.Label(new Rect(r.x, r.y + 24f, r.width, 28f), draft.Ammo.ToString(), ammoStyle);

        DrawLockIcon(LockRect(r), text, draft.State == TurretUnlockState.Locked ? 1f : 0.35f);

        Color portFill = Color.white;
        portFill.a = alpha;
        Color portEdge = DarkText;
        portEdge.a = alpha;
        DrawDisc(PortRect(r).center, PortRadius, portFill, portEdge);

        if (pairLabel != null)
        {
            Vector2 center = new Vector2(r.xMax - 14f, r.y + 14f);
            Color badgeFill = PartnerColor;
            badgeFill.a = alpha;
            DrawDisc(center, 9f, badgeFill, portEdge);

            badgeStyle.normal.textColor = portEdge;
            GUI.Label(new Rect(center.x - 10f, center.y - 10f, 20f, 20f), pairLabel, badgeStyle);
        }
    }

    void DrawLockIcon(Rect r, Color tint, float alphaScale)
    {
        lockIcon ??= EditorGUIUtility.IconContent("InspectorLock");
        tint.a *= alphaScale;

        Texture icon = lockIcon != null ? lockIcon.image : null;
        if (icon != null)
        {
            Color previous = GUI.color;
            GUI.color = tint;
            GUI.DrawTexture(Expand(r, -2f), icon, ScaleMode.ScaleToFit);
            GUI.color = previous;
        }
        else
        {
            // Unity sürümünde ikon bulunamazsa harf ile göster
            lockFallbackStyle.normal.textColor = tint;
            GUI.Label(r, "L", lockFallbackStyle);
        }
    }

    static void DrawLink(Vector2 a, Vector2 b, Color color)
    {
        float bend = Mathf.Clamp(Vector2.Distance(a, b) * 0.5f, 30f, 120f);
        Vector3 start = a;
        Vector3 end = b;

        Color previous = Handles.color;
        Handles.color = color;
        Handles.DrawBezier(start, end, start + Vector3.right * bend, end + Vector3.left * bend, color, null, 3f);
        Handles.DrawSolidDisc(start, Vector3.forward, 4f);
        Handles.DrawSolidDisc(end, Vector3.forward, 4f);
        Handles.color = previous;
    }

    static void DrawDisc(Vector2 center, float radius, Color fill, Color outline)
    {
        Vector3 c = center;
        Color previous = Handles.color;

        Handles.color = fill;
        Handles.DrawSolidDisc(c, Vector3.forward, radius);
        Handles.color = outline;
        Handles.DrawWireDisc(c, Vector3.forward, radius);

        Handles.color = previous;
    }

    static void DrawOutline(Rect r, float thickness, Color color)
    {
        EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, thickness), color);
        EditorGUI.DrawRect(new Rect(r.x, r.yMax - thickness, r.width, thickness), color);
        EditorGUI.DrawRect(new Rect(r.x, r.y + thickness, thickness, r.height - 2f * thickness), color);
        EditorGUI.DrawRect(new Rect(r.xMax - thickness, r.y + thickness, thickness, r.height - 2f * thickness), color);
    }

    static Rect Expand(Rect r, float amount)
    {
        return new Rect(r.x - amount, r.y - amount, r.width + 2f * amount, r.height + 2f * amount);
    }

    /// <summary>WCAG göreli parlaklığa göre siyah veya beyaz yazı rengi seçer.</summary>
    static Color ContrastText(Color background)
    {
        float luminance =
            0.2126f * Mathf.GammaToLinearSpace(background.r) +
            0.7152f * Mathf.GammaToLinearSpace(background.g) +
            0.0722f * Mathf.GammaToLinearSpace(background.b);

        return luminance > 0.179f ? DarkText : Color.white;
    }

    #endregion
}