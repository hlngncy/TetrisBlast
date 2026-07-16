using UnityEngine;
using UnityEngine.EventSystems;

namespace BlockBlast.Piece
{
    [RequireComponent(typeof(CanvasGroup))]
    public class PieceDrag : MonoBehaviour,
        IBeginDragHandler,
        IDragHandler,
        IEndDragHandler
    {
        [SerializeField] private Canvas canvas;

        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;

        private Vector2 startPosition;
        private Transform startParent;

        private Piece piece;

        private void Awake()
        {
            rectTransform = (RectTransform)transform;
            canvasGroup = GetComponent<CanvasGroup>();
            piece = GetComponent<Piece>();
            canvas = GameObject.FindGameObjectWithTag("Canvas").GetComponent<Canvas>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            startPosition = rectTransform.anchoredPosition;
            startParent = transform.parent;
            transform.localScale = Vector3.one;

            canvasGroup.blocksRaycasts = false;

            transform.SetAsLastSibling();
        }

        public void OnDrag(PointerEventData eventData)
        {
            rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            canvasGroup.blocksRaycasts = true;

            if (piece.CanPlace())
            {
                piece.Place();
            }
            else
            {
                rectTransform.anchoredPosition = startPosition;
                
                transform.localScale = Vector3.one * .6f;
            }
        }
    }
}