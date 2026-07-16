using System.Collections.Generic;
using UnityEngine;

public class FloatingPointPool : MonoBehaviour
{
    [SerializeField] private FloatingPoint prefab;
    [SerializeField] private int count = 10;

    private readonly Queue<FloatingPoint> pool = new();

    private void Awake()
    {
        for (int i = 0; i < count; i++)
        {
            FloatingPoint point = Instantiate(prefab, transform);

            point.Initialize(this);

            point.gameObject.SetActive(false);

            pool.Enqueue(point);
        }
    }

    public FloatingPoint Get()
    {
        FloatingPoint point = pool.Dequeue();

        point.gameObject.SetActive(true);

        return point;
    }

    public void Release(FloatingPoint point)
    {
        point.gameObject.SetActive(false);

        pool.Enqueue(point);
    }
}