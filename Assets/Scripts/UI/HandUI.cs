using UnityEngine;

public class HandUI : MonoBehaviour
{
    public DeckManager deckManager;
    public PlacementController placementController;
    public Transform handContainer;
    public GameObject cardViewPrefab;

    void OnEnable()
    {
        if (deckManager != null) deckManager.OnHandChanged += Refresh;
    }

    void OnDisable()
    {
        if (deckManager != null) deckManager.OnHandChanged -= Refresh;
    }

    void Start() => Refresh();

    private void Refresh()
    {
        foreach (Transform child in handContainer) Destroy(child.gameObject);

        foreach (var card in deckManager.Hand)
        {
            var go = Instantiate(cardViewPrefab, handContainer);
            go.GetComponent<CardView>().Setup(card, placementController);
        }
    }
}
