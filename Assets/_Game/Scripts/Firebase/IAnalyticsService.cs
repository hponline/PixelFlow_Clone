public interface IAnalyticsService
{
    void LogResourceEarn(string resource, int amount, string source, string sourceId);
    void LogResourceSpend(string resource, int amount, string source);
    void LogPurchase(string productId, decimal price, string currency, string transactionId);

    void LogTutorialBegin();
    void LogTutorialComplete();
    void LogLevelStart(int level, int attempt);
    void LogLevelRestart(int level, int restartCount, int durationSec, int boostersUsed);
    void LogLevelEnd(int level, bool success, int durationSec, int attempt, int boostersUsed);
    void LogBoosterUse(string boosterId, int level);
    void LogButtonClick(string buttonId, string screen);
    void LogRewardedAd(string placement, int level);
}