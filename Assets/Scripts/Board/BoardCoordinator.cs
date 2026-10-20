using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardCoordinator : MonoBehaviour
{
    [SerializeField] private BoardView board;
    [SerializeField] private LineDetector lineDetector;
    [SerializeField] private PieceTray pieceTray;
    [SerializeField] private ComboManager comboManager;
    private PieceGenerator generator;
    private BombManager bombs;
    private ShuffleManager shuffles;
    private Coroutine resolution;
    private readonly List<Tile> completed = new(64);
    public BoardView Board => board;
    private static readonly Vector2Int[] BombOffsets =
    {
        new(0, 2), new(-1, 1), new(0, 1), new(1, 1),
        new(-2, 0), new(-1, 0), new(0, 0), new(1, 0), new(2, 0),
        new(-1, -1), new(0, -1), new(1, -1), new(0, -2)
    };
    private void Awake()
    {
        EventBus.Subscribe<GameStartedEvent>(ResetTurn);
        EventBus.Subscribe<GameReadyEvent>(OnReady);
        EventBus.Subscribe<TrayChangedEvent>(OnTrayChanged);
    }
    private void Start()
    {
        generator = FindFirstObjectByType<PieceGenerator>();
        bombs = FindFirstObjectByType<BombManager>();
        shuffles = FindFirstObjectByType<ShuffleManager>();
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(ResetTurn);
        EventBus.Unsubscribe<GameReadyEvent>(OnReady);
        EventBus.Unsubscribe<TrayChangedEvent>(OnTrayChanged);
        GameSession.Reset();
    }
    private void ResetTurn(GameStartedEvent e)
    {
        if (resolution != null) StopCoroutine(resolution);
        resolution = null;
    }
    private void OnReady(GameReadyEvent e) => EvaluateMoves();
    private void OnTrayChanged(TrayChangedEvent e) => EvaluateMoves();

    public void GetCrossTiles(Tile center, List<Tile> result)
    {
        result.Clear();
        if (!board.TryGetCoordinates(center, out var pos)) return;
        foreach (var offset in BombOffsets)
        {
            int x = pos.x + offset.x, y = pos.y + offset.y;
            if (x >= 0 && x < board.Width && y >= 0 && y < board.Height)
                result.Add(board.GetTile(x, y));
        }
    }
    public void Explode(IReadOnlyList<Tile> tiles, Tile center = null)
    {
        GameSession.Resolve();
        foreach (Tile tile in tiles) tile.Unoccupy();
        if (tiles.Count > 0)
        {
            Vector3 origin = Vector3.zero;
            foreach (Tile tile in tiles) origin += tile.transform.position;
            ClearBurst.Bomb(center != null ? center.transform.position : origin / tiles.Count);
        }
        EventBus.Publish(new BombPlacedEvent());
        BeginResolution();
    }
    public void PlacePiece(PiecePlacedEvent placement)
    {
        GameSession.Resolve();
        // All placement observers run before the piece can return to the pool.
        EventBus.Publish(placement);
        lineDetector.FindCompletedLines(completed, out int lineCount);
        foreach (Tile tile in completed) tile.Unoccupy();
        if (lineCount > 0) ClearBurst.Lines(board, completed, lineCount, comboManager.Combo + lineCount);
        if (lineCount > 0) EventBus.Publish(new LinesClearedEvent(completed.Count, lineCount));
        comboManager.RegisterTurn(lineCount);
        generator.Consume(placement);
        BeginResolution();
    }
    private void BeginResolution()
    {
        if (resolution != null) StopCoroutine(resolution);
        resolution = StartCoroutine(CompleteTurn());
    }
    private IEnumerator CompleteTurn()
    {
        // Wait for actual clear completion, not an assumed duration.
        while (board.HasClearingTiles) yield return null;
        resolution = null;
        EvaluateMoves();
    }
    public void EvaluateMoves()
    {
        if (GameSession.State == GameSession.Phase.GameOver) return;
        if (HasAnyMove()) { GameSession.Resume(); return; }
        bool canRecover = (bombs != null && bombs.RemainingBombCount > 0) ||
                          (shuffles != null && shuffles.CanShuffle());
        if (canRecover)
        {
            GameSession.Resume();
            EventBus.Publish(new RecoveryAvailableEvent());
        }
        else GameSession.Finish();
    }
    public bool HasAnyMove()
    {
        foreach (Piece piece in pieceTray.Pieces)
        {
            if (piece == null) continue;
            foreach (var rotation in piece.GetAllRotations())
                for (int y = 0; y < board.Height; y++)
                    for (int x = 0; x < board.Width; x++)
                        if (CanFit(rotation, x, y)) return true;
        }
        return false;
    }
    private bool CanFit(Vector2Int[] shape, int originX, int originY)
    {
        foreach (var offset in shape)
        {
            int x = originX + offset.x, y = originY + offset.y;
            if (x < 0 || x >= board.Width || y < 0 || y >= board.Height || board.GetTile(x, y).IsOccupied)
                return false;
        }
        return true;
    }
}
