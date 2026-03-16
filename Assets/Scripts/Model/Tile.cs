using UnityEngine;
public class Tile
{
    public bool IsCorner { get; set; }
    public Vector2Int Position { get; set; }
    
    public bool IsSelectable { get; set; }
    public ChessBoardModel Model { get; set; }

    public Tile(bool isCorner, Vector2Int position, ChessBoardModel model)
    {
        IsCorner = isCorner;
        Position = position;
        Model = model;
    }
    public override string ToString()
    {
        return Position.ToString();
    }
}
