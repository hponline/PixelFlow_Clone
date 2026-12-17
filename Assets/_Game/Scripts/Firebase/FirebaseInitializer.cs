using System;
using UnityEngine;
using Firebase;
using Firebase.Auth;

public class FirebaseInitializer : MonoBehaviour
{
    public static bool IsReady { get; private set; }
    public static string UserId { get; private set; }
    public static event Action OnReady;

    private async void Start()
    {
        try
        {
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available)
            {
                Debug.LogError($"Firebase dependency error: {status}");
                return;
            }

#if !UNITY_EDITOR
            Analytics.SetService(new FirebaseAnalyticsService());
#endif

            FirebaseAuth auth = FirebaseAuth.DefaultInstance;
            if (auth.CurrentUser == null)
            {
                AuthResult result = await auth.SignInAnonymouslyAsync();
                UserId = result.User.UserId;
            }
            else
            {
                UserId = auth.CurrentUser.UserId;
            }

            IsReady = true;
            OnReady?.Invoke();
            Debug.Log($"Firebase hazýr. UserId: {UserId}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Firebase init hatasý: {e}");
        }
    }
}