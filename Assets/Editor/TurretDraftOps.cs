using System.Collections.Generic;

/// <summary>
/// TurretDraft listesi üzerinde sıralama ve linkleme işlemleri.
/// Saf static fonksiyonlar, state tutmaz. Kural: Id == liste indeksi
/// (id sırası oyundaki sırayı belirler), bu yüzden sıra değişince Renumber çağrılır.
/// </summary>
public static class TurretDraftOps
{
    /// <param name="insertIndex">Orijinal listedeki boşluk indeksi (0..Count): öğe bu indeksteki elemanın önüne konur.</param>
    /// <returns>Sıra gerçekten değiştiyse true.</returns>
    public static bool Move(List<TurretDraft> drafts, int fromIndex, int insertIndex)
    {
        if (!InRange(drafts, fromIndex) || insertIndex < 0 || insertIndex > drafts.Count)
            return false;

        int target = insertIndex > fromIndex ? insertIndex - 1 : insertIndex;
        if (target == fromIndex)
            return false;

        TurretDraft item = drafts[fromIndex];
        drafts.RemoveAt(fromIndex);
        drafts.Insert(target, item);

        Renumber(drafts);
        return true;
    }

    /// <summary>Id'leri liste indeksine eşitler, LinkedTo değerlerini eski→yeni id eşlemesiyle düzeltir.</summary>
    public static void Renumber(List<TurretDraft> drafts)
    {
        var oldToNew = new Dictionary<int, int>(drafts.Count);
        for (int i = 0; i < drafts.Count; i++)
            oldToNew[drafts[i].Id] = i;

        for (int i = 0; i < drafts.Count; i++)
        {
            TurretDraft draft = drafts[i];
            draft.LinkedTo = draft.LinkedTo != -1 && oldToNew.TryGetValue(draft.LinkedTo, out int newId) ? newId : -1;
            draft.Id = i;
        }
    }

    /// <summary>
    /// İki turret'i bağlar. Taraflardan biri zaten linkliyse eski bağ koparılır
    /// (eski partner linksiz kalır).
    /// </summary>
    public static bool Link(List<TurretDraft> drafts, int indexA, int indexB)
    {
        if (indexA == indexB || !InRange(drafts, indexA) || !InRange(drafts, indexB))
            return false;

        TurretDraft a = drafts[indexA];
        TurretDraft b = drafts[indexB];

        if (a.LinkedTo == b.Id && b.LinkedTo == a.Id)
            return false;

        Unlink(drafts, indexA);
        Unlink(drafts, indexB);

        a.LinkedTo = b.Id;
        b.LinkedTo = a.Id;
        return true;
    }

    public static void Unlink(List<TurretDraft> drafts, int index)
    {
        if (!InRange(drafts, index))
            return;

        TurretDraft draft = drafts[index];
        if (draft.LinkedTo == -1)
            return;

        int partnerIndex = IndexOfId(drafts, draft.LinkedTo);
        draft.LinkedTo = -1;

        if (partnerIndex != -1)
            drafts[partnerIndex].LinkedTo = -1;
    }

    /// <returns>Partnerin liste indeksi, link yoksa -1.</returns>
    public static int GetPartnerIndex(List<TurretDraft> drafts, int index)
    {
        if (!InRange(drafts, index) || drafts[index].LinkedTo == -1)
            return -1;

        return IndexOfId(drafts, drafts[index].LinkedTo);
    }

    public static int CountLinkedPairs(List<TurretDraft> drafts)
    {
        int pairs = 0;
        for (int i = 0; i < drafts.Count; i++)
        {
            int partner = GetPartnerIndex(drafts, i);
            if (partner > i && GetPartnerIndex(drafts, partner) == i)
                pairs++;
        }
        return pairs;
    }

    /// <summary>
    /// Her linkli çifte ortak bir harf (A, B, ... Z, AA) verir. Dizi liste indeksiyle eşleşir,
    /// linksiz turret'lerde null. Harfler listedeki ilk görünme sırasına göre atanır.
    /// </summary>
    public static string[] BuildPairLabels(List<TurretDraft> drafts)
    {
        var labels = new string[drafts.Count];
        int next = 0;

        for (int i = 0; i < drafts.Count; i++)
        {
            if (labels[i] != null)
                continue;

            int partner = GetPartnerIndex(drafts, i);
            if (partner == -1)
                continue;

            string label = ToLetters(next++);
            labels[i] = label;
            labels[partner] = label;
        }

        return labels;
    }

    static string ToLetters(int n)
    {
        string result = string.Empty;
        n += 1;
        while (n > 0)
        {
            n--;
            result = (char)('A' + n % 26) + result;
            n /= 26;
        }
        return result;
    }

    static int IndexOfId(List<TurretDraft> drafts, int id)
    {
        for (int i = 0; i < drafts.Count; i++)
        {
            if (drafts[i].Id == id)
                return i;
        }
        return -1;
    }

    static bool InRange(List<TurretDraft> drafts, int index)
    {
        return drafts != null && index >= 0 && index < drafts.Count;
    }
}
