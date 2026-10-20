using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Color color;
    private PieceType pieceType;
    public bool IsOccupied { get; private set; }
    public bool IsClearing { get; private set; }
    public Vector2Int Coordinates { get; set; }
    private RectTransform rectTransform;
    private Sequence clearSequence;

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
        image.raycastTarget = false; // Placement uses board coordinates, not UI raycasts.
        EventBus.Subscribe<GameStartedEvent>(Clear);
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(Clear);
        clearSequence?.Kill();
    }
    public void Occupy(PieceType type)
    {
        clearSequence?.Kill();
        IsClearing = false;
        rectTransform.localScale = Vector3.one;
        IsOccupied = true;
        pieceType = type;
        image.color = PieceDefinition.GetColor(type);
    }
    public void Unoccupy()
    {
        if (!IsOccupied) return;
        clearSequence?.Kill();
        IsOccupied = false;
        IsClearing = true;
        ClearBurst.Emit(transform.position, PieceDefinition.GetColor(pieceType));
        clearSequence = DOTween.Sequence().SetTarget(this);
        clearSequence.Append(rectTransform.DOScale(1.18f, .07f).SetEase(Ease.OutBack));
        clearSequence.Join(image.DOColor(Color.Lerp(PieceDefinition.GetColor(pieceType), Color.white, .8f), .055f));
        clearSequence.Append(rectTransform.DOScale(.15f, .13f).SetEase(Ease.InBack));
        clearSequence.AppendCallback(() => image.color = color);
        clearSequence.Append(rectTransform.DOScale(1f, .12f).SetEase(Ease.OutBack));
        clearSequence.OnKill(() => IsClearing = false);
    }
    public void Clear(GameStartedEvent e)
    {
        clearSequence?.Kill();
        IsOccupied = IsClearing = false;
        rectTransform.localScale = Vector3.one;
        image.color = color;
    }
    public void Highlight() => image.color = Color.Lerp(color, new Color(1f,.75f,.45f),.55f);
    public void Preview(PieceType type, bool completesLine)
    {
        Color tint=PieceDefinition.GetColor(type);
        image.color=completesLine ? Color.Lerp(tint,Color.white,.45f) : Color.Lerp(color,tint,.55f);
    }
    public void UnHighlight() => image.color = IsOccupied ? PieceDefinition.GetColor(pieceType) : color;
}
