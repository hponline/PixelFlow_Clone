public enum IconType { None, coin, heart, Plate, MoveHand, Shuffle }

public static class RewardIconMap
{
    public static IconType ToIcon(this RewardItem item) => item.type switch
    {
        RewardType.Currency => item.currency == CurrencyType.Coin ? IconType.coin : IconType.None,
        RewardType.Life => IconType.heart,
        RewardType.Booster => item.booster.ToIcon(),
        _ => IconType.None
    };

    public static IconType ToIcon(this BoosterType booster) => booster switch
    {
        BoosterType.Plate => IconType.Plate,
        BoosterType.MoveHand => IconType.MoveHand,
        BoosterType.Shuffle => IconType.Shuffle,
        _ => IconType.None
    };
}