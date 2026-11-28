using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] UIIntroController _UIIntroController;

    public GameObject[] panels;

    [Header("Flow Panels")]
    [SerializeField] GameObject loadingPanel;
    [SerializeField] GameObject menuPanel;
    [SerializeField] GameObject[] hudPanels;
    [SerializeField] Slider loadingBar;

    [Header("UIPanels")]
    [SerializeField] GameObject settingPanel;
    [SerializeField] GameObject coinPanel;
    [SerializeField] GameObject losePanel;
    [SerializeField] GameObject winPanel;
    [SerializeField] GameObject boosterPlatePanel;
    [SerializeField] GameObject boosterPanel2;
    [SerializeField] GameObject boosterPanel3;

    [Header("FpsPanels")]
    [SerializeField] TextMeshProUGUI fpsCounter;


    GameObject _pausePopup;

    private void Awake()
    {
        Instance = this;
    }
    private void OnEnable()
    {
        GameManager.Instance.OnStateChanged += ApplyState;
        GameManager.Instance.OnLoadingProgress += SetLoadingProgress;
    }
    private void OnDisable()
    {
        GameManager.Instance.OnStateChanged -= ApplyState;
        GameManager.Instance.OnLoadingProgress -= SetLoadingProgress;
    }

    private void Update()
    {
        ShowFpsCount();
    }

    void ApplyState(GameState state)
    {
        bool inGame = state == GameState.Playing || state == GameState.Paused
                   || state == GameState.Win || state == GameState.Lose;

        Show(loadingPanel, state == GameState.Loading);
        Show(menuPanel, state == GameState.MainMenu);
        foreach (var hud in hudPanels) // ???
            Show(hud, inGame);

        foreach (var panel in panels) // ???
            panel.SetActive(false);

        GameObject popup = null;
        if (state == GameState.Win) popup = winPanel;
        else if (state == GameState.Lose) popup = losePanel;
        else if (state == GameState.Paused) popup = _pausePopup;

        if (popup != null)
        {
            PanelPunchAnimation(popup); // yeni punch animi buraya taþýmýþ -- yukarýdaki ama booster, shop popuplarýný koymamýþ!!!
            popup.SetActive(true);
        }

        if (state != GameState.Paused)
            _pausePopup = null;

        if (state == GameState.Playing) // ?? shop ekranýnda veya diðer boosterlar ile çakýþma olabilir kontrol et!!!
            _UIIntroController.ShowPanel(true);
    }

    void SetLoadingProgress(float value)
    {
        if (loadingBar != null)
            loadingBar.value = value;
    }

    static void Show(GameObject go, bool value)
    {
        if (go != null)
            go.SetActive(value);
    }

    // [5] HUD butonlarýndan çaðrýlýr. State'i artýk UIManager deðil GameManager deðiþtirir.
    public void ShowPanel(GameObject targetPanel)
    {
        var state = GameManager.Instance.CurrentState;

        if (state == GameState.Playing) // ?? booster, coin, shop panelleri açýlýrken punch olmuyor!!!
        {
            _pausePopup = targetPanel;
            GameManager.Instance.Pause();
        }
        else if (state == GameState.Paused) // ?? buraya gerek olmayabilir ya da oyun pause >>> pause panel deðiþimleri olabilir!!!
        {
            _pausePopup = targetPanel;
            ApplyState(GameState.Paused);
        }
        // Loading / MainMenu / Win / Lose'da popup açýlmaz // bu butonlara ne atanacak geçiþ nasýl olacak bak!!!
    }

    public void ClosePanel()
    {
        GameManager.Instance.Resume();
    }

    public void PanelPunchAnimation(GameObject rectTransform)
    {
        rectTransform.transform.DOKill(true);
        rectTransform.transform.DOPunchScale(new Vector3(0.3f, 0.3f, 0.3f), GameTags.Animation.DOTWEEN_ANIM_DURATION, 5, 1f).SetUpdate(true);
    }

    #region UIButton

    public void BoosterPlateButton()
    {
        ShowPanel(boosterPlatePanel);
    }

    public void SettingButton()
    {
        ShowPanel(settingPanel);
    }

    public void CoinButton()
    {
        ShowPanel(coinPanel);
    }

    public void PlayButton()
    {
        GameManager.Instance.StartGame();
    }

    public void HomeButton()
    {
        GameManager.Instance.QuitToMenu();
    }

    #endregion

    void ShowFpsCount()
    {
        float fps = 1f / Time.deltaTime;
        fpsCounter.SetText("FPS: {0}", Mathf.RoundToInt(fps));
    }
}
