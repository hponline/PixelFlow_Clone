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
        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventPurchase,
            new Parameter(FirebaseAnalytics.ParameterProductID, productId ?? ""),
            new Parameter(FirebaseAnalytics.ParameterValue, (double)price),
            new Parameter(FirebaseAnalytics.ParameterCurrency, currency ?? ""),
            new Parameter(FirebaseAnalytics.ParameterTransactionID, transactionId ?? ""));
    }
}