using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardRewardUI : MonoBehaviour
{
    public GameObject panel;
    public Button[] cardButtons;
    public Text[] cardLabels;

    private Action onComplete;

    public void Show(List<DinoCardData> pool, Action onComplete)
    {
        this.onComplete = onComplete;
        panel.SetActive(true);

        var choices = PickRandom(pool, cardButtons.Length);
        for (int i = 0; i < cardButtons.Length; i++)
        {
            if (i >= choices.Count)
            {
                cardButtons[i].gameObject.SetActive(false);
                continue;
            }

            cardButtons[i].gameObject.SetActive(true);
            var card = choices[i];
            cardLabels[i].text = $"{card.displayName} (코스트 {card.cost})";
            cardButtons[i].onClick.RemoveAllListeners();
            cardButtons[i].onClick.AddListener(() => Choose(card));
        }
    }

    private void Choose(DinoCardData card)
    {
        GameManager.Instance.PlayerDeck.Add(new CardInstance(card));
        panel.SetActive(false);
        onComplete?.Invoke();
    }

    private List<DinoCardData> PickRandom(List<DinoCardData> source, int count)
    {
        var copy = new List<DinoCardData>(source);
        var result = new List<DinoCardData>();
        for (int i = 0; i < count && copy.Count > 0; i++)
        {
            int idx = UnityEngine.Random.Range(0, copy.Count);
            result.Add(copy[idx]);
            copy.RemoveAt(idx);
        }
        return result;
    }
}
