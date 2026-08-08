using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardCoordinator : MonoBehaviour
{
    [SerializeField] private BoardView board;
    [SerializeField] private LineDetector lineDetector;
    [SerializeField] private PieceTray pieceTray;
    [SerializeField] private ComboManager comboManager;
    
    private static readonly Vector2Int[] BombOffsets =
    {
        // Top
        new(0, 2),

        // Upper
        new(-1, 1),
        new(0, 1),
        new(1, 1),

        // Middle
        new(-2, 0),
        new(-1, 0),
        new(0, 0),
        new(1, 0),
        new(2, 0),

        // Lower
        new(-1, -1),
        new(0, -1),
        new(1, -1),

        // Bottom
        new(0, -2),
    };

    private void Start()
    {
        EventBus.Subscribe<PiecePlacedEvent>(PlacePiece);
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe<PiecePlacedEvent>(PlacePiece);
    }

    public List<Tile> GetCrossTiles(Tile center)
    {
        List<Tile> result = new();

        if (!board.TryGetCoordinates(center, out Vector2Int centerPos))
            return result;

        foreach (var offset in BombOffsets)
        {
            int x = centerPos.x + offset.x;
            int y = centerPos.y + offset.y;

            if (x < 0 || x >= board.Width)
                continue;

            if (y < 0 || y >= board.Height)
                continue;

            result.Add(board.GetTile(x, y));
        }

        return result;
    }
    
    public void Explode(Tile center)
    {
        List<Tile> tiles = GetCrossTiles(center);

        foreach (Tile tile in tiles)
        {
            if (!tile.IsOccupied)
                continue;

            tile.Unoccupy();
        }
    }
    
    public void PlacePiece(PiecePlacedEvent piecePlacedEvent)
    {
        List<Tile> completedTiles = lineDetector.FindCompletedLines();

        foreach (Tile tile in completedTiles)
        {
            tile.Unoccupy();
        }

        if (completedTiles.Count > 0)
        {
            EventBus.Publish(new LinesClearedEvent(completedTiles.Count));
        }

        comboManager.RegisterTurn(completedTiles.Count);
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

            if (tile.IsOccupied)
                return false;
        }

        return true;
    }
}