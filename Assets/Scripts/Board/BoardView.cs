using UnityEngine;

public class BoardView : MonoBehaviour
{
    [Header("Board")]
    [SerializeField] private int width = 8;
    [SerializeField] private int height = 8;
    [SerializeField] private float cellSize = 1f;

    [Header("References")]
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private Transform tileRoot;
    [SerializeField] private Transform blockRoot;

    private TileView[,] tileViews;

    public TileView[,] TileViews => tileViews;

    private void Awake()
    {
        GenerateBoard();
    }

    private void GenerateBoard()
    {
        tileViews = new TileView[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float offsetX = (width - 1) * 0.5f;
                float offsetY = (height - 1) * 0.5f;

                Vector3 position = new Vector3(
                    (x - offsetX) * cellSize,
                    (y - offsetY) * cellSize,
                    0f);

                GameObject tile = Instantiate(
                    tilePrefab,
                    position,
                    Quaternion.identity,
                    tileRoot);

                TileView tileView = tile.GetComponent<TileView>();

                tileView.Initialize(x, y);

                tileViews[x, y] = tileView;
            }
        }
    }

    public Vector3 GetWorldPosition(Vector2Int coordinate)
    {
        return tileViews[coordinate.x, coordinate.y].transform.position;
    }

    public Transform BlockRoot => blockRoot;
}