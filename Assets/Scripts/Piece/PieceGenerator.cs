using BlockBlast.Piece;
using UnityEngine;

public class PieceGenerator : MonoBehaviour
{
    [SerializeField] private PiecePool piecePool;
    [SerializeField] private PieceTray pieceTray;

    private void Start()
    {
        FillTray();
    }

    public void FillTray()
    {
        for (int i = 0; i < pieceTray.SlotCount; i++)
        {
            if (!pieceTray.IsSlotEmpty(i))
                continue;

            SpawnPiece(i);
        }
    }

    private void SpawnPiece(int slotIndex)
    {
        Piece piece = piecePool.Get();

        if (piece == null)
            return;

        pieceTray.SetPiece(slotIndex, piece);
        piece.Placed.AddListener(ReleasePiece);
    }

    private void ReleasePiece(int slotIndex)
    {
        Piece piece = pieceTray.GetPiece(slotIndex);
        piecePool.Release(piece);
        pieceTray.RemovePiece(slotIndex);
        piece.Placed.RemoveListener(ReleasePiece);
        if (pieceTray.IsSlotsEmpty())
        {
            FillTray();
        }
    }
}