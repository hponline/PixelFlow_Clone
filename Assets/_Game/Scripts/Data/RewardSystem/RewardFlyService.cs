using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Ödül listesindeki ikonlarý baþlangýç noktasýndan HUD'daki hedeflerine uçurur.
/// Yalnýzca görsel katmandýr: ödül, Play'den ÖNCE RewardService.Grant ile verilmiþ olmalýdýr.
/// </summary>
public class RewardFlyService : MonoBehaviour
{
    public static RewardFlyService Instance { get; private set; }

    [Header("Scene")]
    [SerializeField] RectTransform iconLayer;         // HUD Canvas altýnda, tam ekran boþ RectTransform
    [SerializeField] RectTransform defaultOrigin;     // 'from' verilmezse çýkýþ noktasý (ekran ortasý)
    [SerializeField] RewardFlyTarget fallbackTarget;  // hedef HUD yoksa varýþ noktasý (envanter ikonu)

    [Header("Icons")]
    [SerializeField] IconConfig[] icons;

    [Header("Motion")]
    [SerializeField] MotionSettings motion = new();

    [Header("SFX")]
    [SerializeField] ArriveSfx sfx = new();

    readonly Dictionary<IconType, IconConfig> _configs = new();

    void Awake()
    {
        Instance = this;
        BuildConfigMap();

        if (sfx.source != null) sfx.source.spatialBlend = 0f;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------------------------------------------------------------- Public API

    /// <param name="from">Çýkýþ noktasý (örn. Buy butonu). Null veya kapalýysa defaultOrigin kullanýlýr.</param>
    /// <param name="onComplete">Tüm ikonlar vardýðýnda çaðrýlýr. Uçacak ikon yoksa hemen çaðrýlýr.</param>
    public void Play(IReadOnlyList<RewardItem> rewards, RectTransform from = null, Action onComplete = null)
    {
        List<Flight> flights = PlanFlights(rewards);
        int totalIcons = CountIcons(flights);

        if (totalIcons == 0)
        {
            onComplete?.Invoke();
            return;
        }

        iconLayer.SetAsLastSibling(); // popup'larýn üstünde kalsýn

        var playback = new Playback(totalIcons, onComplete);
        Vector3 origin = ResolveOrigin(from);

        for (int i = 0; i < flights.Count; i++)
            Launch(flights[i], origin, i * motion.groupDelay, playback);
    }

    // ---------------------------------------------------------------- Planning

    List<Flight> PlanFlights(IReadOnlyList<RewardItem> rewards)
    {
        var flights = new List<Flight>();
        if (rewards == null) return flights;

        foreach (var reward in rewards)
        {
            IconType icon = reward.ToIcon();
            if (icon == IconType.None || reward.amount <= 0) continue;

            if (!_configs.TryGetValue(icon, out IconConfig config))
            {
                Debug.LogWarning($"[RewardFly] '{icon}' için geçerli IconConfig yok, atlandý.", this);
                continue;
            }

            RewardFlyTarget target = ResolveTarget(icon);
            if (target == null) continue;

            flights.Add(new Flight(config, target, reward.amount));
        }

        return flights;
    }

    RewardFlyTarget ResolveTarget(IconType icon)
    {
        RewardFlyTarget target = RewardFlyTarget.Find(icon);
        return target != null ? target : fallbackTarget;
    }

    Vector3 ResolveOrigin(RectTransform from)
    {
        if (from != null && from.gameObject.activeInHierarchy) return from.position;
        if (defaultOrigin != null) return defaultOrigin.position;
        return iconLayer.position;
    }

    static int CountIcons(List<Flight> flights)
    {
        int total = 0;
        foreach (var flight in flights) total += flight.Count;
        return total;
    }

    void BuildConfigMap()
    {
        _configs.Clear();
        foreach (var config in icons)
        {
            if (config.prefab == null)
            {
                Debug.LogWarning($"[RewardFly] '{config.icon}' için prefab atanmamýþ.", this);
                continue;
            }
            _configs[config.icon] = config;
        }
    }

    // ---------------------------------------------------------------- Flight

    void Launch(Flight flight, Vector3 origin, float startDelay, Playback playback)
    {
        Vector3 destination = flight.Target.Anchor.position;
        flight.Target.AddPending(flight.Amount); // sayaç yeni deðeri uçuþ bitene kadar göstermez

        for (int i = 0; i < flight.Count; i++)
        {
            int index = i; // closure için kopya
            float delay = startDelay + index * motion.iconDelay;

            FlyIcon(flight.Config.prefab, origin, destination, delay,
                    () => OnIconArrived(flight, index, playback));
        }
    }

    void FlyIcon(RectTransform prefab, Vector3 origin, Vector3 destination, float delay, Action onArrive)
    {
        RectTransform icon = Spawn(prefab);
        icon.position = origin;
        icon.localScale = Vector3.zero;
        icon.rotation = Quaternion.identity;

        // Canvas scale factor'ü ile çarpýlýr, yoksa yüksek çözünürlükte patlama yarýçapý küçük kalýr.
        float radius = motion.burstRadius * iconLayer.lossyScale.x;
        Vector3 burstPoint = origin + (Vector3)(Random.insideUnitCircle * radius);
        float totalTime = motion.burstDuration + motion.flyDuration;

        Sequence seq = DOTween.Sequence()
            .SetUpdate(true)                 
            .SetLink(icon.gameObject)
            .SetDelay(delay);

        seq.Append(icon.DOMove(burstPoint, motion.burstDuration).SetEase(Ease.OutQuad));
        seq.Append(icon.DOMove(destination, motion.flyDuration).SetEase(Ease.InBack));
        seq.Join(icon.DORotate(new Vector3(0f, 360f, 0f), motion.flyDuration, RotateMode.FastBeyond360)
                     .SetEase(Ease.Linear));
        seq.Insert(0f, CreateScaleTween(icon, totalTime));

        seq.OnComplete(() =>
        {
            Despawn(icon);
            onArrive();
        });
    }

    Tween CreateScaleTween(RectTransform icon, float duration)
    {
        var tween = icon.DOScale(1f, duration);
        // Boþ AnimationCurve her zaman 0 döner, ikon scale 0'da kalýr. Bu yüzden kontrol var.
        return motion.HasScaleCurve ? tween.SetEase(motion.scaleCurve) : tween.SetEase(Ease.OutBack);
    }

    void OnIconArrived(Flight flight, int index, Playback playback)
    {
        sfx.Play(index);

        RewardFlyTarget target = flight.Target;
        if (target != null) // HUD yok edilmiþ olabilir
        {
            target.ReleasePending(flight.ChunkAt(index));
            target.Punch();
        }

        playback.IconArrived();
    }

    // Pooling eklenecekse deðiþmesi gereken tek yer burasý.
    RectTransform Spawn(RectTransform prefab) => Instantiate(prefab, iconLayer);
    void Despawn(RectTransform icon) => Destroy(icon.gameObject);

    // ---------------------------------------------------------------- Types

    [Serializable]
    class IconConfig
    {
        public IconType icon;
        public RectTransform prefab;
        [Min(1)] public int maxVisuals = 5;       // ekranda en fazla kaç ikon uçsun
        [Min(1)] public int amountPerVisual = 1;  // kaç birim için 1 ikon (coin: 25)

        public int VisualCount(int amount)
            => Mathf.Clamp(Mathf.CeilToInt(amount / (float)amountPerVisual), 1, maxVisuals);
    }

    [Serializable]
    class MotionSettings
    {
        public float burstRadius = 150f;   // referans çözünürlükte piksel
        public float burstDuration = 0.15f;
        public float flyDuration = 0.6f;
        public float iconDelay = 0.05f;    // ayný türdeki ikonlar arasý
        public float groupDelay = 0.15f;   // farklý türler arasý (coin, kalp, booster)
        public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        public bool HasScaleCurve => scaleCurve != null && scaleCurve.length > 0;
    }

    [Serializable]
    class ArriveSfx
    {
        public AudioSource source;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        public float basePitch = 1f;
        public float pitchStep = 0.05f;
        public float maxPitch = 1.5f;

        public void Play(int index)
        {
            if (source == null || clip == null) return;
            source.pitch = Mathf.Min(basePitch + index * pitchStep, maxPitch);
            source.PlayOneShot(clip, volume);
        }
    }

    /// <summary>Tek bir ödül kaleminin (örn. 1000 coin) uçuþ planý.</summary>
    sealed class Flight
    {
        public readonly IconConfig Config;
        public readonly RewardFlyTarget Target;
        public readonly int Amount;
        public readonly int Count;

        public Flight(IconConfig config, RewardFlyTarget target, int amount)
        {
            Config = config;
            Target = target;
            Amount = amount;
            Count = config.VisualCount(amount);
        }

        // Miktar ikonlara eþit bölünür, artan birimler ilk ikonlara daðýtýlýr. Toplam her zaman Amount'a eþittir.
        public int ChunkAt(int index) => Amount / Count + (index < Amount % Count ? 1 : 0);
    }

    /// <summary>Bir Play çaðrýsýndaki tüm ikonlarýn varýþýný sayar.</summary>
    sealed class Playback
    {
        int _remaining;
        readonly Action _onComplete;

        public Playback(int total, Action onComplete)
        {
            _remaining = total;
            _onComplete = onComplete;
        }

        public void IconArrived()
        {
            if (--_remaining == 0) _onComplete?.Invoke();
        }
    }
}