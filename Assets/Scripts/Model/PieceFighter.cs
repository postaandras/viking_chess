using System;
using Unity.VisualScripting;
using UnityEngine;

public class PieceFighter : MonoBehaviour
{
    [SerializeField] private ChessBoardModel model;
    Piece[,] currentPieces;
    int tileCount;
    int[][] directions = { new int[] { -1, 0 }, new int[] { 1, 0 }, new int[] { 0, -1 }, new int[] { 0, 1 } };

    public event Action<Piece> OnDestroyPiece;

    private void Awake()
    {
        tileCount = ChessBoardModel.TILE_COUNT;
    }
    public bool CheckAdjacentTiles(Piece attackingPiece)
    {
        Vector2Int pos = attackingPiece.Position;
        currentPieces = model.Pieces;
        bool pieceDestroyed = false;


        foreach (var dir in directions)
        {
            int x = pos.x + dir[0], y = pos.y + dir[1];
            int nextX = x + dir[0], nextY = y + dir[1];

            if (IsInBounds(nextX, nextY))
                pieceDestroyed |= TryDestroyEnemy(currentPieces[x, y], currentPieces[nextX, nextY]);
        }

        return pieceDestroyed;
    }

    private bool TryDestroyEnemy(Piece possibleEnemy, Piece possibleFriend)
    {
        if (possibleEnemy == null || possibleFriend == null) return false;
        
        if (!possibleEnemy.IsActive || !possibleFriend.IsActive) return false;
        Teams currentTeam = model.CurrentTeam;
        if (possibleEnemy.Team == currentTeam || possibleFriend.Team != currentTeam) return false;

        if (!possibleEnemy.IsKing)
        {
            /*Debug.Log($"Piece {possibleEnemy.Team}{possibleEnemy.IsActive} destroyed" +
                $"by {possibleFriend.Team}{possibleFriend.IsActive} and {model.CurrentTeam}");*/
            possibleEnemy.DestroyPiece();
            OnDestroyPiece?.Invoke(possibleEnemy);
            return true;
        }
        /*else
        {
            CheckKingRemoval(possibleEnemy);
        }*/

            return false;
    }

    public void CheckKingRemoval(Piece king)
    {
        Vector2Int pos = king.Position;
        if (!IsSurroundedByEnemies(pos)) return;
        model.isGameOver = true;
    }

    private bool IsSurroundedByEnemies(Vector2Int pos)
    {
        Teams enemyTeam = model.CurrentTeam;
        foreach (var dir in directions)
    {
            int x = pos.x + dir[0], y = pos.y + dir[1];
            if (!IsInBounds(x, y) || currentPieces[x,y] == null || !currentPieces[x, y].IsActive || currentPieces[x, y].Team != enemyTeam)
                return false;
        }

        return true;
    }

    private bool IsInBounds(int x, int y) => x >= 0 && x < tileCount && y >= 0 && y < tileCount;
}
