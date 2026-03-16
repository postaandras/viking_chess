
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class WhiteAgent : Agent
{
    [SerializeField] private Chessboard chessBoard;
    [SerializeField] private TurnManager turnManager;
    public int stage = 0;
    private Piece selectedPiece;
    [SerializeField] public Teams team = Teams.White;
    public bool isDecisionMade = true;
    int tilecount;

    public override void OnEpisodeBegin()
    {
        tilecount = ChessBoardModel.TILE_COUNT;
        selectedPiece = null;
        isDecisionMade = false;
        stage = 0;
    }
    public override void CollectObservations(VectorSensor sensor)
    {
        if (!turnManager.areDecisionsAllowed || chessBoard.CurrentTeam != team) return;
        float[] boardState = chessBoard.model.GetFlattenedBoardState();
        foreach (float val in boardState)
        {
            sensor.AddObservation(val);
        }
    }

    public override void WriteDiscreteActionMask(IDiscreteActionMask actionMask)
    {
        if (!turnManager.areDecisionsAllowed) return;
        bool[] mask = chessBoard.model.GetPieceMover().CheckAllPieces(chessBoard.model.WhitePieces);
        for(int i = 0; i<mask.Length; i++)
        {
            actionMask.SetActionEnabled(0, i, mask[i]);
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        if (!turnManager.areDecisionsAllowed) return;
        if (isDecisionMade) return;
        if (chessBoard.CurrentTeam != team) return;
        int decision = actions.DiscreteActions[0];

        int pieceIndex = decision / (tilecount * tilecount);
        int remaining = decision % (tilecount * tilecount);
        int tileX = remaining / tilecount;
        int tileY = remaining % tilecount;


        selectedPiece = chessBoard.model.WhitePieces[pieceIndex];
        chessBoard.model.GetPieceMover().PiecePicked(selectedPiece);
        float reward = chessBoard.model.GetPieceMover().TilePicked(chessBoard.GetBoard()[tileX, tileY]);
        this.AddReward(reward);
        selectedPiece = null;
        isDecisionMade = true;
    }
}