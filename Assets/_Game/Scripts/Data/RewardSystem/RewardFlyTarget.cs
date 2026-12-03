using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// HUD elemanýna eklenir. RewardFlyService'in ikonlarý uçuracaðý varýþ noktasýdýr.
/// Uçuþ sürerken sayacýn henüz göstermemesi gereken miktarý (Pending) tutar.
/// </summary>
public class RewardFlyTarget : MonoBehaviour
{
    static readonly List<RewardFlyTarget> Active = new();

    [SerializeField] IconType icon;
    [SerializeField] RectTransform anchor;          // boþsa kendi RectTransform'u
    [SerializeField] float punchStrength = 0.3f;

    Vector3 _baseScale;
    Tween _punch;

    public int Pending { get; private set; }
    public RectTransform Anchor => anchor != null ? anchor : (RectTransform)transform;
    public event Action PendingChanged;

    void Awake() => _baseScale = Anchor.localScale;

    void OnEnable() => Active.Add(this);

    void OnDisable()
    {
        Active.Remove(this);
        Pending = 0;

        if (_punch != null && _punch.IsActive())
        {
            _punch.Kill();
            if(_punch != null && _punch.IsActive()) _punch.Kill();
            _punch = null;
            Anchor.localScale = _baseScale;
        }
    }

    /// <summary>Ayný türde birden fazla hedef açýksa en son açýlan kazanýr.</summary>
    public static RewardFlyTarget Find(IconType icon)
    {
        for (int i = Active.Count - 1; i >= 0; i--)
            if (Active[i].icon == icon) return Active[i];
        return null;
    }

    public void AddPending(int amount) => SetPending(Pending + amount);

    public void ReleasePending(int amount) => SetPending(Mathf.Max(0, Pending - amount));

    public void Punch()
    {
        if (!isActiveAndEnabled) return;

        _punch?.Kill();
        if (_punch != null && _punch.IsActive()) _punch.Kill();
        _punch = null;

        Anchor.localScale = _baseScale;
        _punch = Anchor.DOPunchScale(Vector3.one * punchStrength, 0.3f, 5, 1f)
                       .SetUpdate(true)
                       .SetLink(gameObject);
    }

    void SetPending(int value)
    {
        Pending = value;
        PendingChanged?.Invoke();
    }
}