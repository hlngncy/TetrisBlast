using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Piece : MonoBehaviour
{
    [SerializeField] private PieceType pieceType;
    [SerializeField] private List<Block> blocks;
    private Vector2Int[][] rotations;
    private int rotationIndex;
    private int visualTurns;
    public int SlotIndex { get; set; }
    public PieceType PieceType => pieceType;
    public IReadOnlyList<Vector2Int> Shape => rotations[rotationIndex];
    public bool IsRotating { get; private set; }
    private RectTransform rectTransform;
    private BoardCoordinator coordinator;
    private PieceDrag drag;
    private Tween rotationTween;
    private readonly List<Tile> candidates = new();
    private readonly List<Tile> highlighted = new();
    private readonly List<Tile> linePreview = new();

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
        coordinator = FindFirstObjectByType<BoardCoordinator>();
        drag = GetComponent<PieceDrag>();
        rotations = PieceDefinition.GetRotations(pieceType);
        foreach (Block block in blocks) block.Initialize(pieceType);
    }
    public void ResetForReuse()
    {
        rotationTween?.Kill();
        rectTransform.DOKill();
        UnHighlightTiles();
        candidates.Clear();
        rotationIndex = visualTurns = 0;
        IsRotating = false;
        rectTransform.localRotation = Quaternion.identity;
        rectTransform.localScale = Vector3.one;
        drag.ResetInteraction();
    }
    private void OnDestroy() { rotationTween?.Kill(); rectTransform.DOKill(); }
    public void Place()
    {
        if (!GameSession.CanInteract || !CanPlace()) return;
        UnHighlightTiles();
        foreach (Tile tile in candidates) tile.Occupy(pieceType);
        coordinator.PlacePiece(new PiecePlacedEvent(this, SlotIndex));
    }
    public bool CanPlace()
    {
        candidates.Clear();
        if (IsRotating || coordinator == null) return false;
        foreach (Block block in blocks)
        {
            if (!coordinator.Board.TryGetTileAtWorldPoint(block.WorldCenter, out Tile tile) ||
                tile.IsOccupied || candidates.Contains(tile))
            {
                candidates.Clear();
                return false;
            }
            candidates.Add(tile);
        }
        return candidates.Count == blocks.Count;
    }
    public void HighlightTiles()
    {
        if (!CanPlace()) { UnHighlightTiles(); return; }
        bool same = candidates.Count == highlighted.Count;
        for (int i = 0; same && i < candidates.Count; i++) same = candidates[i] == highlighted[i];
        if (same) return;
        UnHighlightTiles();
        foreach (Tile tile in candidates) { tile.Preview(pieceType,false); highlighted.Add(tile); }
        var board=coordinator.Board;
        for(int y=0;y<board.Height;y++)
        {
            bool full=true;
            for(int x=0;x<board.Width;x++) {var t=board.GetTile(x,y);if(!t.IsOccupied && !candidates.Contains(t)){full=false;break;}}
            if(full)for(int x=0;x<board.Width;x++) PreviewLineTile(board.GetTile(x,y));
        }
        for(int x=0;x<board.Width;x++)
        {
            bool full=true;
            for(int y=0;y<board.Height;y++) {var t=board.GetTile(x,y);if(!t.IsOccupied && !candidates.Contains(t)){full=false;break;}}
            if(full)for(int y=0;y<board.Height;y++) PreviewLineTile(board.GetTile(x,y));
        }
    }
    private void PreviewLineTile(Tile tile)
    {
        if(linePreview.Contains(tile))return;
        tile.Preview(pieceType,true);linePreview.Add(tile);
    }
    public void UnHighlightTiles()
    {
        foreach (Tile tile in highlighted) if (tile != null) tile.UnHighlight();
        highlighted.Clear();
        foreach(var tile in linePreview)if(tile!=null)tile.UnHighlight();
        linePreview.Clear();
    }
    public void CompleteRotation()
    {
        rotationTween?.Kill();
        IsRotating = false;
        rectTransform.localRotation = Quaternion.Euler(0, 0, -90 * visualTurns);
    }
    public void Rotate90()
    {
        if (IsRotating) return;
        UnHighlightTiles();
        IsRotating = true;
        rotationIndex = (rotationIndex + 1) % rotations.Length;
        visualTurns = (visualTurns + 1) % 4;
        rotationTween = rectTransform.DOLocalRotate(new Vector3(0, 0, -90 * visualTurns), .18f)
            .SetEase(Ease.OutBack).OnComplete(() => IsRotating = false);
        EventBus.Publish(new PieceRotateEvent());
    }
    public IEnumerable<Vector2Int[]> GetAllRotations() => rotations;
}
