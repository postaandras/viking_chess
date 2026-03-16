using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileGenerator : MonoBehaviour
{
    [SerializeField] public ChessBoardModel model;

    public event Action<float, int, int, Tile> OnTileGenerated;

    

    public Tile[,] InitializePositions(int size, float tileSize)
    {

        Tile[,] board = new Tile[size, size];

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                board[i, j] = GenerateSingleTile(tileSize, i, j, size);
            }
        }

        return board;
    }


    private Tile GenerateSingleTile(float tileSize, int x, int y, int boardSize)
    {
       
        bool isCorner = (x == 0 || x == boardSize - 1) && (y == 0 || y == boardSize - 1);
        Tile tile = new(isCorner, new Vector2Int(x,y), model);

        OnTileGenerated?.Invoke(tileSize, x, y, tile);

        return tile;

    }

}
