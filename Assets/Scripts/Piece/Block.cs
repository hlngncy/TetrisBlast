using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

    public class Block : MonoBehaviour
    {
        [SerializeField] private Image image;
        private Tile _currentTile;

        public Tile CurrentTile => _currentTile;
        
        private PieceType _pieceType;

        public void Initialize(PieceType pieceType)
        {
            image.color = PieceDefinition.GetColor(pieceType);
            _pieceType = pieceType;
        }

        public void Occupy()
        {
            _currentTile.Occupy(_pieceType);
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

            _currentTile = null;

            foreach (RaycastResult result in results)
            {
                if (result.gameObject.TryGetComponent(out Tile tile))
                {
                    _currentTile = tile;
                    return;
                }
            }
        }
    }