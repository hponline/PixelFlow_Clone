using System.Collections.Generic;
using System;
using UnityEngine;


public class RewardService : MonoBehaviour
{
    public static RewardService Instance { get; private set; }

    public event Action<IReadOnlyList<RewardItem>, RewardSource> OnRewardGranted;

    void Awake() => Instance = this;

    public void Grant(IReadOnlyList<RewardItem> items, RewardSource source, string sourceId)
    {
        foreach (var item in items)
        {
            if (item.type == RewardType.UnlimitedLife)
            {
                if (item.durationSeconds <= 0) continue;
            }

            else if (item.amount <= 0) continue;

            switch (item.type)
            {
                case RewardType.Currency:
                    CurrencyManager.Instance.Add(item.currency, item.amount);
                    break;
                case RewardType.Life:
                    LifeManager.Instance.Add(item.amount);
                    break;
                case RewardType.UnlimitedLife:
                    LifeManager.Instance.ActivateUnlimitedLives(item.durationSeconds);
                    break;
                case RewardType.Booster:
                    BoosterManager.Instance.AddBooster(item.booster, item.amount);
                    break;
            }

            var name = item.type switch
            {
                RewardType.Currency => item.currency.ToString(),
                RewardType.Booster => item.booster.ToString(),
                RewardType.UnlimitedLife => "UnlimitedLife",
                _ => "Life"
            };
            int amount = item.type == RewardType.UnlimitedLife ? 1 : item.amount;
            // Analytics: resource earn eventi (item, amount, source, sourceId)
            Analytics.Service.LogResourceEarn(name, amount, source.ToString(), sourceId);

        }
        OnRewardGranted?.Invoke(items, source);
    }
}