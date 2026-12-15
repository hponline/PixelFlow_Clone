using UnityEngine;
using Firebase;
using Firebase.Extensions;

public class FirebaseInitializer : MonoBehaviour
{
    private void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.Result == DependencyStatus.Available)
                {
                    FirebaseApp app = FirebaseApp.DefaultInstance;

#if !UNITY_EDITOR
Analytics.SetService(new FirebaseAnalyticsService());
#endif
                    Debug.Log("Firebase initialized successfully!");
                }
                else
                {
                    Debug.LogError(
                        $"Firebase dependency error: {task.Result}"
                    );
                }

            });
    }
}