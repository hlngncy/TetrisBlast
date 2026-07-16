using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace BlockBlast.Piece
{
    public class Piece : MonoBehaviour
    {
        [SerializeField] private PieceType pieceType;

        [SerializeField] List<Block> blocks;
        GraphicRaycaster _raycaster;
        public int SlotIndex { get; set; }

        public PieceType PieceType => pieceType;

        public UnityEvent<int> Placed = new ();

        private void Awake()
        {
            _raycaster = GameObject.FindGameObjectWithTag("Canvas").GetComponent<GraphicRaycaster>();
            foreach (Block block in blocks)
            {
                block.Initialize(pieceType);
            }
        }

        public void Place()
        {
            foreach (Block block in blocks)
            {
                block.CurrentTile.Occupy(pieceType);
                Placed.Invoke(SlotIndex);
            }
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
    }
}