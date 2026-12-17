using UnityEngine;

public class DebugAnalyticsService : IAnalyticsService
{
    public void LogResourceEarn(string resource, int amount, string source, string sourceId)
        => Debug.Log($"[Analytics] earn: {resource}  amount: x{amount} source={source}/{sourceId}");

    public void LogResourceSpend(string resource, int amount, string source)
        => Debug.Log($"[Analytics] spend: {resource}  amount: x{amount} source={source}");

    public void LogPurchase(string productId, decimal price, string currency, string transactionId)
        => Debug.Log($"[Analytics] purchase: {productId} price:  {price} Currency Conversion: {currency} tx={transactionId}");

    public void LogTutorialBegin() => Debug.Log("[Analytics] tutorial_begin");
    public void LogTutorialComplete() => Debug.Log("[Analytics] tutorial_complete");

    public void LogLevelStart(int level, int attempt)
        => Debug.Log($"[Analytics] level_start: {level} attempt={attempt}");
    public void LogLevelRestart(int level, int restartCount, int durationSec, int boostersUsed)
    {
        Debug.Log($"[Analytics] level_restart: {level} attempt={restartCount} duration={durationSec} boosterUsed={boostersUsed}");
    }

    public void LogLevelEnd(int level, bool success, int durationSec, int attempt, int boostersUsed)
    {
        Debug.Log($"[Analytics] level_end: {level} success={success} duration={durationSec}s attempt={attempt} boosterUsed={boostersUsed}");
    }

    public void LogBoosterUse(string boosterId, int level)
        => Debug.Log($"[Analytics] booster_use: {boosterId} level={level}");

    public void LogButtonClick(string buttonId, string screen)
        => Debug.Log($"[Analytics] button_click: {buttonId} screen={screen}");

    public void LogRewardedAd(string placement, int level)
        => Debug.Log($"[Analytics] rewarded_ad_watched: {placement} level={level}");

}