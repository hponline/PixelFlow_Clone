using UnityEngine;

public class FpsDebug : MonoBehaviour
{
    float _smoothDt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void InitFrameRate()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 80;
    }

    void Update()
    {
        _smoothDt = Mathf.Lerp(_smoothDt, Time.unscaledDeltaTime, 0.05f);
    }

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label) { fontSize = 40 };
        GUI.Label(new Rect(20, 80, 1000, 200),
            $"FPS: {1f / _smoothDt:F0}\n" +
            $"ms: {_smoothDt * 1000f:F1}\n" +
            $"target: {Application.targetFrameRate}\n" +
            $"vsync: {QualitySettings.vSyncCount}",
            style);
    }
}