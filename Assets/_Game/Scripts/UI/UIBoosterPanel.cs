using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBoosterPanel : MonoBehaviour
{
    [SerializeField] BoosterType boosterType;
    [SerializeField] CurrencyType currencyType;
    [SerializeField] IconType IconType;

    [SerializeField] TextMeshProUGUI amountTxt;
    [SerializeField] TextMeshProUGUI boosterDesp;
    [SerializeField] TextMeshProUGUI boosterAddDesp;
    [SerializeField] BoosterSO boosterSO;
    [SerializeField] RectTransform targetFly;

    [SerializeField] Image boosterImage;

    private void OnEnable()
    {
        Setup();
        amountTxt.SetText("{0}", boosterSO.price);
    }

    void Setup()
    {
        boosterImage.sprite = boosterSO.BoosterIcon;
        boosterDesp.SetText(boosterSO.BoosterDescription);
        boosterAddDesp.SetText(boosterSO.BoosterAddDescription);
    }

    public void BuyBooster()
    {
        if (!CurrencyManager.Instance.Has(currencyType, boosterSO.price)) return;
        CurrencyManager.Instance.TrySpend(currencyType, boosterSO.price);

        RewardService.Instance.Grant(
            new[] { 
                new RewardItem 
                { 
                    type = RewardType.Booster, 
                    booster = boosterType, 
                    amount = 1 
                }},
            RewardSource.UIShop, boosterType.ToString());
        Reward();

        Analytics.Service.LogResourceSpend(boosterType.ToString(), 1, "booster_panel");

        UIManager.Instance.ClosePanel();
    }

    void Reward()
    {
        if(targetFly == null)
        {
            Debug.Log("Fly Target Boþ");
            return;
        }
        RewardFlyService.Instance.Play(
            new[]
            {
                new RewardItem
                {
                    type = RewardType.Booster,
                    booster = boosterType,
                    amount = 1
                }
            }, targetFly);
    }
}
