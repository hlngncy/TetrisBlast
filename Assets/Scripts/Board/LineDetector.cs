using System.Collections.Generic;
using UnityEngine;

public class LineDetector : MonoBehaviour
{
    [SerializeField] private BoardView board;

    public void FindCompletedLines(List<Tile> completedTiles, out int lineCount)
    {
        // Caller owns the reusable buffer; crossing lines contribute each tile once.
        completedTiles.Clear();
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
                {
                    var tile = board.GetTile(x, y);
                    if (!completedTiles.Contains(tile)) completedTiles.Add(tile);
                }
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
                {
                    var tile = board.GetTile(x, y);
                    if (!completedTiles.Contains(tile)) completedTiles.Add(tile);
                }
            }
        }


    }
}