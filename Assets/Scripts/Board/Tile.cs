using UnityEngine;
using UnityEngine.UI;

    public class Tile : MonoBehaviour
    {
        [SerializeField] Image image;
        public Vector2Int Coordinate { get; private set; }
        
        public bool IsOccupied { get; private set; }

        public void Occupy(PieceType pieceType)
        {
            IsOccupied = true;
            image.color = PieceDefinition.GetColor(pieceType);
        }

        public void Unoccupy()
        {
            image.color = Color.white;
            IsOccupied = false;
        }
    }