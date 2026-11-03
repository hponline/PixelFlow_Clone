using UnityEngine;

[CreateAssetMenu(fileName = "LevelConfigSO", menuName = "Scriptable Objects/LevelConfigSO")]
public class LevelConfigSO : ScriptableObject
{
    [Header("Level Range (Örn: 0 - 3)")]
    public int minLevel;
    public int maxLevel;

    [Header("Rewards")]
    public int coinReward;
    public int plateReward;
    public int moveHandReward;
    public int shuffleReward;
}
