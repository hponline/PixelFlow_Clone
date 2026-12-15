using System;
using Firebase;
using UnityEngine;

public class FirebaseAnalyticsTest : MonoBehaviour
{
    private async void Start()
    {
        try
        {
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available)
            {
                Debug.LogError($"Analytics test: Firebase hazýr deðil: {status}");
                return;
            }

            IAnalyticsService service = new FirebaseAnalyticsService();

            service.LogResourceEarn("coin", 50, "level_reward", "level_1");
            service.LogResourceSpend("coin", 20, "booster_shop");
            service.LogPurchase("test_product", 0.99m, "USD", "test_tx_001");

            Debug.Log("Analytics: 3 test event gönderildi.");
        }
        catch (Exception e)
        {
            Debug.LogError($"Analytics hatasý: {e}");
        }
    }
}