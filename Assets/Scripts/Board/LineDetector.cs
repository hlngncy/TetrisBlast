using System.Collections.Generic;
using UnityEngine;

public class LineDetector : MonoBehaviour
{
    [SerializeField] private BoardView board;

    public List<Tile> FindCompletedLines(out int lineCount)
    {
        HashSet<Tile> completedTiles = new();
        lineCount = 0;

        for (int y = 0; y < board.Height; y++)
        {
            bool full = true;

            for (int x = 0; x < board.Width; x++)
            {
                if (!board.GetTile(x, y).IsOccupied)
                {
                    full = false;
                    break;
                }
            }

            if (full)
            {
                lineCount++;
                for (int x = 0; x < board.Width; x++)
                    completedTiles.Add(board.GetTile(x, y));
            }
        }

        for (int x = 0; x < board.Width; x++)
        {
            bool full = true;

            for (int y = 0; y < board.Height; y++)
            {
                if (!board.GetTile(x, y).IsOccupied)
                {
                    full = false;
                    break;
                }
            }

            if (full)
            {
                lineCount++;
                for (int y = 0; y < board.Height; y++)
                    completedTiles.Add(board.GetTile(x, y));
            }
        }

        return new List<Tile>(completedTiles);
    }
}