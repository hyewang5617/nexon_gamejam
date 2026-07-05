using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    public GameObject panel;
    public Transform listContainer;
    public GameObject cardButtonPrefab;

    private Action onComplete;

    public void Show(List<CardInstance> deck, Action onComplete)
    {
        this.onComplete = onComplete;
        panel.SetActive(true);

        foreach (Transform child in listContainer) Destroy(child.gameObject);

        foreach (var card in deck)
        {
            var go = Instantiate(cardButtonPrefab, listContainer);
            var label = go.GetComponentInChildren<Text>();
            if (label != null) label.text = $"{card.GetDisplayName()} (Lv.{card.upgradeLevel})";

            var button = go.GetComponent<Button>();
            var captured = card;
            button.onClick.AddListener(() => Choose(captured));
        }
    }

    private void Choose(CardInstance card)
    {
        card.upgradeLevel++;
        panel.SetActive(false);
        onComplete?.Invoke();
    }
}
