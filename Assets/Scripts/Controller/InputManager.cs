using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    [SerializeField] private Chessboard chessboard;
    private Camera _mainCamera;

    private void Start()
    {
        _mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            HandleMouseClick();
        }
    }

    private void HandleMouseClick()
    {
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            PieceView pieceView = hit.transform.GetComponent<PieceView>();
            TileView tileView = hit.transform.GetComponent<TileView>();

            if (pieceView != null)
            {
                ProcessPieceClick(pieceView);
            }
            else if (tileView != null)
            {
                ProcessTileClick(tileView);
            }
        }
    }

    private void ProcessPieceClick(PieceView pieceView)
    {
        if (pieceView.Piece.IsActive && pieceView.Piece.Model == chessboard.model)
        {
            chessboard.PiecePicked(pieceView.Piece);
        }
    }

    private void ProcessTileClick(TileView tileView)
    {
        if (tileView.IsSelectable && tileView.Tile.Model == chessboard.model)
        {
            chessboard.TilePicked(tileView.Tile);
        }
    }
}
