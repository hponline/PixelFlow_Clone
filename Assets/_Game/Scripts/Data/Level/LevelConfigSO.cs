using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelConfigSO", menuName = "Scriptable Objects/LevelConfigSO")]
public class LevelConfigSO : ScriptableObject
{
    [Header("Level Range (Örn: 0 - 3)")]
    public int minLevel;
    public int maxLevel;

    [Header("Rewards")]
    public int coinReward;
    public int plateReward;
    public int moveHandReward;
    public int shuffleReward;

    public IReadOnlyList<RewardItem> GetRewards(int multiplier = 1)
    {
        var list = new List<RewardItem>();

        int coins = coinReward * multiplier;
        if (coins > 0) list.Add(RewardItem.Coin(coins));
        if (plateReward > 0) list.Add(RewardItem.Booster(BoosterType.Plate, plateReward));
        if (moveHandReward > 0) list.Add(RewardItem.Booster(BoosterType.MoveHand, moveHandReward));
        if (shuffleReward > 0) list.Add(RewardItem.Booster(BoosterType.Shuffle, shuffleReward));

        return list;
    }
}
