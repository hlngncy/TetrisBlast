using System.Collections.Generic;
using UnityEngine;

public class BoardCoordinator : MonoBehaviour
{
    [SerializeField] private LineDetector lineDetector;

    public void PlacePiece(int piece)
    {
        List<Tile> completedTiles = lineDetector.FindCompletedLines();
        foreach (Tile tile in completedTiles)
        {
            tile.Unoccupy();
        }
    }
}