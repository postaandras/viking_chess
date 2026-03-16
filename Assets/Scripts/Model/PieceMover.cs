using System;
using System.Collections.Generic;
using System.Linq;
using Unity.MLAgents.Integrations.Match3;
using Unity.Sentis;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static Unity.Collections.AllocatorManager;


public class PieceMover : MonoBehaviour
{
    [SerializeField] ChessBoardModel chessboard;
    [SerializeField] PieceFighter pieceFighter;

    private int tileCount;
    private Piece movedPiece;
    private Vector2Int movedPiecePosition;
    private Vector2Int oldPosition;


    private List<Tile> tilesToHighlight;
    Vector2Int[] directions = { Vector2Int.left, Vector2Int.down, Vector2Int.right, Vector2Int.up };

    public List<Vector2Int> kingMoveHistory = new List<Vector2Int>();
    private const int MAX_HISTORY = 6;

    public event EventHandler<OnHighlightEventArgs> OnHighlight;
    public event Action<Teams> OnTurnChanged;
    public event Action<float, float, Piece> OnPieceMoved;

    int previousSurround = 0;
    int whiteSurroundingKing = 0;

    int previousKingMoves = 0;
    int kingMoves = 0;

    public int steps = 0;
    public class OnHighlightEventArgs : EventArgs
    {
        public Chessboard chessboard;
        public List<Tile> tilesToHighlight;
    }


    private void Start()
    {
        tileCount = ChessBoardModel.TILE_COUNT;

    }


    public float TilePicked(Tile t)
    {
        MovePiece(t);
        steps++;
        return MakeMove();
        
    }

    
    

    public void PiecePicked(Piece p)
    {
        //CheckAllPieces(chessboard.BlackPieces);
        movedPiece = p;
        movedPiecePosition = movedPiece.Position;
        p.RefreshDirections();
        AvailableMoves();
    }


    public bool[] CheckAllPieces(List<Piece> pieces)
    {
        int totalSize = pieces.Count * tileCount * tileCount;
        //Debug.Log(totalSize);
        bool[] mask = new bool[totalSize];

        for (int pieceIndex = 0; pieceIndex < pieces.Count; pieceIndex++)
        {
            movedPiece = pieces[pieceIndex];
            movedPiecePosition = movedPiece.Position;
            pieces[pieceIndex].RefreshDirections();
            List<Tile> availableMoves = AvailableMoves();
            foreach (var tile in availableMoves)
            {
                int index = (pieceIndex * tileCount * tileCount) + (tile.Position.x * tileCount) + tile.Position.y;
                mask[index] = true;
            }
        }
        //PrintMask(mask, pieces.Count, tileCount);
        return mask;
    }


    public void PrintMask(bool[] mask, int pieceCount, int tileCount)
    {
        for (int pieceIndex = 0; pieceIndex < pieceCount; pieceIndex++)
        {
            Debug.Log($"Piece {pieceIndex + 1}:");

            for (int x = 0; x < tileCount; x++) 
            {
                string row = "";
                for (int y = 0; y < tileCount; y++)  
                {
                    int index = (pieceIndex * tileCount * tileCount) + (x * tileCount) + y;
                    row += mask[index] ? "1 " : "0 "; 
                }
                Debug.Log(row);
            }

            Debug.Log("\n");
        }
    }

    public List<Tile> AvailableMoves()
    {
        
        this.tilesToHighlight = new List<Tile>(8);

        
        if (movedPiece.Team == chessboard.CurrentTeam) 
        {
            foreach(var dir in directions)
            {
                CheckDirectionalTiles(dir);
            }
        }
        

        OnHighlight?.Invoke(this, new OnHighlightEventArgs {tilesToHighlight = this.tilesToHighlight });
        return this.tilesToHighlight;
    }

    private void CheckDirectionalTiles(Vector2Int direction)
    {
        int x = movedPiecePosition.x;
        int y = movedPiecePosition.y;
        int distance = 0;

        while (true)
        {
            x += direction.x;
            y += direction.y;

            if (x < 0 || x >= tileCount || y < 0 || y >= tileCount) break;
            if (CheckSingleTile(x, y)) break;
            distance++;
            this.tilesToHighlight.Add(chessboard.Board[x, y]);
        }
        
    }

    private int CheckDirectionalTiles(Vector2Int direction, Vector2Int position)
    {
        int x = position.x;
        int y = position.y;
        int distance = 0;

        while (true)
        {
            x += direction.x;
            y += direction.y;

            if (x < 0 || x >= tileCount || y < 0 || y >= tileCount) break;
            if (CheckSingleTile(x, y)) break;
            distance++;
            this.tilesToHighlight.Add(chessboard.Board[x, y]);
        }
        return distance;
    }




    virtual public bool CheckSingleTile(int x, int y)
    {
        var piece = chessboard.Pieces[x, y];
        if (movedPiece.IsKing)
        {
            return (piece != null);
        }

        return piece != null || IsCorner(x, y);
        
    }

   

    private void MovePiece(Tile tile)
    {


        Vector2Int targetPos = tile.Position;
        if (movedPiecePosition == targetPos) return;

        OnPieceMoved?.Invoke(targetPos.x - movedPiecePosition.x, targetPos.y - movedPiecePosition.y, movedPiece);
        movedPiece.Position = targetPos;

        chessboard.RemovePiece(movedPiecePosition.x, movedPiecePosition.y);
        chessboard.AddPiece(movedPiece, targetPos.x, targetPos.y);

        RefreshAdjacentPieces(movedPiecePosition);
        RefreshAdjacentPieces(targetPos);

        oldPosition = movedPiecePosition;
        movedPiecePosition = movedPiece.Position;
    }


    private void RefreshAdjacentPieces(Vector2Int position)
    {

        foreach (var dir in directions)
        {
            Vector2Int adjacentPos = position + dir;
            if (adjacentPos.x < 0 || adjacentPos.x >= ChessBoardModel.TILE_COUNT ||
                adjacentPos.y < 0 || adjacentPos.y >= ChessBoardModel.TILE_COUNT)
                continue;

            var piece = chessboard.Pieces[adjacentPos.x, adjacentPos.y];
            if (piece != null)
            {
                piece.RefreshDirections();
                //Debug.Log($"Available Directions for {piece.GetPosition()}" + string.Join(", ", piece.getDirections()));
            }
        }
    }
    int CalculateKingMoves()
    {
        int availableMoves = 0;

        foreach (var dir in directions)
        {
            availableMoves += CheckDirectionalTiles(dir, chessboard.BlackPieces.Last().Position);
        }

        return availableMoves;
    }


    public float MakeMove()
    {
        
        float reward = 0f;
        OnHighlight?.Invoke(this, new OnHighlightEventArgs { tilesToHighlight = new List<Tile>() });
        if (IsCorner(movedPiecePosition.x, movedPiecePosition.y) || chessboard.GetWhitePieceCount() < 4)
        {
            chessboard.GameOver(Teams.Black);
        }
        else
        {
            previousKingMoves = kingMoves;
            previousSurround = whiteSurroundingKing;
            bool pieceDestroyed = pieceFighter.CheckAdjacentTiles(movedPiece);
            kingMoves = CalculateKingMoves();
            whiteSurroundingKing = CountSurroundingEnemies(chessboard.BlackPieces.Last().Position);
           
            
            

            

            if(chessboard.CurrentTeam == Teams.White)
            {
                if (whiteSurroundingKing == 4)
                {
                    chessboard.isGameOver = true;
                }

                /*int mobilityReduction = previousKingMoves - kingMoves;
                int distance = GetDistanceToKing(movedPiecePosition);
                int oldDistance = GetDistanceToKing(oldPosition);


                if (mobilityReduction > 0)
                {
                    reward += mobilityReduction * 0.015f;
                    if (distance == 1)
                    {
                        if (whiteSurroundingKing == 3)
                        {
                            reward += 0.1f;
                        }
                        else
                        {
                            reward += 0.04f;
                        }

                    }
                }
                else if (mobilityReduction < 0 )
                {
                    reward += mobilityReduction * 0.03f;
                    if(oldDistance == 1)
                    {
                        if (whiteSurroundingKing == 2)
                        {
                            reward -= 0.2f;
                        }
                        else
                        {
                            reward -= 0.08f;
                        }
                    }
                    
                }*/





                //reward -= 0.0015f;
                //Debug.Log(reward);

            }

            

            if (movedPiece.Team == Teams.Black)
            {
                whiteSurroundingKing = CountSurroundingEnemies(chessboard.BlackPieces.Last().Position);
                int mobilityReduction = previousKingMoves - kingMoves;
                /*reward -= mobilityReduction * 0.15f;

                */
                if (pieceDestroyed)
                {
                    //reward += 0.05f;
                }
            }

            if (movedPiece.IsKing)
            {
                kingMoveHistory.Add(movedPiece.Position);

                if (kingMoveHistory.Count > MAX_HISTORY)
                {
                    kingMoveHistory.RemoveAt(0); // Keep the history limited
                }

            }

            
                if (kingMoveHistory.Count >= 6 &&
                    kingMoveHistory[kingMoveHistory.Count - 1] == kingMoveHistory[kingMoveHistory.Count - 3] &&
                    kingMoveHistory[kingMoveHistory.Count - 3] == kingMoveHistory[kingMoveHistory.Count - 5] &&
                    kingMoveHistory[kingMoveHistory.Count - 2] == kingMoveHistory[kingMoveHistory.Count - 4] &&
                    kingMoveHistory[kingMoveHistory.Count - 4] == kingMoveHistory[kingMoveHistory.Count - 6])
                {
                Debug.Log("No stalling for you >:(");
                    chessboard.GameOver(Teams.None);
                }


            /*
             * 
             * if (mobilityReduction > 0)
                {
                    double proximityReward = 0.4f * ((7 - distance) * (7 - distance)) / 36.0 + 0.1 * (mobilityReduction - 1);
                    proximityReward = Math.Round(proximityReward, 2);
                    reward += (float)Math.Min(proximityReward, 0.4);
                }
                else if (mobilityReduction < 0)
                {
                    double proximityPunishment = 0.2f * ((7 - oldDistance) * (7 - oldDistance)) / 36.0 + 0.1 * (mobilityReduction + 1);
                    proximityPunishment = -1 * Math.Round(proximityPunishment, 2);
                    reward += (float)Math.Max(proximityPunishment, -0.4);
                }
             * 
             * 
             * 
             * if (chessboard.CurrentTeam == Teams.White && IsNextToKing(movedPiecePosition, chessboard.BlackPieces.Last().Position))
            {
                reward += 0.15f + 0.2f * (whiteSurroundingKing-1);
            }
            else if (chessboard.CurrentTeam == Teams.White && previousSurround > whiteSurroundingKing)
            {
                reward -= 0.15f + 0.2f * (previousSurround - 1);
            }

            if (chessboard.CurrentTeam == Teams.White && pieceDestroyed)
            {
                reward += 0.4f;
            }
             * 
             * 
             * 
             * 
             * if (chessboard.CurrentTeam == Teams.White && !IsNextToKing(movedPiecePosition, chessboard.BlackPieces.Last().Position))
            {
                reward -= 0.025f; 
            }*/

            //Debug.Log(reward);

            /*
             * 
             * if (chessboard.CurrentTeam == Teams.Black)
            {
                reward -= 0.1f * whiteSurroundingKing;
            }
            else
            {
                reward += 0.25f * whiteSurroundingKing;
            }

            if (chessboard.CurrentTeam == Teams.White && IsNextToKing(movedPiecePosition, chessboard.BlackPieces.Last().Position))
            {
                reward += 0.3f + 0.2f * whiteSurroundingKing;
            }
             * 
             * if (pieceDestroyed)
            {
                reward += 0.2f;
                Debug.Log("Piece was destroyed");
            }


            if (movedPiece.IsKing)
            {
                reward += GetKingReward(oldPosition, movedPiecePosition);
            }



           


            */



            if (!chessboard.isGameOver)
            {
                //Debug.Log("Váltás");
                chessboard.ChangeTeam();
                OnTurnChanged?.Invoke(chessboard.CurrentTeam);
            }
            else
            {
                chessboard.GameOver(Teams.White);
            }
        }


        

        return reward;
    }


    private int GetDistanceToKing(Vector2Int pos)
    {
        Vector2Int kingPosition = chessboard.BlackPieces.Last().Position;

        if (pos.x == kingPosition.x)
        {
            return Math.Abs(pos.y - kingPosition.y);
        }
        if(pos.y == kingPosition.y)
        {
            return Math.Abs(pos.x - kingPosition.x);
        }
        return 0;
    }


    private int CountSurroundingEnemies(Vector2Int position)
    {
        int enemyCount = 0;
        Vector2Int[] directions = {
        new Vector2Int(0, 1),
        new Vector2Int(1, 0), 
        new Vector2Int(0, -1), 
        new Vector2Int(-1, 0)  
    };

        foreach (var dir in directions)
        {
            Vector2Int adjacentPos = position + dir;
            if (!IsValidPosition(adjacentPos))
            {
                enemyCount++;
                continue;
            }

            var piece = chessboard.Pieces[adjacentPos.x, adjacentPos.y];
            if (piece != null && piece.Team == Teams.White)
            {
                enemyCount++;
            }
        }

        return enemyCount;
    }




    private bool IsValidPosition(Vector2Int pos)
    {
        return (pos.x >= 0 && pos.x < tileCount && pos.y >= 0 && pos.y < tileCount);
    }


    private float GetKingReward(Vector2Int oldPos, Vector2Int newPos)
    {
        int oldDistance = GetMinDistanceToCorner(oldPos);
        int newDistance = GetMinDistanceToCorner(newPos);

        if (newDistance < oldDistance)
        {

            if (newDistance == 1)
            {
                return 0.5f;
            }
            if (newDistance == 2)
            {
                return 0.3f;
            }
            return 0.1f;
        }
        else if (newDistance > oldDistance)
        {
            if(oldDistance == 1)
            {
                return -0.2f;
            }
            if(oldDistance == 2)
            {
                return -0.1f;
            }
            return -0.05f;
        }

        return 0f;
    }


    private int GetMinDistanceToCorner(Vector2Int position)
    {
        int boardSize = ChessBoardModel.TILE_COUNT - 1;

        int topLeft = position.x + position.y;
        int topRight = position.x + (boardSize - position.y);
        int bottomLeft = (boardSize - position.x) + position.y;
        int bottomRight = (boardSize - position.x) + (boardSize - position.y);

        return Mathf.Min(topLeft, topRight, bottomLeft, bottomRight);
    }

   

    private bool IsCorner(int x, int y)
    {
        return (x == 0 || x == tileCount - 1) && (y == 0 || y == tileCount - 1);
    }
}
