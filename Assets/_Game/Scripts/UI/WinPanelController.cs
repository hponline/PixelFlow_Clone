using UnityEngine;

public class WinPanelController : MonoBehaviour
{
    [SerializeField] LevelManager levelManager;
    [SerializeField] LevelRewardManager levelRewardManager;
    [SerializeField] WinPanel winPanel;

    public void ShowWinPopup()
    {
        var reward = levelRewardManager.GetCoinReward(levelManager.CurrentLevel);
        winPanel.Show(reward);
        CoinCounterUI.Instance.PlayGain(reward, winPanel.CoinSpawnPos);
    }
}
