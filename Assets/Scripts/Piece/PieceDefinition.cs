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
}

public enum PieceType{
    L,
    Square,
    Straight,
    Triangle,
}