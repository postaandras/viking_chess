using System;
using System.Collections.Generic;
using UnityEngine;

public class PieceGenerator : MonoBehaviour
{
    [SerializeField] private ChessBoardModel model;
    [SerializeField] private bool useRandom = true; // True = random per episode, False = fixed layout

    public event Action<float, int, int, Piece, int> OnPieceGenerated;

    private List<Piece> blackPieces = new();
    private List<Piece> whitePieces = new();

    private List<Vector2Int> blackPiecePositions = new();
    private List<Vector2Int> whitePiecePositions = new();
    private List<Vector2Int> kingPiecePositions = new();

   
    private const int BLACK_COUNT = 4;   // non‑king defenders
    private const int WHITE_COUNT = 8;   // attackers
    private const int KING_COUNT = 1;    // king

    public List<Piece> BlackPieces => blackPieces;
    public List<Piece> WhitePieces => whitePieces;

    private void Awake()
    {
        CreatePiecePools();
    }

    
    private void CreatePiecePools()
    {
        if (useRandom)
            GenerateRandomPositions(ChessBoardModel.TILE_COUNT);
        else
            SetFixedPositions(ChessBoardModel.TILE_COUNT);

        foreach (Vector2Int pos in blackPiecePositions)
        {
            Piece piece = new Piece();
            piece.Initialize(pos, model, Teams.Black, false);
            blackPieces.Add(piece);
            OnPieceGenerated?.Invoke(1f, pos.x, pos.y, piece, 0); // prefabIndex 0
        }

        foreach (Vector2Int pos in whitePiecePositions)
        {
            Piece piece = new Piece();
            piece.Initialize(pos, model, Teams.White, false);
            whitePieces.Add(piece);
            OnPieceGenerated?.Invoke(1f, pos.x, pos.y, piece, 1); // prefabIndex 1
        }

        foreach (Vector2Int pos in kingPiecePositions)
        {
            Piece piece = new Piece();
            piece.Initialize(pos, model, Teams.Black, true);
            blackPieces.Add(piece);
            OnPieceGenerated?.Invoke(1f, pos.x, pos.y, piece, 2); // prefabIndex 2
        }
    }

    
    public void RandomizePositionsForNewGame()
    {
        if (!useRandom) return; 
        GenerateRandomPositions(ChessBoardModel.TILE_COUNT);

        int blackIndex = 0;
        foreach (Piece piece in blackPieces)
        {
            if (piece.IsKing) continue; // handle king separately
            if (blackIndex >= blackPiecePositions.Count) break;
            piece.OriginalPosition = blackPiecePositions[blackIndex++];
        }

        int whiteIndex = 0;
        foreach (Piece piece in whitePieces)
        {
            if (whiteIndex >= whitePiecePositions.Count) break;
            piece.OriginalPosition = whitePiecePositions[whiteIndex++];
        }

        Piece king = blackPieces.Find(p => p.IsKing);
        if (king != null && kingPiecePositions.Count > 0)
        {
            king.OriginalPosition = kingPiecePositions[0];
        }
    }

    
    private void GenerateRandomPositions(int boardSize)
    {
        blackPiecePositions.Clear();
        whitePiecePositions.Clear();
        kingPiecePositions.Clear();

        List<Vector2Int> availableCells = new();
        for (int x = 0; x < boardSize; x++)
        {
            for (int y = 0; y < boardSize; y++)
            {
                // Skip corners (0,0), (0,size-1), (size-1,0), (size-1,size-1)
                if ((x == 0 || x == boardSize - 1) && (y == 0 || y == boardSize - 1))
                    continue;
                availableCells.Add(new Vector2Int(x, y));
            }
        }

        for (int i = 0; i < availableCells.Count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, availableCells.Count);
            (availableCells[i], availableCells[randomIndex]) = (availableCells[randomIndex], availableCells[i]);
        }

        int index = 0;
        for (int i = 0; i < BLACK_COUNT; i++)
            blackPiecePositions.Add(availableCells[index++]);
        for (int i = 0; i < WHITE_COUNT; i++)
            whitePiecePositions.Add(availableCells[index++]);
        for (int i = 0; i < KING_COUNT; i++)
            kingPiecePositions.Add(availableCells[index++]);
    }

    private void SetFixedPositions(int size)
    {
        blackPiecePositions.Clear();
        whitePiecePositions.Clear();
        kingPiecePositions.Clear();

        double midpoint = Math.Floor((double)size / 2d);
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                Vector2Int pos = new(i, j);
                if (IsKingPosition(i, j, midpoint))
                    kingPiecePositions.Add(pos);
                else if (IsBlackPosition(i, j, midpoint))
                    blackPiecePositions.Add(pos);
                else if (IsWhitePosition(i, j, midpoint, size))
                    whitePiecePositions.Add(pos);
            }
        }
    }

    private bool IsKingPosition(int i, int j, double midpoint) => i == j && i == midpoint;
    private bool IsBlackPosition(int i, int j, double midpoint) =>
        Math.Abs(i - midpoint) == 1 && j == midpoint || Math.Abs(j - midpoint) == 1 && i == midpoint;
    private bool IsWhitePosition(int i, int j, double midpoint, int size) =>
        (i == midpoint && (Math.Abs(0 - j) <= 1 || Math.Abs(size - 1 - j) <= 1)) ||
        (j == midpoint && (Math.Abs(0 - i) <= 1 || Math.Abs(size - 1 - i) <= 1));
}