using System;
using System.Collections.Generic;
using UnityEngine;

public class ChessBoardModel : MonoBehaviour
{
    public const int TILE_COUNT = 7;

    private Tile[,] board = new Tile[TILE_COUNT, TILE_COUNT];
    private Piece[,] pieces = new Piece[TILE_COUNT, TILE_COUNT];
    public Tile[,] Board { get => board; set => board = value; }
    public Piece[,] Pieces { get => pieces; set => pieces = value; }

    [SerializeField] private PieceGenerator pieceGenerator;
    [SerializeField] private TileGenerator tileGenerator;
    [SerializeField] private PieceMover pieceMover;
    [SerializeField] private PieceFighter pieceFighter;

    public Teams CurrentTeam { get; set; }
    public List<Piece> BlackPieces { get; set; }
    public List<Piece> WhitePieces { get; set; }

    public bool isGameOver;
    public bool IsResetting { get; set; }

    public event EventHandler<OnGameFinishedEventArgs> OnGameFinished;
    public event Action<Piece> OnPieceRegenerated; // <-- NEW EVENT

    public class OnGameFinishedEventArgs : EventArgs
    {
        public Teams WinnerTeam { get; set; }
    }

    private void Start()
    {
        tileGenerator.model = this;
        IsResetting = true;

        BlackPieces = pieceGenerator.BlackPieces;
        WhitePieces = pieceGenerator.WhitePieces;

        board = tileGenerator.InitializePositions(TILE_COUNT, 1);
        Reset(); 
    }

    public void Reset()
    {
        IsResetting = true;
        CurrentTeam = Teams.Black;
        isGameOver = false;

        pieces = new Piece[TILE_COUNT, TILE_COUNT];

        pieceGenerator.RandomizePositionsForNewGame();

        Regenerate();
        Debug.Log(BlackPieces[0].Position);
        IsResetting = false;
    }

    public void GameOver(Teams winner)
    {
        isGameOver = true;
        IsResetting = true;
        OnGameFinished?.Invoke(this, new OnGameFinishedEventArgs { WinnerTeam = winner });
        Reset();
    }

    public void Regenerate()
    {
        foreach (Piece p in BlackPieces)
        {
            p.Regenerate();
            OnPieceRegenerated?.Invoke(p); // <-- NOTIFY VIEWS
        }
        foreach (Piece p in WhitePieces)
        {
            p.Regenerate();
            OnPieceRegenerated?.Invoke(p); // <-- NOTIFY VIEWS
        }
        RefreshAllDirections();
    }

    public void RefreshAllDirections()
    {
        foreach (Piece p in BlackPieces)
        {
            p.RefreshDirections();
        }
        foreach (Piece p in WhitePieces)
        {
            p.RefreshDirections();
        }
    }

    public float[] GetFlattenedBoardState()
    {
        float[] state = new float[TILE_COUNT * TILE_COUNT];
        for (int i = 0; i < TILE_COUNT; i++)
        {
            for (int j = 0; j < TILE_COUNT; j++)
            {
                Piece p = pieces[i, j];
                state[i * TILE_COUNT + j] = p == null ? 0f :
                                            p.IsKing ? 2f :
                                            p.Team == Teams.Black ? 1f : -1f;
            }
        }
        return state;
    }

    public bool[] GetAvailableBlackPieces()
    {
        bool[] mask = new bool[BlackPieces.Count];
        for (int i = 0; i < BlackPieces.Count; i++)
        {
            Piece p = BlackPieces[i];
            mask[i] = p.IsActive && Array.Exists(p.AvailableDirections, d => d);
        }
        return mask;
    }

    public bool[] GetAvailableWhitePieces()
    {
        bool[] mask = new bool[WhitePieces.Count];
        for (int i = 0; i < WhitePieces.Count; i++)
        {
            Piece p = WhitePieces[i];
            mask[i] = p.IsActive && Array.Exists(p.AvailableDirections, d => d);
        }
        return mask;
    }

    public int GetWhitePieceCount()
    {
        int count = 0;
        foreach (Piece p in WhitePieces)
        {
            if (p.IsActive) count++;
        }
        return count;
    }

    public void AddPiece(Piece piece, int x, int y) => pieces[x, y] = piece;
    public void RemovePiece(int x, int y) => pieces[x, y] = null;

    public TileGenerator GetTileGenerator() => tileGenerator;
    public PieceGenerator GetPieceGenerator() => pieceGenerator;
    public PieceMover GetPieceMover() => pieceMover;
    public PieceFighter GetPieceFighter() => pieceFighter;

    public void ChangeTeam() => CurrentTeam = CurrentTeam == Teams.White ? Teams.Black : Teams.White;
}