using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class PieceDrag : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [SerializeField] private float rotateDelay = 1f;
    [SerializeField] private float movementThreshold = 20f;

    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;
    private Piece _piece;

    private Vector2 _startPosition;

    private bool _isDragging;
    private bool _isShaking;
    private float _holdTimer;

    private Vector2 _lastPointerPosition;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _piece = GetComponent<Piece>();

        _canvas = GameObject.FindGameObjectWithTag("Canvas").GetComponent<Canvas>();
    }

    private void Update()
    {
        if (!_isDragging || _isShaking)
            return;

        Vector2 currentPointerPosition = Input.mousePosition;

        float distance = Vector2.Distance(currentPointerPosition, _lastPointerPosition);

        if (distance <= movementThreshold)
        {
            _holdTimer += Time.deltaTime;

            if (_holdTimer >= rotateDelay)
            {
                _holdTimer = 0f;
                PlayShakeThenRotate();
                _piece.UnHighlightTiles();
            }
            
            if (_piece.CanPlace() & !_isShaking & !_piece.IsRotating)
                _piece.HighlightTiles();
        }
        else
        {
            _piece.UnHighlightTiles();
            _holdTimer = 0f;
            _lastPointerPosition = currentPointerPosition;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = true;
        _holdTimer = 0f;

        _lastPointerPosition = eventData.position;

        _startPosition = _rectTransform.anchoredPosition;

        transform.DOScale(1, .3f);

        _canvasGroup.blocksRaycasts = false;
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _isDragging = false;
        _isShaking = false;

        transform.DOKill();

        _canvasGroup.blocksRaycasts = true;

        if (_piece.CanPlace())
        {
            _piece.UnHighlightTiles();
            _piece.Place();
        }
        else
        {
            _piece.UnHighlightTiles();
            TurnToTray();
        }
    }

    private void TurnToTray()
    {
        transform.DOKill();

        Sequence sequence = DOTween.Sequence();

        sequence.Join(
            _rectTransform
                .DOAnchorPos(_startPosition, 0.2f)
                .SetEase(Ease.OutBack));

        sequence.Join(
            transform
                .DOScale(0.6f, 0.2f)
                .SetEase(Ease.OutBack));
    }

    private void PlayShakeThenRotate()
    {
        _isShaking = true;

        transform.DOKill();

        Sequence sequence = DOTween.Sequence();

        sequence.Append(transform.DOScale(1.08f, 0.05f));

        sequence.Join(transform.DOShakeRotation(
            duration: 0.08f,
            strength: new Vector3(0, 0, 8f),
            vibrato: 20,
            randomness: 90,
            fadeOut: true));

        sequence.Append(transform.DOScale(1f, 0.05f));

        sequence.OnComplete(() =>
        {
            _piece.Rotate90();
            _isShaking = false;
            _piece.UnHighlightTiles();
        });
    }
}