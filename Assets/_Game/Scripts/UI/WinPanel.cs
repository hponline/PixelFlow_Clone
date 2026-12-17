using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class WinPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI levelTxt;
    [SerializeField] TextMeshProUGUI rewardTxt;
    [SerializeField] TextMeshProUGUI iconRewardTxt;
    [SerializeField] RectTransform coinSpawnPoint;
    public RectTransform CoinSpawnPos => coinSpawnPoint;

    [SerializeField] string rewardedButtonParameter = "ad_rewarded";
    private void OnEnable()
    {
        UIManager.Instance.PanelPunchAnimation(this.gameObject);
        Show(LevelRewardManager.Instance.GetCoinReward(LevelManager.Instance.CurrentLevel));
    }

    void HandleLevelChanged()
    {
        levelTxt.SetText("Level {0}", LevelManager.Instance.CurrentLevel + 1);
    }

    public void Show(int amount)
    {
        SetCoinText(amount);
        HandleLevelChanged();
    }


    public void SetCoinText(int amount)
    {
        iconRewardTxt.SetText("{0}", amount);
        rewardTxt.SetText("{0}", amount * 2);
    }

    public void NextLevelButton()
    {
        LevelManager.Instance.NextLevel();
    }

    public void DoubleRewardButton()
    {
        int coinReward = LevelRewardManager.Instance.GetCoinReward(LevelManager.Instance.CurrentLevel);
        CurrencyManager.Instance.Add(CurrencyType.Coin, coinReward);
        Analytics.Service.LogRewardedAd(rewardedButtonParameter, LevelManager.Instance.CurrentLevel);
        //CoinCounterUI.Instance.PlayGain(coinReward, coinSpawnPoint, NextLevelButton);
        NextLevelButton();
        // x2 reklam reward button
    }
}
