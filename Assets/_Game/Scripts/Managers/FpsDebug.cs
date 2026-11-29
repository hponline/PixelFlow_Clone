using TMPro;
using UnityEngine;

public class FpsDebug : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI fpsText;

    float _fpsTimer;
    int _fpsFrames;
    int _lastFps = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void InitFrameRate()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
    }

    void Update()
    {
        UpdateFpsCounter();
    }

    void UpdateFpsCounter()
    {
        _fpsFrames++;
        _fpsTimer += Time.unscaledDeltaTime;

        if (_fpsTimer < 0.5f) return;

        int fps = Mathf.RoundToInt(_fpsFrames / _fpsTimer);
        _fpsFrames = 0;
        _fpsTimer = 0f;

        if (fps != _lastFps)
        {
            _lastFps = fps;
            fpsText.SetText("FPS: {0}", fps);
        }
    }
}