public class GridCell
{
    public readonly int Lane;
    public readonly int Column;
    public DinoUnit Occupant;
    public bool IsOccupied => Occupant != null;

    public GridCell(int lane, int column)
    {
        Lane = lane;
        Column = column;
    }
}
