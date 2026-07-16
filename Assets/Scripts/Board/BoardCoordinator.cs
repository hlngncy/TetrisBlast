using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardCoordinator : MonoBehaviour
{
    [SerializeField] private BoardView board;
    [SerializeField] private LineDetector lineDetector;
    [SerializeField] private PieceTray pieceTray;

    private void Start()
    {
        EventBus.Subscribe<PiecePlacedEvent>(PlacePiece);
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe<PiecePlacedEvent>(PlacePiece);
    }

    public void PlacePiece(PiecePlacedEvent piecePlacedEvent)
    {
        List<Tile> completedTiles = lineDetector.FindCompletedLines();

        foreach (Tile tile in completedTiles)
        {
            tile.Unoccupy();
        }

        if (completedTiles.Count > 0)
            EventBus.Publish(new LinesClearedEvent(completedTiles.Count));

        StartCoroutine(CheckGameOver());
    }

    private IEnumerator CheckGameOver()
    {
        yield return new WaitForSeconds(0.5f);
        if (!HasAnyMove())
        {
            EventBus.Publish(new GameOverEvent());
        }
        
    }
    
    private bool HasAnyMove()
    {
        for (int y = 0; y < board.Height; y++)
        {
            string row = "";

            for (int x = 0; x < board.Width; x++)
            {
                row += board.GetTile(x, y).IsOccupied ? "1 " : "0 ";
            }

            Debug.Log(row);
        }
        foreach (Piece piece in pieceTray.Pieces)
        {
            if (piece == null)
                continue;

            foreach (Vector2Int[] rotation in piece.GetAllRotations())
            {
                for (int y = 0; y < board.Height; y++)
                {
                    for (int x = 0; x < board.Width; x++)
                    {
                        if (CanFit(rotation, x, y, piece))
                            return true;
                    }
                }
            }
        }

        return false;
    }

    private bool CanFit(Vector2Int[] shape, int originX, int originY, Piece piece)
    {
        foreach (Vector2Int offset in shape)
        {
            int x = originX + offset.x;
            int y = originY + offset.y;

            if (x < 0 || x >= board.Width)
                return false;

            if (y < 0 || y >= board.Height)
                return false;

            Tile tile = board.GetTile(x, y);

            Debug.Log($"({x},{y}) -> Occupied = {tile.IsOccupied}");

            if (tile.IsOccupied)
                return false;
        }

        Debug.Log($"FIT -> {piece.PieceType} ({originX},{originY})");

        return true;
    }
}