
using System;
using UnityEngine;

public class PieceTray : MonoBehaviour
{
    [SerializeField] private RectTransform[] slots;
    [SerializeField] private PieceGenerator _generator;

    private bool rotated;
    private float holdTimer;

    private Piece[] pieces;

    public int SlotCount => slots.Length;
    public Piece[] Pieces => pieces;

    private void Awake()
    {
        pieces = new Piece[slots.Length];
    }

    public void SetPiece(int slotIndex, Piece piece)
    {
        pieces[slotIndex] = piece;

        RectTransform rect = piece.GetComponent<RectTransform>();

        rect.SetParent(slots[slotIndex], false);

        rect.anchoredPosition = Vector2.zero;
        rect.localRotation = Quaternion.identity;
        rect.localScale = Vector3.one * .6f;

        piece.SlotIndex = slotIndex;
    }

    public Piece GetPiece(int slotIndex)
    {
        return pieces[slotIndex];
    }

    public void RemovePiece(int slotIndex)
    {
        pieces[slotIndex]  = null;
    }

    public bool IsSlotEmpty(int slotIndex)
    {
        return pieces[slotIndex] == null;
    }

    public bool IsSlotsEmpty()
    {
        foreach (Piece piece in pieces)
        {
            if (piece != null)
                return false;
        }

        return true;
    }

    public void Reset()
    {
        pieces = new Piece[slots.Length];
    }
}