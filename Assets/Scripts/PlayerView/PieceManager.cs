using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PieceManager : MonoBehaviour
{
    private List<PieceView> pieceViews = new();
    [SerializeField] public Chessboard chessboard;


    private void Awake()
    {
        chessboard.model.OnGameFinished += Chessboard_OnGameFinished;
    }

    private void OnDestroy()
    {
        chessboard.model.OnGameFinished -= Chessboard_OnGameFinished;
    }

    private void Chessboard_OnGameFinished(object sender, System.EventArgs e)
    {
        foreach(PieceView pw in pieceViews)
        {
            pw.gameObject.SetActive(true);
            pw.transform.position = pw.WorldPosition;
        }
    }

    public void AddToPieceView(PieceView pw)
    {
        pieceViews.Add(pw);
    }
}
