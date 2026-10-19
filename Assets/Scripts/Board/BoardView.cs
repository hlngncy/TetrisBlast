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
        coords = tile != null ? tile.Coordinates : default;
        return tile != null && coords.x >= 0 && coords.x < width &&
               coords.y >= 0 && coords.y < height && tiles[coords.x, coords.y] == tile;
    }

    // Coordinates come from the actual layout, so padding, scaling and aspect ratios agree.
    public bool TryGetTileAtWorldPoint(Vector3 worldPoint, out Tile tile)
    {
        tile = null;
        RectTransform root = (RectTransform)gridLayout.transform;
        Vector2 local = root.InverseTransformPoint(worldPoint);
        Vector2 first = root.InverseTransformPoint(tiles[0, 0].transform.position);
        Vector2 nextX = root.InverseTransformPoint(tiles[1, 0].transform.position);
        Vector2 nextY = root.InverseTransformPoint(tiles[0, 1].transform.position);
        float stepX = nextX.x - first.x;
        float stepY = nextY.y - first.y;
        if (Mathf.Abs(stepX) < .001f || Mathf.Abs(stepY) < .001f) return false;
        int x = Mathf.RoundToInt((local.x - first.x) / stepX);
        int y = Mathf.RoundToInt((local.y - first.y) / stepY);
        if (x < 0 || x >= width || y < 0 || y >= height) return false;
        Tile candidate = tiles[x, y];
        RectTransform rect = (RectTransform)candidate.transform;
        if (!rect.rect.Contains(rect.InverseTransformPoint(worldPoint))) return false;
        tile = candidate;
        return true;
    }

    public bool HasClearingTiles
    {
        get
        {
            foreach (Tile tile in tiles) if (tile.IsClearing) return true;
            return false;
        }
    }

    private void GenerateBoard()
    {
        gridLayout.startAxis = GridLayoutGroup.Axis.Horizontal;
        gridLayout.startCorner = GridLayoutGroup.Corner.UpperLeft;
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = width;

        tiles = new Tile[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Tile tile = Instantiate(tilePrefab, gridLayout.transform);

                tile.name = $"Tile ({x},{y})";
                tile.Coordinates = new Vector2Int(x, y);

                tiles[x, y] = tile;
            }
        }
    }

    public Tile GetTile(int x, int y)
    {
        return tiles[x, y];
    }
}
