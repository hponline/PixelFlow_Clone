using UnityEngine;
using DG.Tweening;
using System;
using System.Collections.Generic;

public enum IconType { None, coin, heart, Plate, MoveHand, Shuffle }

[Serializable]
public struct IconPrefabEntry
{
    public IconType iconType;
    public GameObject prefab;
}

public class CoinFlyEffect : MonoBehaviour
{
    public static CoinFlyEffect Instance { get; private set; }

    [SerializeField] IconPrefabEntry[] iconData;
    Dictionary<IconType, GameObject> _prefabMap;

    [Header("Referanslar")]
    [SerializeField] public RectTransform coinTransform;
    [SerializeField] public RectTransform heartTransform;
    [SerializeField] public RectTransform undoTransform;
    [SerializeField] public RectTransform scissorTransform;
    [SerializeField] public RectTransform detachTransform;
    [SerializeField] public RectTransform retryTransform;

    [Header("Ayarlar")]
    public int coinFlotingCount = 15;
    public int heartFlotingCount = 15;
    public int retryFlotingCount = 1;
    [SerializeField] private float spreadRadius = 150f;
    [SerializeField] private float flyDuration = 0.6f;
    [SerializeField] private float delayBetweenCoins = 0.05f;
    public AnimationCurve scaleCurve;

    [Header("SFX")]
    [SerializeField] private AudioSource sfxSource;     // UI / SFX AudioSource
    public AudioClip clip;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;
    public float sfxBasePitch = 1f;
    public float sfxPitchIncreasePerCoin = 0.05f;
    public float sfxMaxPitch = 1.5f;

    private Transform _canvasRoot;

    void Awake()
    {
        Instance = this;
        _canvasRoot = coinTransform.GetComponentInParent<Canvas>().transform;

        _prefabMap = new Dictionary<IconType, GameObject>();
        foreach (var entry in iconData)
            _prefabMap[entry.iconType] = entry.prefab;

        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f; // UI sesi gibi çalsýn
    }

    public void FlyIcon(IconType iconType, RectTransform from, RectTransform target,
                    int count, int totalAmount = 0,
                    Action onComplete = null, Action<int> onEachArrive = null)
    {
        if (!_prefabMap.TryGetValue(iconType, out var prefab) || count <= 0)
        {
            onComplete?.Invoke();
            return;
        }

        int perCoin = totalAmount / count;
        int remainder = totalAmount % count;
        int remaining = count;
        float totalTime = 0.15f + flyDuration;
        bool hasCurve = scaleCurve != null && scaleCurve.length > 0;

        for (int i = 0; i < count; i++)
        {
            int addAmount = perCoin + (i == count - 1 ? remainder : 0);

            var coin = Instantiate(prefab, _canvasRoot);
            var rt = (RectTransform)coin.transform;
            rt.position = from.position;
            rt.localScale = Vector3.zero;
            rt.rotation = Quaternion.identity;

            Vector2 burstPos = (Vector2)from.position + UnityEngine.Random.insideUnitCircle * spreadRadius;
            float sfxPitch = GetCoinArrivePitch(i);

            var scaleTween = rt.DOScale(1f, totalTime);
            if (hasCurve) scaleTween.SetEase(scaleCurve);
            else scaleTween.SetEase(Ease.OutBack);

            Sequence seq = DOTween.Sequence()
                .SetUpdate(true)
                .SetLink(coin)
                .SetDelay(i * delayBetweenCoins);

            seq.Append(rt.DOMove(burstPos, 0.15f).SetEase(Ease.OutQuad));
            seq.Append(rt.DOMove(target.position, flyDuration).SetEase(Ease.InBack));
            seq.Join(rt.DORotate(new Vector3(0, 360f, 0), flyDuration, RotateMode.FastBeyond360).SetEase(Ease.Linear));
            seq.Insert(0, scaleTween);

            seq.OnComplete(() =>
            {
                PlayCoinArriveSfx(sfxPitch);
                Punch(target);
                Destroy(coin);

                onEachArrive?.Invoke(addAmount);          // her coin varýþýnda
                if (--remaining == 0) onComplete?.Invoke(); // hepsi bitince
            });
        }
    }

    public void FlyRewards(IconType[] rewards, RectTransform from, int coinCount, int coinAmount, int lifeAmount, Action onComplete = null)
    {
        int remaining = rewards.Length;
        foreach (var iconType in rewards)
        {
            RectTransform target = iconType == IconType.coin ? coinTransform : heartTransform;
            int amount = iconType == IconType.coin ? coinAmount : lifeAmount;

            // switch case ile boosterlar vecoin/hearth koyulabilir.

            FlyIcon(iconType, from, target, coinCount, amount, () =>
            {
                remaining--;
                if (remaining == 0) onComplete?.Invoke();
            });
        }
    }
    void Punch(RectTransform target)
    {
        target.DOKill(false);
        target.localScale = Vector3.one;
        target.DOPunchScale(new Vector3(0.3f, 0.3f, 0.3f), 0.3f, 5, 1f).SetUpdate(true);
    }

    private float GetCoinArrivePitch(int coinIndex)
    {
        if (sfxSource == null)
            return 1f;

        float pitch = sfxBasePitch + coinIndex * sfxPitchIncreasePerCoin;
        return Mathf.Min(pitch, sfxMaxPitch);
    }

    private void PlayCoinArriveSfx(float pitch)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }
}