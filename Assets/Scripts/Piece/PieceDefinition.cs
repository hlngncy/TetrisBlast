using UnityEngine;

public static class PieceDefinition
{
    public static Color GetColor(PieceType pieceType)
    {
        switch (pieceType)
        {
            case PieceType.L:
                return new Color32(0, 238, 255, 255);      // Electric Cyan

            case PieceType.Square:
                return new Color32(255, 64, 64, 255);      // Neon Red

            case PieceType.Straight:
                return new Color32(57, 255, 20, 255);      // Neon Green

            case PieceType.Triangle:
                return new Color32(255, 225, 0, 255);      // Bright Yellow

            default:
                return Color.white;
        }
    }

    public static int GetPlacementScore()
    {
        return 4;
    }


    public static Vector2Int[][] GetRotations(PieceType pieceType)
    {
        switch (pieceType)
        {
            case PieceType.Square:
                return new[]
                {
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1)
                    }
                };
                break;

            case PieceType.Straight:
                return new[]
                {
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(0,1),
                        new Vector2Int(0,2),
                        new Vector2Int(0,3)
                    },
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(2,0),
                        new Vector2Int(3,0)
                    }
                };
                break;

            case PieceType.L:
                return new[]
                {
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(0,1),
                        new Vector2Int(0,2),
                        new Vector2Int(1,2)
                    },
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(2,0),
                        new Vector2Int(0,1)
                    },
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(1,1),
                        new Vector2Int(1,2)
                    },
                    new[]
                    {
                        new Vector2Int(2,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1),
                        new Vector2Int(2,1)
                    }
                };
                break;

            case PieceType.Triangle:
                return new[]
                {
                    // ▲
                    new[]
                    {
                        new Vector2Int(1,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1),
                        new Vector2Int(2,1)
                    },

                    // ▶
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1),
                        new Vector2Int(0,2)
                    },

                    // ▼
                    new[]
                    {
                        new Vector2Int(0,0),
                        new Vector2Int(1,0),
                        new Vector2Int(2,0),
                        new Vector2Int(1,1)
                    },

                    // ◀
                    new[]
                    {
                        new Vector2Int(1,0),
                        new Vector2Int(0,1),
                        new Vector2Int(1,1),
                        new Vector2Int(1,2)
                    }
                };
        }
        return null;
    }
}

public enum PieceType{
    L,
    Square,
    Straight,
    Triangle,
}