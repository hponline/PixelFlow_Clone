using DG.Tweening;
using System;
using UnityEngine;

public class UIIntroController : MonoBehaviour
{
    [SerializeField] RectTransform topSide;
    [SerializeField] RectTransform botSide;

    [SerializeField] Vector3 topSideTargetY = new Vector3(0, -80, 0);
    [SerializeField] Vector3 botSideTargetY = new Vector3(0, 0, 0);

    [SerializeField, Range(0,1)] float duration = 0.5f;
    [SerializeField] Ease ease = Ease.OutCubic;

    Vector3 startTopSidePos;
    Vector3 startBotSidePos;

    Sequence seq;

    private void Awake()
    {
        startTopSidePos = topSide.anchoredPosition;
        startBotSidePos = botSide.anchoredPosition;
    }

    private void Start()
    {
        Show();
    }

    void Show() => Play(topSideTargetY, botSideTargetY);
    void Hide() => Play(startTopSidePos, startBotSidePos);

    void Play(Vector2 topTarget, Vector2 botTarget)
    {
        seq?.Kill();
        seq = DOTween.Sequence().SetLink(gameObject);
        seq.Join(topSide.DOAnchorPos(topTarget, duration).SetEase(ease));
        seq.Join(botSide.DOAnchorPos(botTarget, duration).SetEase(ease));
    }

    public void ShowPanel(bool open)
    {
        if (open)
            Show();
        else
            Hide();
    }

}
