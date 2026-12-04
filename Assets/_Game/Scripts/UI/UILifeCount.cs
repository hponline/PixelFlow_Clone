using UnityEngine;
using System;
using TMPro;

public class UILifeCount : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI lifeAmountText;
    [SerializeField] private TextMeshProUGUI lifeTimerCountTxt;
    [SerializeField] private GameObject lifeTimerFullTxt;

    [SerializeField] private GameObject unlimitedIcon;
    [SerializeField] private TextMeshProUGUI unlimitedTimerTxt;

    enum LifeUiState { None, Timer, Full, Unlimited }

    LifeUiState _state = LifeUiState.None;
    int _lastSec = -1;
    int _lastUnlimitedSec = -1;

    LifeManager _lifeManager;

    private void OnEnable()
    {
        _lifeManager = LifeManager.Instance;
        _state = LifeUiState.None;
        _lastSec = -1;
        _lastUnlimitedSec = -1;

        _lifeManager.OnLifeChanged += UpdateLifeText;
        _lifeManager.OnUnLimitedLivesActivited += StartUnlimitedUI;
        _lifeManager.OnUnlimitedLivesExpired += StopUnlimitedUI;

        UpdateLifeText(_lifeManager.CurrentLife);

        if (_lifeManager.IsUnLimitedLives)
            StartUnlimitedUI(_lifeManager.UnlimitedLivesExpiry);
        else
            StopUnlimitedUI();
    }

    void OnDisable()
    {
        if (_lifeManager == null) return;

        _lifeManager.OnLifeChanged -= UpdateLifeText;
        _lifeManager.OnUnLimitedLivesActivited -= StartUnlimitedUI;
        _lifeManager.OnUnlimitedLivesExpired -= StopUnlimitedUI;
    }

    private void UpdateLifeText(int currentLife)
    {
        lifeAmountText.SetText("{0}", currentLife);
        PunchPanel();
    }

    void Update()
    {
        LifeUiState state =
            _lifeManager.IsUnLimitedLives ? LifeUiState.Unlimited :
            _lifeManager.IsFull ? LifeUiState.Full :
            LifeUiState.Timer;

        // Durum değiştiyse SetActive'leri bir kez uygula
        if (state != _state)
        {
            _state = state;
            _lastSec = -1;
            _lastUnlimitedSec = -1;
            ApplyState(state);
        }

        if (state == LifeUiState.Unlimited)
        {
            UpdateUnlimitedTimer();
            return;
        }

        // Sadece geri sayım durumunda timer lazım
        if (state != LifeUiState.Timer) return;

        TimeSpan remaining = _lifeManager.NextLifeTime - DateTime.UtcNow;
        if (remaining.TotalSeconds < 0) remaining = TimeSpan.Zero;

        // Saniye değişmediyse metne dokunma
        int sec = (int)remaining.TotalSeconds;
        if (sec == _lastSec) return;
        _lastSec = sec;

        lifeTimerCountTxt.SetText("{0}:{1:00}", remaining.Minutes, remaining.Seconds);
    }

    void ApplyState(LifeUiState state)
    {
        switch (state)
        {
            case LifeUiState.Unlimited:
                lifeAmountText.gameObject.SetActive(false);
                lifeTimerFullTxt.SetActive(false);
                lifeTimerCountTxt.gameObject.SetActive(false);
                break;

            case LifeUiState.Full:
                lifeAmountText.gameObject.SetActive(true);
                lifeTimerFullTxt.SetActive(true);
                lifeTimerCountTxt.gameObject.SetActive(false);
                break;

            case LifeUiState.Timer:
                lifeAmountText.gameObject.SetActive(true);
                lifeTimerFullTxt.SetActive(false);
                lifeTimerCountTxt.gameObject.SetActive(true);
                break;
        }
    }

    // ── Unlimited Lives UI ─────────────────────────────────────────────────────

    private void StartUnlimitedUI(DateTime expiry)
    {
        unlimitedIcon.SetActive(true);
        unlimitedTimerTxt.gameObject.SetActive(true);

        _lastUnlimitedSec = -1;
        UpdateUnlimitedTimer();   // ilk karede eski metin görünmesin
    }

    private void StopUnlimitedUI()
    {
        unlimitedIcon.SetActive(false);
        unlimitedTimerTxt.gameObject.SetActive(false);
    }

    void UpdateUnlimitedTimer()
    {
        int sec = Mathf.Max(0, (int)Math.Ceiling((_lifeManager.UnlimitedLivesExpiry - DateTime.UtcNow).TotalSeconds));
        if (sec == _lastUnlimitedSec) return;
        _lastUnlimitedSec = sec;

        int h = sec / 3600;
        int m = (sec % 3600) / 60;
        int s = sec % 60;

        if (h > 0) unlimitedTimerTxt.SetText("{0}:{1:00}:{2:00}", h, m, s);
        else unlimitedTimerTxt.SetText("{0:00}:{1:00}", m, s);
    }

    void PunchPanel()
    {
        UIManager.Instance.PanelPunchAnimation(gameObject);
    }
}