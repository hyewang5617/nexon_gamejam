using UnityEngine;
using UnityEngine.EventSystems;

public class PlacementController : MonoBehaviour
{
    public GridManager grid;
    public DeckManager deck;
    public EnergyManager energy;

    private CardInstance selectedCard;

    public void SelectCard(CardInstance card)
    {
        selectedCard = card;
    }

    void Update()
    {
        if (selectedCard == null) return;
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldPos.z = 0f;

        if (grid.WorldToCell(worldPos, out int lane, out int column))
        {
            TryPlace(lane, column);
        }
    }

    private void TryPlace(int lane, int column)
    {
        var cell = grid.GetCell(lane, column);
        if (cell == null || cell.IsOccupied) return;

        int cost = selectedCard.GetCost();
        if (!energy.CanAfford(cost)) return;

        energy.Spend(cost);

        var go = Instantiate(selectedCard.baseData.unitPrefab, grid.GetCellWorldPosition(lane, column), Quaternion.identity);
        var unit = go.GetComponent<DinoUnit>();
        unit.Init(selectedCard, lane, column, grid);
        grid.TryPlaceUnit(lane, column, unit);

        deck.PlayCard(selectedCard);
        selectedCard = null;
    }
}
