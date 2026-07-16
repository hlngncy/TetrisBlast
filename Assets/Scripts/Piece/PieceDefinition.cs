using UnityEngine;

public static class PieceDefinition
{
    public static Color GetColor(PieceType pieceType)
    {
        switch (pieceType)
        {
            case PieceType.L:
                return Color.blue;
            case PieceType.Square:
                return Color.red;
            case PieceType.Straight:
                return Color.green;
            case PieceType.Triangle:
                return Color.yellow;
        }
        return Color.white;
    }

    public static int GetPlacementScore()
    {
        return 4;
    }
}

public enum PieceType{
    L,
    Square,
    Straight,
    Triangle,
}