using System.Collections.Generic;
using UnityEngine;

public class PiecePool : MonoBehaviour
{
    [SerializeField] private Piece[] prefabs;
    [SerializeField] private int countPerPrefab = 3;
    private readonly Dictionary<PieceType, Queue<Piece>> pools = new();
    private readonly HashSet<Piece> rented = new();
    private readonly List<PieceType> types = new();
    public IReadOnlyList<PieceType> Types => types;

    private void Awake()
    {
        foreach (Piece prefab in prefabs)
        {
            if (pools.ContainsKey(prefab.PieceType)) continue;
            var queue = new Queue<Piece>();
            pools.Add(prefab.PieceType, queue);
            types.Add(prefab.PieceType);
            for (int i = 0; i < Mathf.Max(3, countPerPrefab); i++)
            {
                Piece piece = Instantiate(prefab, transform);
                piece.gameObject.SetActive(false);
                queue.Enqueue(piece);
            }
        }
    }
    public Piece Get(PieceType type)
    {
        if (!pools.TryGetValue(type, out var queue) || queue.Count == 0) return null;
        Piece piece = queue.Dequeue();
        rented.Add(piece);
        piece.ResetForReuse();
        piece.gameObject.SetActive(true);
        return piece;
    }
    public void Release(Piece piece)
    {
        if (piece == null || !rented.Remove(piece)) return;
        piece.ResetForReuse();
        piece.gameObject.SetActive(false);
        piece.transform.SetParent(transform, false);
        pools[piece.PieceType].Enqueue(piece);
    }
}
