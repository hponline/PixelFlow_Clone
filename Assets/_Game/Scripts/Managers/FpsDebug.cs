using System.Linq;
using TMPro;
using UnityEngine;

public class FpsDebug : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI fpsText;
    [SerializeField] TextMeshProUGUI activeBlockText;

    float _fpsTimer;
    int _fpsFrames;
    int _lastFps = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void InitFrameRate()
    {
        QualitySettings.vSyncCount = 0;
        //Application.targetFrameRate = -1;

        int refreshRate = Mathf.RoundToInt(
    (float)Screen.currentResolution.refreshRateRatio.value
);

        Application.targetFrameRate = refreshRate;
    }

    void Update()
    {
        UpdateFpsCounter();
    }

    void UpdateFpsCounter()
    {
        _fpsFrames++;
        _fpsTimer += Time.unscaledDeltaTime;

        activeBlockText.SetText("Block: {0}", LevelManager.Instance.ActiveBlocksCount);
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

    [ContextMenu("Count Outline Materials")]
    void CountOutlineMaterials()
    {
        Debug.Log(Resources.FindObjectsOfTypeAll<Material>().Count(m => m.name.StartsWith("Outline")));
    }
}