using Firebase.Analytics;

public class FirebaseAnalyticsService : IAnalyticsService
{
    public void LogResourceEarn(string resource, int amount, string source, string sourceId)
    {
        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventEarnVirtualCurrency,
            new Parameter(FirebaseAnalytics.ParameterVirtualCurrencyName, resource ?? ""),
            new Parameter(FirebaseAnalytics.ParameterValue, (long)amount),
            new Parameter("source", source ?? ""),
            new Parameter("source_id", sourceId ?? ""));
    }

    public void LogResourceSpend(string resource, int amount, string source)
    {
        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventSpendVirtualCurrency,
            new Parameter(FirebaseAnalytics.ParameterVirtualCurrencyName, resource ?? ""),
            new Parameter(FirebaseAnalytics.ParameterValue, (long)amount),
            new Parameter(FirebaseAnalytics.ParameterItemName, source ?? ""));
    }

    public void LogPurchase(string productId, decimal price, string currency, string transactionId)
    {
        // Gelir takibi Firebase'in otomatik in_app_purchase event'ine býrakýldý.
        // Bu event sadece hangi paketin satýldýðýný davranýþ olarak izler.
        FirebaseAnalytics.LogEvent("iap_success",
            new Parameter("product_id", productId ?? ""),
            new Parameter("price", (double)price),
            new Parameter("currency", currency ?? ""),
            new Parameter("transaction_id", transactionId ?? ""));
    }

    public void LogTutorialBegin()
    => FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventTutorialBegin);

    public void LogTutorialComplete()
        => FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventTutorialComplete);

    public void LogLevelStart(int level, int attempt)
    {
        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelStart,
            new Parameter(FirebaseAnalytics.ParameterLevelName, $"level_{level}"),
            new Parameter(FirebaseAnalytics.ParameterLevel, (long)level),
            new Parameter("attempt", (long)attempt));
    }

    public void LogLevelRestart(int level, int restartCount, int durationSec, int boostersUsed)
    {
        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelStart,
            new Parameter(FirebaseAnalytics.ParameterLevelName, $"level_{level:000}"),
            new Parameter(FirebaseAnalytics.ParameterLevel, (long)level),
            new Parameter("restart_count", (long)restartCount),
            new Parameter("duration_sec", (long)durationSec),
            new Parameter("booster_used", (long)boostersUsed));
    }

    public void LogLevelEnd(int level, bool success, int durationSec, int attempt, int boostersUsed)
    {
        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelEnd,
            new Parameter(FirebaseAnalytics.ParameterLevelName, $"level_{level:000}"),
            new Parameter(FirebaseAnalytics.ParameterLevel, (long)level),
            new Parameter(FirebaseAnalytics.ParameterSuccess, success ? "win" : "lose"),
            new Parameter("duration_sec", (long)durationSec),
            new Parameter("attempt", (long)attempt),
            new Parameter("booster_used", (long)boostersUsed));
    }

    public void LogBoosterUse(string boosterId, int level)
    {
        FirebaseAnalytics.LogEvent("booster_use",
            new Parameter("booster_id", boosterId ?? ""),
            new Parameter(FirebaseAnalytics.ParameterLevelName, $"level_{level:000}"),
            new Parameter(FirebaseAnalytics.ParameterLevel, (long)level));
    }

    public void LogButtonClick(string buttonId, string screen)
    {
        FirebaseAnalytics.LogEvent("button_click",
            new Parameter("button_id", buttonId ?? ""),
            new Parameter("screen", screen ?? ""));
    }

    public void LogRewardedAd(string placement, int level)
    {
        FirebaseAnalytics.LogEvent("rewarded_ad_watched",
            new Parameter("placement", placement ?? ""),
            new Parameter(FirebaseAnalytics.ParameterLevel, (long)level));
    }
}