using UnityEngine;
using System;
using TMPro;
using System.Collections;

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

    Coroutine _unlimitedCoroutine;
    LifeManager _lifeManager;

    private void OnEnable()
    {
        _lifeManager = LifeManager.Instance;
        _state = LifeUiState.None;
        _lastSec = -1;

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
            _lastSec = -1;          // geri sayım metni yeniden yazılsın
            ApplyState(state);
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
        if (_unlimitedCoroutine != null)
            StopCoroutine(_unlimitedCoroutine);

        unlimitedIcon.SetActive(true);
        unlimitedTimerTxt.gameObject.SetActive(true);
        _unlimitedCoroutine = StartCoroutine(UnlimitedCountdownCoroutine(expiry));
    }

    private void StopUnlimitedUI()
    {
        if (_unlimitedCoroutine != null)
            StopCoroutine(_unlimitedCoroutine);

        unlimitedIcon.SetActive(false);
        unlimitedTimerTxt.gameObject.SetActive(false);
    }

    private IEnumerator UnlimitedCountdownCoroutine(DateTime expiry)
    {
        while (DateTime.UtcNow < expiry)
        {
            TimeSpan remaining = expiry - DateTime.UtcNow;
            string fmt = remaining.TotalHours >= 1 ? @"h\:mm\:ss" : @"mm\:ss";
            unlimitedTimerTxt.SetText(remaining.ToString(fmt));
            yield return new WaitForSeconds(1f);
        }
        unlimitedTimerTxt.SetText("00:00");
    }

    void PunchPanel()
    {
        UIManager.Instance.PanelPunchAnimation(gameObject);
    }
}
