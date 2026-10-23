using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;

        Setup();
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
