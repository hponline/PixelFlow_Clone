using System.Collections;
using TMPro;
using UnityEngine;

public class CoinCounterUI : MonoBehaviour
{
    public static CoinCounterUI Instance { get; private set; }

    [SerializeField] RewardFlyTarget flyTarget;
    [SerializeField] private TMP_Text coinText;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        if (BoosterManager.Instance == null)
        {
            StartCoroutine(SubscribeWhenReady());
            return;
        }
        Subscribe();
        Refresh();
    }

    private void OnDisable()
    {
        CurrencyManager.Instance.OnCurrencyChanged -= OnCoinChanged;
        flyTarget.PendingChanged -= Refresh;
    }

    IEnumerator SubscribeWhenReady()
    {
        yield return new WaitUntil(() => CurrencyManager.Instance != null);
        Subscribe();
    }
    void Subscribe()
    {
        CurrencyManager.Instance.OnCurrencyChanged += OnCoinChanged;
        flyTarget.PendingChanged += Refresh;
    }

    private void OnCoinChanged(CurrencyType type, int coin)
    {
        if (type == CurrencyType.Coin) Refresh();
    }

    private void Refresh() => coinText.text = (CurrencyManager.Instance.Get(CurrencyType.Coin) - flyTarget.Pending).ToString();
}