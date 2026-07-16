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

    private GraphicRaycaster raycaster;
    private RectTransform rectTransform;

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
        switch (pieceType)
        {
            case PieceType.Square:
                rotations = new[]
                {
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1)
                    }
                };
                break;

            case PieceType.Straight:
                rotations = new[]
                {
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(0,1),
                        new Vector2Int(0,2),
                        new Vector2Int(0,3)
                    },
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(2,0),
                        new Vector2Int(3,0)
                    }
                };
                break;

            case PieceType.L:
                rotations = new[]
                {
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(0,1),
                        new Vector2Int(0,2),
                        new Vector2Int(1,2)
                    },
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(2,0),
                        new Vector2Int(0,1)
                    },
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(1,1),
                        new Vector2Int(1,2)
                    },
                    new[]
                    {
                        new Vector2Int(2,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1),
                        new Vector2Int(2,1)
                    }
                };
                break;

            case PieceType.Triangle:
                rotations = new[]
                {
                    // ▲
                    new[]
                    {
                        new Vector2Int(1,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1),
                        new Vector2Int(2,1)
                    },

                    // ▶
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1),
                        new Vector2Int(0,2)
                    },

                    // ▼
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(2,0),
                        new Vector2Int(1,1)
                    },

                    // ◀
                    new[]
                    {
                        new Vector2Int(1,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1),
                        new Vector2Int(1,2)
                    }
                };
                break;
        }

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

    public void Rotate90()
    {
        rotationIndex = (rotationIndex + 1) % rotations.Length;
        currentShape = rotations[rotationIndex];

        rectTransform.DOKill();

        rectTransform
            .DORotate(
                new Vector3(0, 0, rectTransform.eulerAngles.z - 90),
                0.18f,
                RotateMode.FastBeyond360)
            .SetEase(Ease.OutBack);
    }

    public IEnumerable<Vector2Int[]> GetAllRotations()
    {
        foreach (var rotation in rotations)
            yield return rotation;
    }
}