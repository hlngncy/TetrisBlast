using System.Collections.Generic;
using BlockBlast.Board;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlockBlast.Piece
{
    public class Block : MonoBehaviour
    {
        [SerializeField] private Image image;
        private Tile currentTile;

        public Tile CurrentTile => currentTile;

        public bool IsOnValidTile =>
            currentTile != null && !currentTile.IsOccupied;

        public void Initialize(PieceType pieceType)
        {
            image.color = PieceColor.GetColor(pieceType);
        }

        public void UpdateCurrentTile(GraphicRaycaster raycaster)
        {
            RectTransform rect = (RectTransform)transform;

            Vector3 worldCenter = rect.TransformPoint(rect.rect.center);

            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(
                raycaster.eventCamera,
                worldCenter);

            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = screenPoint
            };

            List<RaycastResult> results = new();

            raycaster.Raycast(pointerData, results);

            currentTile = null;

            foreach (RaycastResult result in results)
            {
                if (result.gameObject.TryGetComponent(out Tile tile))
                {
                    currentTile = tile;
                    return;
                }
            }
        }
    }
}