
using System;
using UnityEngine;

public class PieceGenerator : MonoBehaviour
{
    [SerializeField] private PiecePool piecePool;
    [SerializeField] private PieceTray pieceTray;

    private void Start()
    {
        EventBus.Subscribe<GameStartedEvent>(Initialize);
        EventBus.Subscribe<GameOverEvent>(ClearTray);
        EventBus.Subscribe<PiecePlacedEvent>(ReleasePiece);
        EventBus.Subscribe<ShuffleEvent>(Shuffle);
    }

    private void Initialize(GameStartedEvent gameStartedEvent)
    {
        FillTray();
    }

    private void ClearTray(GameOverEvent gameOverEvent)
    {
        for (int i = 0; i < 3; i++)
        {
            if (pieceTray.GetPiece(i) != null)
            {
                piecePool.Release(pieceTray.GetPiece(i));
                pieceTray.RemovePiece(i);
            }
        } 
        pieceTray.Reset();
    }

    private void Shuffle(ShuffleEvent gameOverEvent)
    {
        for (int i = 0; i < 3; i++)
        {
            if (pieceTray.GetPiece(i) != null)
            {
                piecePool.Release(pieceTray.GetPiece(i));
                pieceTray.RemovePiece(i);
            }
        } 
        pieceTray.Reset();
        FillTray();
    }
    
    private void FillTray()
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
    }

    private void ReleasePiece(PiecePlacedEvent e)
    {
        Piece piece = pieceTray.GetPiece(e.SlotIndex);
        piecePool.Release(piece);
        pieceTray.RemovePiece(e.SlotIndex);
        if (pieceTray.IsSlotsEmpty())
        {
            FillTray();
        }
    }
}