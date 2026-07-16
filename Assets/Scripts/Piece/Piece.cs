using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

    public class Piece : MonoBehaviour
    {
        [SerializeField] private PieceType pieceType;
        [SerializeField] List<Block> blocks;
        [SerializeField] private Vector2Int[] shape;
        
        public int SlotIndex { get; set; }
        public PieceType PieceType => pieceType;
        public IReadOnlyList<Vector2Int> Shape => shape;
        
        private GraphicRaycaster _raycaster;
        private RectTransform _rectTransform;
        private int _slotIndex;

        private void Awake()
        {
            _raycaster = GameObject.FindGameObjectWithTag("Canvas").GetComponent<GraphicRaycaster>();
            _rectTransform = GetComponent<RectTransform>();
            
            
            foreach (Block block in blocks)
            {
                block.Initialize(pieceType);
            }
        }

        public void Place()
        {
            foreach (Block block in blocks)
            {
                block.Occupy();
            }
            EventBus.Publish(new  PiecePlacedEvent(this, SlotIndex));
        }

        public bool CanPlace()
        {
            foreach (Block block in blocks)
            {
                block.UpdateCurrentTile(_raycaster);
                
                if (block.CurrentTile == null)
                    return false;

                if (block.CurrentTile.IsOccupied)
                    return false;
            }

            return true;
        }
        
        public void Rotate90()
        {
            for (int i = 0; i < shape.Length; i++)
            {
                Vector2Int p = shape[i];
                shape[i] = new Vector2Int(-p.y, p.x);
            }

            _rectTransform.DOKill();

            _rectTransform.DORotate(
                    new Vector3(0f, 0f, _rectTransform.eulerAngles.z - 90f),
                    0.18f,
                    RotateMode.FastBeyond360)
                .SetEase(Ease.OutBack);
        }
    }
