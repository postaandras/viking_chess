using UnityEngine;
using UnityEngine.UIElements;

public class Piece
{
    public Teams Team { get; set; }
    public Vector2Int OriginalPosition { get; set; }
    public Vector2Int Position { get; set; }
    public bool IsActive { get; set; }
    
    private bool _isKing = false;

    public bool IsKing { get => _isKing; set => _isKing = value; }
    public ChessBoardModel Model { get; set; }

    readonly Vector2Int[] directions = { Vector2Int.left, Vector2Int.down, Vector2Int.right, Vector2Int.up };
    bool[] availableDirections = new bool[4];
    public bool[] AvailableDirections { get => availableDirections; set => availableDirections = value; }



    public void Initialize(Vector2Int position, ChessBoardModel model, Teams team, bool isKing)
    {
        IsActive = true;
        Position = position;
        OriginalPosition = position;
        Model = model;

        Team = team;
        _isKing = isKing;
        Model.AddPiece(this, (int)position.x, (int)position.y);
    }

    public void RefreshDirections()
    {
        for (int i = 0; i < 4; i++)
        {
            availableDirections[i] = checkDirection(directions[i]);
        }
       
    }

    private bool checkDirection(Vector2Int direction)
    {
        int x = Position.x + direction[0];
        int y = Position.y + direction[1];
        //Debug.Log($"Checked direction is: {x},{y}");

        if (x < 0 || x >= ChessBoardModel.TILE_COUNT || y < 0
            || y >= ChessBoardModel.TILE_COUNT) return false;
        var piece = Model.Pieces[x, y];

        if (this._isKing)
        {
            return (piece != null);
            
        }
        return piece != null && !Model.Board[x, y].IsCorner;




    }

    public void Regenerate()
    {
        IsActive = true;
        Position = OriginalPosition;
        Model.AddPiece(this, (int)Position.x, (int)Position.y);
    }

    public void DestroyPiece()
    {
        IsActive = false;
        Model.RemovePiece((int)Position.x, (int)Position.y);
    }

    
}