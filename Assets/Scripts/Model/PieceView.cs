using UnityEngine;

public class PieceView : MonoBehaviour
{
    public Vector3 WorldPosition { get; set; }
    public PieceManager PieceManager { get; set; }
    public Piece Piece { get; set; }

    private const float TILE_SIZE = 1f;

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    public void Subscribe()
    {
        if (PieceManager?.chessboard?.model == null) return;

        PieceManager.chessboard.model.GetPieceMover().OnPieceMoved += PieceView_OnPieceMoved;
        PieceManager.chessboard.model.GetPieceFighter().OnDestroyPiece += PieceView_OnDestroyPiece;
        PieceManager.chessboard.model.OnPieceRegenerated += PieceView_OnPieceRegenerated; // <-- NEW
    }

    private void Unsubscribe()
    {
        if (PieceManager?.chessboard?.model == null) return;

        PieceManager.chessboard.model.GetPieceMover().OnPieceMoved -= PieceView_OnPieceMoved;
        PieceManager.chessboard.model.GetPieceFighter().OnDestroyPiece -= PieceView_OnDestroyPiece;
        PieceManager.chessboard.model.OnPieceRegenerated -= PieceView_OnPieceRegenerated; // <-- NEW
    }

    private void PieceView_OnDestroyPiece(Piece p)
    {
        if (Piece == p)
        {
            gameObject.SetActive(false);
        }
    }

    private void PieceView_OnPieceMoved(float x, float y, Piece p)
    {
        if (Piece == p)
        {
            transform.position = new Vector3(x + transform.position.x, 0, y + transform.position.z);
        }
    }

 
    private void PieceView_OnPieceRegenerated(Piece p)
    {
        if (Piece == p)
        {
            transform.position = new Vector3(p.Position.x * TILE_SIZE, 0, p.Position.y * TILE_SIZE);
        }
    }
}