using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Piece : MonoBehaviour
{
    [SerializeField] private PieceType pieceType;
    [SerializeField] private List<Block> blocks;

    private Vector2Int[][] rotations;
    private Vector2Int[] currentShape;
    private int rotationIndex;

    public int SlotIndex { get; set; }
    public PieceType PieceType => pieceType;
    public IReadOnlyList<Vector2Int> Shape => currentShape;
    
    public bool IsRotating {get; private set;}

    private GraphicRaycaster raycaster;
    private RectTransform rectTransform;
    
    private List<Tile> _tempTiles = new List<Tile>();

    private void Awake()
    {
        raycaster = GameObject.FindGameObjectWithTag("Canvas")
            .GetComponent<GraphicRaycaster>();

        rectTransform = GetComponent<RectTransform>();

        InitializeRotations();

        foreach (Block block in blocks)
            block.Initialize(pieceType);
    }

    private void InitializeRotations()
    {
        rotations = PieceDefinition.GetRotations(pieceType);
        rotationIndex = 0;
        currentShape = rotations[0];
    }

    public void Place()
    {
        foreach (Block block in blocks)
            block.Occupy();

        EventBus.Publish(new PiecePlacedEvent(this, SlotIndex));
    }

    public bool CanPlace()
    {
        foreach (Block block in blocks)
        {
            block.UpdateCurrentTile(raycaster);

            if (block.CurrentTile == null)
                return false;

            if (block.CurrentTile.IsOccupied)
                return false;
        }

        return true;
    }

    public void HighlightTiles()
    {
        foreach (Block block in blocks)
        {
            block.UpdateCurrentTile(raycaster);

            block.CurrentTile.Highlight();
            _tempTiles.Add(block.CurrentTile);
        }
    }
    
    public void UnHighlightTiles()
    {
        if (_tempTiles.Count == 0)
            return;
        foreach (Tile tile in _tempTiles)
        {
            tile.UnHighlight();
        }
        _tempTiles.Clear();
    }
    public void Rotate90()
    {
        IsRotating = true;
        rotationIndex = (rotationIndex + 1) % rotations.Length;
        currentShape = rotations[rotationIndex];

        rectTransform.DOKill();

        rectTransform
            .DORotate(
                new Vector3(0, 0, rectTransform.eulerAngles.z - 90),
                0.18f,
                RotateMode.FastBeyond360)
            .SetEase(Ease.OutBack).OnComplete((() => IsRotating = false));
        EventBus.Publish(new PieceRotateEvent());
    }

    public IEnumerable<Vector2Int[]> GetAllRotations()
    {
        foreach (var rotation in rotations)
            yield return rotation;
    }
}