using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Color color;
    private PieceType _tempPieceType;

    public bool IsOccupied { get; private set; }

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = (RectTransform)transform;

        EventBus.Subscribe<GameStartedEvent>(Clear);
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(Clear);
    }

    public void Occupy(PieceType pieceType)
    {
        IsOccupied = true;
        image.color = PieceDefinition.GetColor(pieceType);
        _tempPieceType = pieceType;
    }

    public void Unoccupy()
    {
        IsOccupied = false;

        rectTransform.DOKill();

        _tempPieceType = default;
        Sequence sequence = DOTween.Sequence();

        sequence.Append(rectTransform.DOScale(1.2f, 0.08f).SetEase(Ease.OutBack));

        sequence.Append(rectTransform.DOScale(0f, 0.12f).SetEase(Ease.InBack));

        sequence.AppendCallback(() =>
        {
            image.color = color;
        });

        sequence.Append(rectTransform.DOScale(1f, 0.15f).SetEase(Ease.OutBack));
    }

    public void Clear(GameStartedEvent e)
    {
        Unoccupy();
    }

    public void Highlight()
    {
        image.color = Color.gray;
    }

    public void UnHighlight()
    {
        if (!IsOccupied)
            image.color = color;
        else
        {
            image.color = PieceDefinition.GetColor(_tempPieceType);
        }
    }
}