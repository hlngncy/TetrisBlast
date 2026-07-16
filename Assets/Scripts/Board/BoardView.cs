using UnityEngine;
using UnityEngine.UI;

namespace BlockBlast.Board
{
    public class BoardView : MonoBehaviour
    {
        [Header("Board")]
        [SerializeField] private int width = 10;
        [SerializeField] private int height = 8;

        [Header("References")]
        [SerializeField] private GridLayoutGroup gridLayout;
        [SerializeField] private TileView tilePrefab;

        [Header("World")]
        [SerializeField] private Camera gameplayCamera;
        [SerializeField] private Transform blockRoot;
        [SerializeField] private Transform previewRoot;

        private TileView[,] tiles;

        public int Width => width;
        public int Height => height;
        
        public Transform BlockRoot => blockRoot;

        public Transform PreviewRoot => previewRoot;

        private void Awake()
        {
            GenerateBoard();
        }

        private void GenerateBoard()
        {
            ClearBoard();

            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = width;

            tiles = new TileView[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    TileView tile = Instantiate(tilePrefab, gridLayout.transform);

                    tile.name = $"Tile ({x},{y})";

                    tiles[x, y] = tile;
                }
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(
                (RectTransform)gridLayout.transform);
        }

        private void ClearBoard()
        {
            for (int i = gridLayout.transform.childCount - 1; i >= 0; i--)
            {
#if UNITY_EDITOR
                if (!Application.isPlaying)
                    DestroyImmediate(gridLayout.transform.GetChild(i).gameObject);
                else
#endif
                    Destroy(gridLayout.transform.GetChild(i).gameObject);
            }
        }

        public TileView GetTile(Vector2Int coordinate)
        {
            return tiles[coordinate.x, coordinate.y];
        }

        public Vector3 GetWorldPosition(Vector2Int coordinate)
        {
            RectTransform rect = GetTile(coordinate).RectTransform;

            Vector2 screenPosition =
                RectTransformUtility.WorldToScreenPoint(null, rect.position);

            Vector3 worldPosition =
                gameplayCamera.ScreenToWorldPoint(new Vector3(
                    screenPosition.x,
                    screenPosition.y,
                    Mathf.Abs(gameplayCamera.transform.position.z)));

            worldPosition.z = 0f;

            return worldPosition;
        }

        public bool IsInsideBoard(Vector2Int coordinate)
        {
            return coordinate.x >= 0 &&
                   coordinate.x < width &&
                   coordinate.y >= 0 &&
                   coordinate.y < height;
        }
    }
}