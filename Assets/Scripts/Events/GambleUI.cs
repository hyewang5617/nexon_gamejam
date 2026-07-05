using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GambleUI : MonoBehaviour
{
    public GameObject panel;
    public Text infoText;
    public Button attemptButton;
    public Button skipButton;

    [Range(0f, 1f)] public float successChance = 0.5f;
    [Range(0f, 1f)] public float healthRiskFraction = 0.2f;

    private Action onComplete;
    private List<DinoCardData> rewardPool;

    public void Show(List<DinoCardData> pool, Action onComplete)
    {
        rewardPool = pool;
        this.onComplete = onComplete;
        panel.SetActive(true);
        infoText.text = $"베이스 체력 {healthRiskFraction * 100:0}%를 걸고 도박합니다. 성공 시 강화된 희귀 카드 획득, 실패 시 체력 감소.";

        attemptButton.onClick.RemoveAllListeners();
        attemptButton.onClick.AddListener(Attempt);
        skipButton.onClick.RemoveAllListeners();
        skipButton.onClick.AddListener(Close);
    }

    private void Attempt()
    {
        if (UnityEngine.Random.value <= successChance)
        {
            var card = rewardPool[UnityEngine.Random.Range(0, rewardPool.Count)];
            GameManager.Instance.PlayerDeck.Add(new CardInstance(card, 1));
            infoText.text = $"성공! {card.displayName}+1 획득";
        }
        else
        {
            float risk = GameManager.Instance.CurrentBaseHealth * healthRiskFraction;
            GameManager.Instance.CurrentBaseHealth = Mathf.Max(1f, GameManager.Instance.CurrentBaseHealth - risk);
            infoText.text = "실패... 베이스 체력이 감소했습니다.";
        }

        Close();
    }

    private void Close()
    {
        panel.SetActive(false);
        onComplete?.Invoke();
    }
}
