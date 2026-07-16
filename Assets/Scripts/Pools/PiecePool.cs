using System.Collections.Generic;
using BlockBlast.Piece;
using UnityEngine;

public class PiecePool : MonoBehaviour
{
    [SerializeField] private Piece[] prefabs;
    [SerializeField] private int countPerPrefab = 3;

    private readonly Queue<Piece> pool = new();

    private void Awake()
    {
        List<Piece> pieces = new();

        foreach (Piece prefab in prefabs)
        {
            for (int i = 0; i < countPerPrefab; i++)
            {
                Piece piece = Instantiate(prefab, transform);

                piece.gameObject.SetActive(false);

                pieces.Add(piece);
            }
        }

        Shuffle(pieces);

        foreach (Piece piece in pieces)
            pool.Enqueue(piece);
    }

    public Piece Get()
    {
        if (pool.Count == 0)
            return null;

        Piece piece = pool.Dequeue();

        piece.gameObject.SetActive(true);

        return piece;
    }

    public void Release(Piece piece)
    {
        piece.gameObject.SetActive(false);
        piece.transform.SetParent(transform, false);

        pool.Enqueue(piece);
    }

    private void Shuffle(List<Piece> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int random = Random.Range(i, list.Count);

            (list[i], list[random]) = (list[random], list[i]);
        }
    }
}