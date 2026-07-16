using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class BoardCoordinator : MonoBehaviour
{
    [SerializeField] private BoardView board;
    [SerializeField] private LineDetector lineDetector;
    [SerializeField] private PieceTray pieceTray;
    [SerializeField] private ScoreManager scoreManager;

    public void PlacePiece(int piece)
    {
        scoreManager.AddPlacementScore(PieceDefinition.GetPlacementScore());
        List<Tile> completedTiles = lineDetector.FindCompletedLines();
        foreach (Tile tile in completedTiles)
        {
            tile.Unoccupy();
            scoreManager.AddLineScore();
        }
        
        if (!HasAnyMove())
        {
            Debug.Log("GAME OVER");
        }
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