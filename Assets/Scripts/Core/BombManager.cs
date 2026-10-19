using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class BombManager : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private BoardCoordinator boardCoordinator;
    [SerializeField] private int bombCount = 3;
    [SerializeField] private TMP_Text bombCountText;
    [SerializeField] private RectTransform dragIcon;
    private Transform iconHome;
    private Vector3 iconPosition;
    public int RemainingBombCount => bombCount;
    private int initialCount, pointerId;
    private RectTransform rect;
    private CanvasGroup group;
    private Canvas canvas;
    private Vector2 startPosition;
    private Tile hovered;
    private bool dragging;
    private Tween returnTween;
    private readonly List<Tile> preview = new();

    private void Awake()
    {
        initialCount = bombCount;
        if (dragIcon != null) { iconHome=dragIcon.parent; iconPosition=dragIcon.localPosition; }
        rect = (RectTransform)transform;
        startPosition = rect.anchoredPosition;
        group = GetComponent<CanvasGroup>();
        canvas = GameObject.FindGameObjectWithTag("Canvas").GetComponent<Canvas>();
        EventBus.Subscribe<GameStartedEvent>(ResetGame);
        Refresh();
    }
    private void OnDisable()
    {
        if (rect == null) return;
        returnTween?.Kill();
        RestoreIcon();
        rect.DOKill();
        ClearPreview();
        dragging = false;
        hovered = null;
        rect.anchoredPosition = startPosition;
        rect.localScale = Vector3.one;
        GameSession.EndDrag(this);
        Refresh();
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(ResetGame);
        returnTween?.Kill();
        RestoreIcon();
        rect.DOKill();
        GameSession.EndDrag(this);
    }
    private void ResetGame(GameStartedEvent e)
    {
        returnTween?.Kill();
        RestoreIcon();
        rect.DOKill();
        ClearPreview();
        dragging = false;
        hovered = null;
        rect.anchoredPosition = startPosition;
        rect.localScale = Vector3.one;
        bombCount = initialCount;
        Refresh();
    }
    private void Refresh()
    {
        bombCountText.text = bombCount.ToString();
        group.blocksRaycasts = group.interactable = bombCount > 0;
        group.alpha = bombCount > 0 ? 1f : .6f;
    }
    public void OnBeginDrag(PointerEventData e)
    {
        if (bombCount <= 0 || !GameSession.TryBeginDrag(this)) return;
        returnTween?.Kill();
        RestoreIcon();
        rect.DOKill();
        dragging = true;
        pointerId = e.pointerId;
        hovered = null;
        if(dragIcon!=null)
        {
            dragIcon.SetParent(rect.parent,true);
            dragIcon.SetAsLastSibling();
            dragIcon.DOScale(1.35f,.12f);
            MoveIcon(e);
        }
        group.blocksRaycasts = false;
        UpdatePreview(e);
    }
    public void OnDrag(PointerEventData e)
    {
        if (!dragging || e.pointerId != pointerId) return;
        MoveIcon(e);
        UpdatePreview(e);
    }
    private void UpdatePreview(PointerEventData e)
    {
        Tile next = null;
        RectTransform boardRect = (RectTransform)boardCoordinator.Board.transform;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(boardRect, e.position, e.pressEventCamera, out var world))
            boardCoordinator.Board.TryGetTileAtWorldPoint(world, out next);
        if (next == hovered) return;
        ClearPreview();
        hovered = next;
        if (hovered == null) return;
        boardCoordinator.GetCrossTiles(hovered, preview);
        foreach (Tile tile in preview) tile.Highlight();
    }
    public void OnEndDrag(PointerEventData e)
    {
        if (!dragging || e.pointerId != pointerId) return;
        UpdatePreview(e);
        dragging = false;
        GameSession.EndDrag(this);
        bool useful = false;
        foreach (Tile tile in preview) { tile.UnHighlight(); useful |= tile.IsOccupied; }
        if (GameSession.CanInteract && bombCount > 0 && useful)
        {
            bombCount--;
            // Decrement before the coordinator evaluates recovery availability.
            boardCoordinator.Explode(preview, hovered);
        }
        preview.Clear();
        hovered = null;
        Refresh();
        if(dragIcon!=null)
        {
            dragIcon.DOKill();
            returnTween=DOTween.Sequence()
                .Join(dragIcon.DOMove(iconHome.TransformPoint(iconPosition),.18f).SetEase(Ease.OutCubic))
                .Join(dragIcon.DOScale(1,.18f))
                .OnComplete(RestoreIcon);
        }
    }
    private void MoveIcon(PointerEventData e)
    {
        if(dragIcon==null)return;
        if(RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)dragIcon.parent,e.position,e.pressEventCamera,out var world))
            dragIcon.position=world;
    }
    private void RestoreIcon()
    {
        if(dragIcon==null || iconHome==null)return;
        dragIcon.DOKill();
        dragIcon.SetParent(iconHome,false);
        dragIcon.localPosition=iconPosition;
        dragIcon.localScale=Vector3.one;
    }
    private void ClearPreview()
    {
        foreach (Tile tile in preview) if (tile != null) tile.UnHighlight();
        preview.Clear();
    }
}
