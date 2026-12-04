using System;

public enum RewardSource { LevelWin, Ad, IAP, UIShop }
public enum RewardType { Currency, Life, UnlimitedLife, Booster }

[Serializable]
public struct RewardItem
{
    public RewardType type;
    public CurrencyType currency;   // kind == Currency ise
    public BoosterType booster;     // kind == Booster ise
    public int amount;
    public double durationSeconds;

    public static RewardItem Coin(int amount) =>
        new RewardItem { type = RewardType.Currency, currency = CurrencyType.Coin, amount = amount };

    public static RewardItem Life(int amount) =>
        new RewardItem { type = RewardType.Life, amount = amount };

    public static RewardItem LifeUnlimited(double duration) =>
    new RewardItem { type = RewardType.UnlimitedLife, durationSeconds = duration };

    public static RewardItem Booster(BoosterType booster, int amount) =>
        new RewardItem { type = RewardType.Booster, booster = booster, amount = amount };
}
