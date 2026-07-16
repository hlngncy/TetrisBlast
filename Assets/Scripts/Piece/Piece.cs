using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlockBlast.Piece
{
    public class Piece : MonoBehaviour
    {
        [SerializeField] private PieceType pieceType;

        [SerializeField] List<Block> blocks;
        GraphicRaycaster _raycaster;

        public PieceType PieceType => pieceType;
        public IReadOnlyList<Block> Blocks => blocks;

        private void Awake()
        {
            _raycaster = GameObject.FindGameObjectWithTag("Canvas").GetComponent<GraphicRaycaster>();
        }

        public void Place()
        {
            foreach (Block block in blocks)
            {
                block.CurrentTile.Occupy(pieceType);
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