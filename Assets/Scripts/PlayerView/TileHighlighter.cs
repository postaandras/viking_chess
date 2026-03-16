using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileHighlighter : MonoBehaviour
{
    [SerializeField] private PieceMover pieceMover;
    private TileView[,] tileViews = new TileView[ChessBoardModel.TILE_COUNT, ChessBoardModel.TILE_COUNT];

    private void Start()
    {
        pieceMover.OnHighlight += PieceMover_OnHighlight;
    }

    private void PieceMover_OnHighlight(object sender, PieceMover.OnHighlightEventArgs e)
    {
        HighlightTiles(e.tilesToHighlight, e.chessboard);
    }

    private void OnDestroy()
    {
        pieceMover.OnHighlight -= PieceMover_OnHighlight;
    }

    public void HighlightTiles(List<Tile> tiles, Chessboard chessboard)
    {
        ResetAllHighlight(chessboard);
        foreach (Tile tile in tiles)
        {
            tileViews[tile.Position.x, tile.Position.y].Highlight();
        }
    }

    public void ResetAllHighlight(Chessboard chessboard)
    {
        int tileCount = ChessBoardModel.TILE_COUNT;
        

        for (int i = 0; i < tileCount; i++)
        {
            for (int j = 0; j < tileCount; j++)
            {
                
                if (!tileViews[i, j].IsCorner)
                {
                    tileViews[i, j].ResetHighlight();
                }
                else
                {
                    tileViews[i, j].SetCorner();
                }
            }
        }
    }
    
    public void AddTileView(int x, int y, TileView tw)
    {
        tileViews[x, y] = tw;
    }
}
