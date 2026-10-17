using UnityEngine;

public class DebugAnalyticsService : IAnalyticsService
{
    public void LogResourceEarn(string resource, int amount, string source, string sourceId)
        => Debug.Log($"[Analytics] earn: {resource}  amount: x{amount} source={source}/{sourceId}");

    public void LogResourceSpend(string resource, int amount, string source)
        => Debug.Log($"[Analytics] spend: {resource}  amount: x{amount} source={source}");

    public void LogPurchase(string productId, decimal price, string currency, string transactionId)
        => Debug.Log($"[Analytics] purchase: {productId} price:  {price} Currency Conversion: {currency} tx={transactionId}");
}