using UnityEngine;

namespace BlockBlast.Board
{
    public class TileView : MonoBehaviour
    {
        [SerializeField] private RectTransform rectTransform;

        public RectTransform RectTransform => rectTransform;

        public Vector2Int Coordinate { get; private set; }

        public void Initialize(Vector2Int coordinate)
        {
            Coordinate = coordinate;
        }
    }
}