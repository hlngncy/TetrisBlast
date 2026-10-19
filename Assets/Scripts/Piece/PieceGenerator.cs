using UnityEngine;

public class PieceGenerator : MonoBehaviour
{
    [SerializeField] private PiecePool piecePool;
    [SerializeField] private PieceTray pieceTray;

    private void Awake()
    {
        EventBus.Subscribe<GameStartedEvent>(Initialize);
        EventBus.Subscribe<GameOverEvent>(OnGameOver);
        EventBus.Subscribe<ShuffleEvent>(Shuffle);
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(Initialize);
        EventBus.Unsubscribe<GameOverEvent>(OnGameOver);
        EventBus.Unsubscribe<ShuffleEvent>(Shuffle);
    }
    private void Initialize(GameStartedEvent e) { ClearTray(); FillTray(); }
    private void OnGameOver(GameOverEvent e) => ClearTray();
    private void ClearTray()
    {
        for (int i = 0; i < pieceTray.SlotCount; i++)
        {
            piecePool.Release(pieceTray.GetPiece(i));
            pieceTray.RemovePiece(i);
        }
    }
    private void Shuffle(ShuffleEvent e)
    {
        ClearTray();
        FillTray();
        EventBus.Publish(new TrayChangedEvent());
    }
    private void FillTray()
    {
        for (int i = 0; i < pieceTray.SlotCount; i++)
        {
            if (!pieceTray.IsSlotEmpty(i)) continue;
            // Choose a shape independently of which pooled instance was last released.
            var types = piecePool.Types;
            PieceType type = types[Random.Range(0, types.Count)];
            Piece piece = piecePool.Get(type);
            if (piece == null)
                throw new System.InvalidOperationException("Piece pool must hold a full tray of each shape.");
            pieceTray.SetPiece(i, piece);
        }
    }
    public void Consume(PiecePlacedEvent e)
    {
        pieceTray.RemovePiece(e.SlotIndex);
        piecePool.Release(e.Piece);
        if (pieceTray.IsSlotsEmpty()) FillTray();
    }
}
