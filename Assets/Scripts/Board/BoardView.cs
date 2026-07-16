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
        [SerializeField] private Tile tilePrefab;

        private Tile[,] tiles;

        private void Awake()
        {
            GenerateBoard();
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
    }
}