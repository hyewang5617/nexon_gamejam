using System;
using UnityEngine;

public class EventUIRoot : MonoBehaviour
{
    public CardRewardUI cardRewardUI;
    public UpgradeUI upgradeUI;
    public GambleUI gambleUI;

    public void ShowEvent(MapEventType type, StageData stage, Action onComplete)
    {
        switch (type)
        {
            case MapEventType.CardReward:
                cardRewardUI.Show(stage.cardRewardPool, onComplete);
                break;
            case MapEventType.Upgrade:
                upgradeUI.Show(GameManager.Instance.PlayerDeck, onComplete);
                break;
            case MapEventType.Gamble:
                gambleUI.Show(stage.cardRewardPool, onComplete);
                break;
        }
    }
}
