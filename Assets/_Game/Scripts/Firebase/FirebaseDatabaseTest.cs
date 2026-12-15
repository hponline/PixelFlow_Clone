using System;
using Firebase;
using UnityEngine;

public class FirebaseDatabaseTest : MonoBehaviour
{
    private async void Start()
    {
        try
        {
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available)
            {
                Debug.LogError($"DB test: Firebase hazýr deðil: {status}");
                return;
            }

            var repo = new PlayerDataRepository();

            await repo.Save("test_user", new PlayerData { level = 3, coins = 120 });
            Debug.Log("DB: kaydedildi.");

            PlayerData loaded = await repo.Load("test_user");
            Debug.Log(loaded == null
                ? "DB: veri bulunamadý."
                : $"DB: okundu level={loaded.level} coins={loaded.coins}");
        }
        catch (Exception e)
        {
            Debug.LogError($"DB hatasý: {e}");
        }
    }
}