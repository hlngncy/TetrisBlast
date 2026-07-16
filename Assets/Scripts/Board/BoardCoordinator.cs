using System.Collections.Generic;
using UnityEngine;

public class BoardCoordinator : MonoBehaviour
{
    [SerializeField] private BoardView board;
    [SerializeField] private LineDetector lineDetector;
    [SerializeField] private PieceTray pieceTray;

    public void PlacePiece(int piece)
    {
        List<Tile> completedTiles = lineDetector.FindCompletedLines();
        foreach (Tile tile in completedTiles)
        {
            tile.Unoccupy();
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
            Debug.Log($"Can fit: {piece.name} at ({x}, {y})");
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