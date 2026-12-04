using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState
{
    Playing,
    Paused,
    Loading,
    MainMenu,
    Win,
    Lose
}

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState CurrentState { get; private set; }
    public event Action<GameState> OnStateChanged;
    public event Action<float> OnLoadingProgress;

    [SerializeField] float minLoadingTime = 1f;
    [SerializeField, Range(20, 300)] int fpscount = 60;

    [SerializeField] int twenCapasity = 500;
    [SerializeField] int seqCapasity = 50;

    // İzin verilen geçişler. Tabloda olmayan geçiş reddedilir.
    static readonly HashSet<(GameState From, GameState To)> Allowed =
        new HashSet<(GameState From, GameState To)>
        {
            (GameState.Loading,  GameState.MainMenu),
            (GameState.MainMenu, GameState.Playing),
            (GameState.Playing,  GameState.Paused),
            (GameState.Playing,  GameState.Win),
            (GameState.Playing,  GameState.Lose),
            (GameState.Paused,   GameState.Playing),
            (GameState.Paused,   GameState.MainMenu),
            (GameState.Paused,   GameState.Win),
            (GameState.Paused,   GameState.Lose),
            (GameState.Win,      GameState.Playing),
            (GameState.Win,      GameState.MainMenu),
            (GameState.Lose,     GameState.Playing),
            (GameState.Lose,     GameState.MainMenu),
        };

    bool _levelDirty; // Menüye dönüldüyse bir sonraki Play'de level sıfırlanır

    private void Awake()
    {
        Instance = this;
        //QualitySettings.vSyncCount = 0;
        //Application.targetFrameRate = fpscount;

        DOTween.SetTweensCapacity(twenCapasity, seqCapasity);
        Time.timeScale = 0.0f;              //Loading/MainMenu'de oyun donuk (1 → 0)
        //Time.timeScale = 1.0f;
        CurrentState = GameState.Loading;
    }

    private void OnEnable()
    {
        GameEvent.OnLevelCompleted += HandleLevelCompleted;
        GameEvent.OnLevelLose += HandleLevelLose;
        GameEvent.OnLevelRestart += HandleLevelRestart;
    }

    private void OnDisable()
    {
        GameEvent.OnLevelCompleted -= HandleLevelCompleted;
        GameEvent.OnLevelLose -= HandleLevelLose;
        GameEvent.OnLevelRestart -= HandleLevelRestart;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1.0f;
    }

    // Loading → MainMenu
    private IEnumerator Start()
    {
        yield return Boot();
        TryChange(GameState.MainMenu);
    }

    public IEnumerator NextLevel()
    {
        yield return Boot();
        TryChange(GameState.Loading);
    }

    IEnumerator Boot()
    {
        // TODO: gerçek init işlerini buraya ekle (pool prewarm, save yükleme, SDK init...).
        // Şimdilik minLoadingTime boyunca sahte ilerleme gösterir.
        float elapsed = 0f;
        while (elapsed < minLoadingTime)
        {
            elapsed += Time.unscaledDeltaTime;
            OnLoadingProgress?.Invoke(Mathf.Clamp01(elapsed / minLoadingTime));
            yield return null;
        }
    }

    public bool CanPlay()
    {
        return CurrentState == GameState.Playing;
    }

    public void SetState(GameState newState)
    {
        if (CurrentState == newState)
            return;

        if (!TryChange(newState))
            Debug.LogWarning($"GameManager: {CurrentState} → {newState} geçişine izin yok.");
    }

    bool TryChange(GameState newState)
    {
        if (CurrentState == newState || !Allowed.Contains((CurrentState, newState)))
            return false;

        CurrentState = newState;
        Time.timeScale = newState == GameState.Playing ? 1.0f : 0.0f;

        OnStateChanged?.Invoke(newState);
        return true;
    }

    public void StartGame()
    {
        if (CurrentState != GameState.MainMenu) return;
        //if (!LifeManager.Instance.HasEnoughLife())
        //{
        //    Debug.Log("Can yok");
        //    return;
        //}

        if (_levelDirty)
        {
            _levelDirty = false;
            GameEvent.TriggerLevelRestart();
        }

        TryChange(GameState.Playing);
    }

    public void Pause()
    {
        TryChange(GameState.Paused);
    }

    public void Resume()
    {
        if (CurrentState == GameState.Paused)
            TryChange(GameState.Playing);
    }

    public void QuitToMenu()
    {
        bool fromGame = CurrentState == GameState.Paused
                     || CurrentState == GameState.Win
                     || CurrentState == GameState.Lose;
        if (!fromGame) return;

        _levelDirty = true;
        TryChange(GameState.MainMenu);
    }

    void HandleLevelCompleted()
    {
        TryChange(GameState.Win);
    }

    void HandleLevelLose()
    {
        TryChange(GameState.Lose);
    }

    // Restart event'i state'i Playing'e döndürür (eski UIManager.ClosePanel davranışı)
    void HandleLevelRestart()
    {
        if (CurrentState == GameState.Paused
         || CurrentState == GameState.Win
         || CurrentState == GameState.Lose)
            TryChange(GameState.Playing);
    }

    public void RestartGame()
    {
        if (CurrentState == GameState.Loading || CurrentState == GameState.MainMenu) return;
        if (!LifeManager.Instance.HasEnoughLife())
        {
            Debug.Log("Can yok");
            return;
        }

        GameEvent.TriggerLevelRestart();
    }
}
