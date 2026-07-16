using UnityEngine;

public class Board : MonoBehaviour
{
    [SerializeField] private int width = 8;
    [SerializeField] private int height = 8;

    private Tile[,] tiles;

    public int Width => width;
    public int Height => height;

    public void Initialize(Tile[,] boardTiles)
    {
        tiles = boardTiles;
    }

    public Tile GetTile(int x, int y)
    {
        return tiles[x, y];
    }
}