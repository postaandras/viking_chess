using System.Collections;
using System.Collections.Generic;
using Unity.MLAgents.Integrations.Match3;
using UnityEngine;
using UnityEngine.UIElements;

public class ObjectGenerator : MonoBehaviour
{
    [SerializeField] Chessboard chessboard;
    [SerializeField] TileHighlighter tileHighlighter;
    [SerializeField] PieceManager pieceManager;

    [SerializeField] private Transform tilePrefab;
    [SerializeField] private List<GameObject> unitPrefabs;

    private void Awake()
    {
        chessboard.model.GetTileGenerator().OnTileGenerated += TileGenerator_OnTileGenerated;
        chessboard.model.GetPieceGenerator().OnPieceGenerated += ObjectGenerator_OnPieceGenerated;
    }
    public void OnDestroy()
    {
        chessboard.model.GetTileGenerator().OnTileGenerated -= TileGenerator_OnTileGenerated;
        chessboard.model.GetPieceGenerator().OnPieceGenerated -= ObjectGenerator_OnPieceGenerated;
    }

    private void ObjectGenerator_OnPieceGenerated(float tileSize, int x, int y, Piece piece, int prefabIndex)
    {
        Vector3 worldPosition = new(x * tileSize + transform.position.x, 0, y * tileSize + transform.position.z);
        GameObject pieceObject = Instantiate(unitPrefabs[prefabIndex], worldPosition, Quaternion.identity);
        pieceObject.transform.SetParent(transform);

        PieceView pw = pieceObject.GetComponent<PieceView>();
        pw.Piece = piece;
        pw.WorldPosition = worldPosition;
        pieceManager.AddToPieceView(pw);
        pw.PieceManager = pieceManager;
        pw.Subscribe();
    }

    

    private void TileGenerator_OnTileGenerated(float tileSize, int x, int y, Tile tile)
    {
        Vector3 worldPos = new Vector3(x * tileSize + transform.position.x, 0, y * tileSize + transform.position.z);
        bool isCorner = (x == 0 || x == ChessBoardModel.TILE_COUNT - 1) && (y == 0 || y == ChessBoardModel.TILE_COUNT - 1);

        GameObject _tile = tilePrefab
           ? Instantiate(tilePrefab, worldPos, Quaternion.identity).gameObject
           : new GameObject($"Tile_{x}_{y}");
        _tile.transform.SetParent(transform);

        TileView tileView = _tile.GetComponent<TileView>();

        if (isCorner)
            tileView.SetCorner();
        tileView.Tile = tile;

        tileHighlighter.AddTileView(x, y, tileView);
    }
}
