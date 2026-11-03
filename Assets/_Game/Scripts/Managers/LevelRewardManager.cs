using UnityEngine;

public class LevelRewardManager : MonoBehaviour
{
    public static LevelRewardManager Instance { get; private set; }

    [SerializeField] private LevelConfigSO[] levelConfigs;

    private void Awake() => Instance = this;

    LevelConfigSO GetConfig(int level)
    {
        foreach (var c in levelConfigs)
            if (level >= c.minLevel && level <= c.maxLevel)
                return c;
        return null;
    }

    public int GetCoinReward(int level) => GetConfig(level)?.coinReward ?? 0;

    public LevelConfigSO GrantLevelReward(int level, int multiplier = 1)
    {
        var config = GetConfig(level);
        if (config == null)
        {
            Debug.LogWarning($"Level {level} için LevelConfigSO bulunamadý.");
            return null;
        }

        int coins = config.coinReward * multiplier;
        if (coins > 0) CurrencyManager.Instance.Add(CurrencyType.Coin, coins);

        if (config.plateReward > 0) BoosterManager.Instance.AddBooster(BoosterType.Plate, config.plateReward);
        if (config.moveHandReward > 0) BoosterManager.Instance.AddBooster(BoosterType.MoveHand, config.moveHandReward);
        if (config.shuffleReward > 0) BoosterManager.Instance.AddBooster(BoosterType.Shuffle, config.shuffleReward);

        return config;
    }
}