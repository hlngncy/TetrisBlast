using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class PieceDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private RectTransform rect;
    private CanvasGroup group;
    private Canvas canvas;
    private Piece piece;
    private Vector2 startPosition;
    private bool dragging;
    private int pointerId;
    private Tween movement;
    private bool previewDirty;
    private Matrix4x4 lastPreviewMatrix;

    private void Awake()
    {
        rect = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        piece = GetComponent<Piece>();
        canvas = GameObject.FindGameObjectWithTag("Canvas").GetComponent<Canvas>();
    }
    public void ResetInteraction()
    {
        // Pool reset can run before this component's Awake on a newly created instance.
        if (rect == null) Awake();
        movement?.Kill();
        dragging = false;
        group.blocksRaycasts = group.interactable = true;
        group.alpha = 1;
        GameSession.EndDrag(this);
    }
    private void OnDisable()
    {
        if (dragging)
        {
            piece.CompleteRotation();
            piece.UnHighlightTiles();
            rect.anchoredPosition = startPosition;
        }
        ResetInteraction();
    }
    private void Update()
    {
        if (!dragging || !GameSession.CanInteract) return;
        if (piece.IsRotating) return;
        var matrix = rect.localToWorldMatrix;
        if (!previewDirty && matrix == lastPreviewMatrix) return;
        previewDirty = false;
        lastPreviewMatrix = matrix;
        piece.HighlightTiles();
    }
    public void OnPointerClick(PointerEventData e)
    {
        if (!GameSession.CanInteract || GameSession.DragOwner != null || e.dragging || e.button != PointerEventData.InputButton.Left) return;
        piece.Rotate90();
    }
    public void OnBeginDrag(PointerEventData e)
    {
        if (!GameSession.TryBeginDrag(this)) return;
        movement?.Kill();
        rect.DOKill();
        piece.CompleteRotation();
        dragging = true;
        previewDirty = true;
        pointerId = e.pointerId;
        startPosition = rect.anchoredPosition;
        // Placement geometry is immediately at board scale, even on a quick release.
        rect.localScale = Vector3.one;
        if (e.pointerId >= 0) rect.anchoredPosition += Vector2.up * 140f;
        group.blocksRaycasts = false;
        transform.SetAsLastSibling();
    }
    public void OnDrag(PointerEventData e)
    {
        if (!dragging || e.pointerId != pointerId) return;
        rect.anchoredPosition += e.delta / (canvas.scaleFactor * PolishLayout.ContentScale);
    }
    public void OnEndDrag(PointerEventData e)
    {
        if (!dragging || e.pointerId != pointerId) return;
        dragging = false;
        group.blocksRaycasts = true;
        piece.CompleteRotation();
        piece.UnHighlightTiles();
        GameSession.EndDrag(this);
        if (GameSession.CanInteract && piece.CanPlace()) piece.Place();
        else
        {
            movement?.Kill();
            movement = DOTween.Sequence().SetTarget(this)
                .Join(rect.DOAnchorPos(startPosition, .2f).SetEase(Ease.OutBack))
                .Join(rect.DOScale(.6f, .2f).SetEase(Ease.OutBack));
        }
    }
}
