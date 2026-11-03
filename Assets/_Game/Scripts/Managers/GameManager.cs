using System;
using UnityEngine;

public enum GameState
{
    Playing,
    Paused
}
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameState CurrentState { get; private set; }
    public event Action<GameState> OnStateChanged;

    private void Awake()
    {
        Instance = this;

        Time.timeScale = 1.0f;
        CurrentState = GameState.Playing;

        Setup();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1.0f;
    }

    public bool CanPlay()
    { 
        return CurrentState == GameState.Playing;
    }

    public void SetState(GameState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;
        Time.timeScale = newState == GameState.Playing ? 1.0f : 0.0f;

        OnStateChanged?.Invoke(newState);
    }

    void Setup()
    {
        //
    }

    public void RestartGame()
    {
        if (!LifeManager.Instance.HasEnoughLife()) return;

        GameEvent.TriggerLevelRestart(); 
        Debug.Log("Restart Game tek sahne olursa burasý kalkacak");
    }
}
