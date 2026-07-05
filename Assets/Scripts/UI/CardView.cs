using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    public Image icon;
    public Text nameLabel;
    public Text costLabel;
    public Button button;

    public void Setup(CardInstance card, PlacementController placement)
    {
        if (icon != null) icon.sprite = card.baseData.icon;
        if (nameLabel != null) nameLabel.text = card.GetDisplayName();
        if (costLabel != null) costLabel.text = card.GetCost().ToString();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => placement.SelectCard(card));
    }
}
