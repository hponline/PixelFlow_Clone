using TMPro;
using UnityEngine;

public class CoinCounterUI : MonoBehaviour
{
    public static CoinCounterUI Instance { get; private set; }

    [SerializeField] private TMP_Text coinText;
    [SerializeField] private RectTransform flyTarget; // CoinFlyEffect'in varýþ noktasý

    [SerializeField] IconType[] iconTypeList;
    private int pendingGain;

    public RectTransform FlyTarget => flyTarget;

    private void Awake() => Instance = this;

    private void OnEnable()
    {
        CurrencyManager.Instance.OnCurrencyChanged += OnCoinChanged;
        Refresh();
    }

    private void OnDisable()
    {
        CurrencyManager.Instance.OnCurrencyChanged -= OnCoinChanged;
        pendingGain = 0;
    }

    private void OnCoinChanged(CurrencyType type, int coin)
    {
        if (type == CurrencyType.Coin) Refresh();
    }

    private void Refresh() => coinText.text = (CurrencyManager.Instance.Get(CurrencyType.Coin) - pendingGain).ToString();

    public void PlayGain(int amount, RectTransform spawnPoint, System.Action onComplete = null)
    {
        if (amount <= 0 || spawnPoint == null)
        {
            onComplete?.Invoke();
            return;
        }

        pendingGain += amount;
        Refresh();
        CoinFlyEffect.Instance.FlyIcon(IconType.coin, spawnPoint, flyTarget, 10, amount, onComplete, a =>
        {
            pendingGain = Mathf.Max(0, pendingGain - a);
            Refresh();            
        });        
    }
}