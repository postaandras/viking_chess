
using System;
using Unity.MLAgents.Integrations.Match3;
using Unity.VisualScripting;
using UnityEngine;


public class Chessboard : MonoBehaviour
{

    [SerializeField] public ChessBoardModel model;

    public bool isGameOver { get { return model.isGameOver; } set { model.isGameOver = value; } }
    public bool IsResetting { get { return model.IsResetting; } set { model.IsResetting = value; } }
    public Teams CurrentTeam { get { return model.CurrentTeam; } set { model.CurrentTeam = value; } }


    public void PiecePicked(Piece p)
    {
        model.GetPieceMover().PiecePicked(p);
    }

    public void TilePicked(Tile t)
    {
        model.GetPieceMover().TilePicked(t);
    }
    public Tile[,] GetBoard() => model.Board;
   
    
}