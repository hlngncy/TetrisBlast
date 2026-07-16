using System;
using System.Collections.Generic;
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
        public UnityEvent<int> Placed = new ();
        public IReadOnlyList<Vector2Int> Shape => shape;
        
        private BoardCoordinator _boardCoordinator;
        private GraphicRaycaster _raycaster;
        private RectTransform _rectTransform;

        private void Awake()
        {
            _raycaster = GameObject.FindGameObjectWithTag("Canvas").GetComponent<GraphicRaycaster>();
            _boardCoordinator = GameObject.FindGameObjectWithTag("BoardCoordinator").GetComponent<BoardCoordinator>();
            _rectTransform = GetComponent<RectTransform>();
            
            foreach (Block block in blocks)
            {
                block.Initialize(pieceType);
            }
            
            Placed.AddListener(_boardCoordinator.PlacePiece);
        }

        public void Place()
        {
            foreach (Block block in blocks)
            {
                block.CurrentTile.Occupy(pieceType);
            }
            Placed.Invoke(SlotIndex);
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
            _rectTransform.Rotate(0f, 0f, -90f);
            for (int i = 0; i < shape.Length; i++)
            {
                Vector2Int p = shape[i];
                shape[i] = new Vector2Int(-p.y, p.x);
            }
        }
    }
