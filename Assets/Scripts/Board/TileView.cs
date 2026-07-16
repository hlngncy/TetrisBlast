using UnityEngine;

public class TileView : MonoBehaviour
{
    public Vector2Int Coordinate { get; private set; }

    public void Initialize(int x, int y)
    {
        Coordinate = new Vector2Int(x, y);
    }
}