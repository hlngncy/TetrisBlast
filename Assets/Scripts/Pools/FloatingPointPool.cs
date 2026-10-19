using System.Collections.Generic;
using UnityEngine;

public class FloatingPointPool : MonoBehaviour
{
    [SerializeField] private FloatingPoint prefab;
    [SerializeField] private int count = 10;
    private readonly Queue<FloatingPoint> pool = new();
    private readonly List<FloatingPoint> all = new();
    private readonly HashSet<FloatingPoint> active = new();
    private void Awake()
    {
        for (int i = 0; i < count; i++)
        {
            FloatingPoint point = Instantiate(prefab, transform);
            point.Initialize(this);
            point.gameObject.SetActive(false);
            all.Add(point);
            pool.Enqueue(point);
        }
        EventBus.Subscribe<GameStartedEvent>(ResetAll);
    }
    private void OnDestroy()
    {
        EventBus.Unsubscribe<GameStartedEvent>(ResetAll);
        foreach (var point in all) if (point != null) Destroy(point.gameObject);
    }
    private void ResetAll(GameStartedEvent e)
    {
        pool.Clear();
        active.Clear();
        foreach (var point in all)
        {
            point.Cancel();
            point.gameObject.SetActive(false);
            point.transform.SetParent(transform, false);
            pool.Enqueue(point);
        }
    }
    public FloatingPoint Get()
    {
        // Visual feedback may be dropped under load; gameplay must never throw.
        if (pool.Count == 0) return null;
        var point = pool.Dequeue();
        active.Add(point);
        point.gameObject.SetActive(true);
        return point;
    }
    public void Release(FloatingPoint point)
    {
        if (!active.Remove(point)) return;
        point.gameObject.SetActive(false);
        point.transform.SetParent(transform, false);
        pool.Enqueue(point);
    }
}
