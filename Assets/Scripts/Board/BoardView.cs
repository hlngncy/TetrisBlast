using UnityEngine;
using UnityEngine.UI;

    public class BoardView : MonoBehaviour
    {
        [Header("Board")]
        [SerializeField] private int width = 8;
        [SerializeField] private int height = 8;

        [Header("References")]
        [SerializeField] private GridLayoutGroup gridLayout;
        [SerializeField] private Tile tilePrefab;
        
        public int Width => width;
        public int Height => height;

        private Tile[,] tiles;

        private void Awake()
        {
            GenerateBoard();
        }

        
        public bool TryGetCoordinates(Tile tile, out Vector2Int coords)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (tiles[x, y] == tile)
                    {
                        coords = new Vector2Int(x, y);
                        return true;
                    }
                }
            }

            coords = default;
            return false;
        }
        
        private void GenerateBoard()
        {
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = width;

            tiles = new Tile[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Tile tile = Instantiate(tilePrefab, gridLayout.transform);

                    tile.name = $"Tile ({x},{y})";

                    tiles[x, y] = tile;
                }
            }
        }
        
        public Tile GetTile(int x, int y)
        {
            return tiles[x, y];
        }
    }