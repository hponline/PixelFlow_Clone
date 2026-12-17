using UnityEngine;

public class LevelAnalyticsTracker
{
    private int _level;
    private int _attempt;
    private int _restartCount;
    private int _boostersUsed;
    private float _startTime;
    private bool _active;

    public int Level => _level;

    public void StartLevel(int level)
    {
        _level = level;
        _restartCount = 0;
        BeginAttempt();
    }

    public void RestartLevel()
    {
        if (!_active) return;

        _restartCount++;
        Analytics.Service.LogLevelRestart(_level, _restartCount, ElapsedSec(), _boostersUsed);
        BeginAttempt();
    }

    public void UseBooster(string boosterId)
    {
        Debug.Log($"UseBooster çaðrýldý: {boosterId}, active={_active}");
        if (!_active) return;

        _boostersUsed++;
        Analytics.Service.LogBoosterUse(boosterId, _level);
    }

    public void EndLevel(bool success)
    {
        if (!_active) return;

        Analytics.Service.LogLevelEnd(_level, success, ElapsedSec(), _attempt, _boostersUsed);

        if (success) PlayerPrefs.DeleteKey(AttemptKey(_level));
        _active = false;
    }

    private void BeginAttempt()
    {
        _attempt = PlayerPrefs.GetInt(AttemptKey(_level), 0) + 1;
        PlayerPrefs.SetInt(AttemptKey(_level), _attempt);

        _boostersUsed = 0;
        _startTime = Time.unscaledTime;
        _active = true;

        Analytics.Service.LogLevelStart(_level, _attempt);
    }

    private int ElapsedSec() => Mathf.RoundToInt(Time.unscaledTime - _startTime);
    private static string AttemptKey(int level) => $"analytics_attempt_{level}";
}