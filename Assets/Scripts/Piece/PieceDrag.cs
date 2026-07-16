using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class PieceDrag : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [SerializeField] private float rotateDelay = 1f;
    [SerializeField] private float movementThreshold = 5f;

    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;
    private Piece _piece;

    private Vector2 _startPosition;

    private bool _isDragging;
    private bool _rotated;
    private float _holdTimer;

    private Vector2 _lastPointerPosition;

    private void Awake()
    {
        _rectTransform = (RectTransform)transform;
        _canvasGroup = GetComponent<CanvasGroup>();
        _rectTransform = GetComponent<RectTransform>();
        _piece = GetComponent<Piece>();

        _canvas = GameObject.FindGameObjectWithTag("Canvas").GetComponent<Canvas>();
    }

    private void Update()
    {
        if (!_isDragging)
            return;

        Vector2 currentPointerPosition = Input.mousePosition;

        float distance = Vector2.Distance(currentPointerPosition, _lastPointerPosition);

        if (distance <= movementThreshold)
        {
            _holdTimer += Time.deltaTime;

            if (_holdTimer >= rotateDelay)
            {
                _piece.Rotate90();

                // Yeni bekleme süresini başlat
                _holdTimer = 0f;
            }
        }
        else
        {
            _holdTimer = 0f;
            _lastPointerPosition = currentPointerPosition;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = true;
        _rotated = false;
        _holdTimer = 0f;

        _lastPointerPosition = eventData.position;

        _startPosition = _rectTransform.anchoredPosition;

        transform.localScale = Vector3.one;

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

        _canvasGroup.blocksRaycasts = true;

        if (_piece.CanPlace())
        {
            _piece.Place();
        }
        else
        {
            _rectTransform.anchoredPosition = _startPosition;
            transform.localScale = Vector3.one * 0.6f;
        }
    }
}