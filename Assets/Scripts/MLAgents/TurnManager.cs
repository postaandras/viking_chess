using System.Collections;
using UnityEngine;
using Unity.MLAgents;
using System;
using System.Reflection;
using static ChessBoardModel;

public class TurnManager : MonoBehaviour
{
    [SerializeField] private Chessboard chessBoard;
    [SerializeField] private BlackAgent blackAgent;
    [SerializeField] private WhiteAgent whiteAgent;
    public int blackWin = 0;
    public int WhiteWin = 0;

    private bool isBlackTurn = true;
    public bool areDecisionsAllowed = false;
    private int turnCount = 0;

    private void Start()
    {
        chessBoard.model.OnGameFinished += HandleGameOver;
        StartCoroutine(GameLoop());
    }

    private void OnDisable()
    {
        chessBoard.model.OnGameFinished -= HandleGameOver;
    }

    private void HandleGameOver(object sender, OnGameFinishedEventArgs e)
    {
        chessBoard.model.GetPieceMover().steps = 0;
        chessBoard.model.GetPieceMover().kingMoveHistory = new();
        areDecisionsAllowed = false;
        StopAllCoroutines();
        //Debug.Log("Game over, the winner is " + e.WinnerTeam);
        if(e.WinnerTeam == Teams.White)
        {
            Counter.Instance.WhiteWon();
        }
        else if (e.WinnerTeam == Teams.Black)
        {
            Counter.Instance.BlackWon();
        }

            double decayRate = 0.04;
        float blackReward = (float)Math.Min(4 * Math.Exp(-decayRate * (turnCount - 15)), 1.5);
        float whiteReward = (float)Math.Min(5 * Math.Exp(-decayRate * (turnCount - 15)), 2.5);

        if (e.WinnerTeam == Teams.White)
        {
            //whiteAgent.AddReward(1f);
            //blackAgent.AddReward(-blackReward);
            blackAgent.AddReward(-1f);
            WhiteWin++;
        }
        else if (e.WinnerTeam == Teams.Black)
        {
            //whiteAgent.AddReward(-1f);
            //blackAgent.AddReward(blackReward);
            blackAgent.AddReward(1f);
            blackWin++;
        }
        else
        {
            whiteAgent.SetReward(-1f);
            //blackAgent.SetReward(-1f);
        }

        StartCoroutine(ResetAndRestart());
    }

    private IEnumerator ResetAndRestart()
    {
        //Debug.Log("Waiting before reset...");
        yield return new WaitForSeconds(1f);
        chessBoard.model.Reset();

        //Debug.Log("Resetting game...");
        isBlackTurn = true;

        yield return new WaitForSeconds(1f); // Ensure board resets fully

        //Debug.Log("Restarting game loop...");
        StartCoroutine(GameLoop());
        //Debug.Log($"White win: {WhiteWin}, Blackwin: {blackWin}");
    }

    private IEnumerator GameLoop()
    {
        areDecisionsAllowed = true;
        turnCount = 0;
        chessBoard.model.GetPieceMover().steps = 0;
        blackAgent.EndEpisode();
        whiteAgent.EndEpisode();

        //Debug.Log($"Game started. Black turn: {isBlackTurn}");

        while (!chessBoard.isGameOver && areDecisionsAllowed)
        {
            turnCount++;
            if (isBlackTurn)
            {
                //Debug.Log("Black turn");
                blackAgent.isDecisionMade = false;
                blackAgent.stage = 0;
                blackAgent.RequestDecision();
                yield return new WaitUntil(() => blackAgent.isDecisionMade);
            }

            else
            {
                //Debug.Log("White turn");
                whiteAgent.isDecisionMade = false;
                whiteAgent.stage = 0;
                whiteAgent.RequestDecision();
                yield return new WaitUntil(() => whiteAgent.isDecisionMade);
            }


            SwitchTurn();

            yield return null; // Small delay before next turn
        }

        //Debug.Log("Game Over. The loop has stopped.");
    }

    private void SwitchTurn()
    {
        isBlackTurn = !isBlackTurn;
        //Debug.Log($"Turn switched. Now it's {(isBlackTurn ? "Black" : "White")}'s turn.");
    }
}