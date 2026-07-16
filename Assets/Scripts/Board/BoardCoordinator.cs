using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class BoardCoordinator : MonoBehaviour
{
    [SerializeField] private BoardView board;
    [SerializeField] private LineDetector lineDetector;
    [SerializeField] private PieceTray pieceTray;

    private void Start()
    {
        EventBus.Subscribe<PiecePlacedEvent>(PlacePiece);
    }

    public void PlacePiece(PiecePlacedEvent piecePlacedEvent)
    {
        List<Tile> completedTiles = lineDetector.FindCompletedLines();
        foreach (Tile tile in completedTiles)
        {
            tile.Unoccupy();
        }
        
        if(completedTiles.Count != 0)
            EventBus.Publish(new LinesClearedEvent(completedTiles.Count));
        
        if (!HasAnyMove())
        {
            StartCoroutine(EndGame());
        }
    }

    IEnumerator EndGame()
    {
        yield return new WaitForSeconds(0.5f);
        EventBus.Publish(new GameOverEvent());
    }

    public bool HasAnyMove()
    {
        foreach (Piece piece in pieceTray.Pieces)
        {
            if (piece == null)
                continue;

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    if (CanFit(piece, x, y))
                        return true;
                }
            }
        }

        return false;
    }

    private bool CanFit(Piece piece, int originX, int originY)
    {
        foreach (Vector2Int offset in piece.Shape)
        {
            int x = originX + offset.x;
            int y = originY + offset.y;
            
            if (x < 0 || x >= board.Width)
                return false;

            if (y < 0 || y >= board.Height)
                return false;

            if (board.GetTile(x, y).IsOccupied)
                return false;
        }
        
        return true;
    }
}