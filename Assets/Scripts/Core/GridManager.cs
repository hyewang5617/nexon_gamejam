using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Size")]
    public int lanes = 4;
    public int columns = 7;
    public float cellWidth = 1.5f;
    public float cellHeight = 1.5f;
    public Vector2 origin = Vector2.zero;

    private GridCell[,] cells;

    public float BaseX => origin.x - cellWidth;

    void Awake()
    {
        Instance = this;
        cells = new GridCell[lanes, columns];
        for (int l = 0; l < lanes; l++)
            for (int c = 0; c < columns; c++)
                cells[l, c] = new GridCell(l, c);
    }

    public Vector3 GetCellWorldPosition(int lane, int column)
    {
        float x = origin.x + column * cellWidth;
        float y = origin.y - lane * cellHeight;
        return new Vector3(x, y, 0f);
    }

    public Vector3 GetSpawnWorldPosition(int lane)
    {
        float x = origin.x + columns * cellWidth;
        float y = origin.y - lane * cellHeight;
        return new Vector3(x, y, 0f);
    }

    public GridCell GetCell(int lane, int column)
    {
        if (lane < 0 || lane >= lanes || column < 0 || column >= columns) return null;
        return cells[lane, column];
    }

    public GridCell[] GetLaneCells(int lane)
    {
        var result = new GridCell[columns];
        for (int c = 0; c < columns; c++) result[c] = cells[lane, c];
        return result;
    }

    public bool TryPlaceUnit(int lane, int column, DinoUnit unit)
    {
        var cell = GetCell(lane, column);
        if (cell == null || cell.IsOccupied) return false;
        cell.Occupant = unit;
        return true;
    }

    public void ClearCell(int lane, int column)
    {
        var cell = GetCell(lane, column);
        if (cell != null) cell.Occupant = null;
    }

    public bool WorldToCell(Vector3 worldPos, out int lane, out int column)
    {
        column = Mathf.RoundToInt((worldPos.x - origin.x) / cellWidth);
        lane = Mathf.RoundToInt((origin.y - worldPos.y) / cellHeight);
        return lane >= 0 && lane < lanes && column >= 0 && column < columns;
    }
}
