using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class BombManager : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [SerializeField] private BoardCoordinator boardCoordinator;
    [SerializeField] private int bombCount = 3;
    [SerializeField] private TMP_Text bombCountText;

    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;

    private Vector2 _startPosition;
    private Tile _currentTile;

    private readonly List<Tile> _previewTiles = new();

    private void Awake()
    {
        bombCountText.text = bombCount.ToString();
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();

        _canvas = GameObject.FindGameObjectWithTag("Canvas")
            .GetComponent<Canvas>();
        EventBus.Subscribe<GameStartedEvent>(EnableDrag);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _startPosition = _rectTransform.anchoredPosition;

        transform.DOScale(1.3f, .3f);

        _canvasGroup.blocksRaycasts = false;
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.anchoredPosition +=
            eventData.delta / _canvas.scaleFactor;

        UpdateHoveredTile(eventData);
        UpdatePreview();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = true;

        ClearPreview();

        if (_currentTile != null)
        {
            EventBus.Publish(new BombPlacedEvent());
            boardCoordinator.Explode(_currentTile);
            ReturnToStart();
            bombCount--;
            bombCountText.text = bombCount.ToString();
            if (bombCount <= 0)
                DisableDrag();
            
            return;
        }

        ReturnToStart();
    }

    private void DisableDrag()
    {
        enabled = false;

        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.interactable = false;

        _canvasGroup.DOFade(0.6f, 0.2f);
    }
    
    private void EnableDrag(GameStartedEvent gameOverEvent)
    {
        enabled = true;

        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.interactable = true;

        _canvasGroup.alpha = 1f;

        bombCount = 3;
        bombCountText.text = bombCount.ToString();
    }
    
    private void UpdateHoveredTile(PointerEventData eventData)
    {
        _currentTile = null;

        List<RaycastResult> results = new();

        EventSystem.current.RaycastAll(eventData, results);

        foreach (var result in results)
        {
            if (result.gameObject.TryGetComponent(out Tile tile))
            {
                _currentTile = tile;
                return;
            }
        }
    }

    private void UpdatePreview()
    {
        ClearPreview();

        if (_currentTile == null)
            return;

        List<Tile> tiles = boardCoordinator.GetCrossTiles(_currentTile);

        foreach (Tile tile in tiles)
        {
            tile.Highlight();
            _previewTiles.Add(tile);
        }
    }

    private void ClearPreview()
    {
        foreach (Tile tile in _previewTiles)
            tile.UnHighlight();

        _previewTiles.Clear();
    }

    private void ReturnToStart()
    {
        transform.DOKill();

        Sequence sequence = DOTween.Sequence();

        sequence.Join(
            _rectTransform
                .DOAnchorPos(_startPosition, .2f)
                .SetEase(Ease.OutBack));

        sequence.Join(
            transform
                .DOScale(1f, .2f)
                .SetEase(Ease.OutBack));
    }
}