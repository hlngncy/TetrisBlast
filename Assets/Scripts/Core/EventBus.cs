using System;
using System.Collections.Generic;

public static class EventBus
{
    private static readonly Dictionary<Type, Delegate> Events = new();

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Clear() => Events.Clear();

    public static void Subscribe<T>(Action<T> callback)
    {
        if (Events.TryGetValue(typeof(T), out var del))
            Events[typeof(T)] = Delegate.Combine(del, callback);
        else
            Events[typeof(T)] = callback;
    }

    public static void Unsubscribe<T>(Action<T> callback)
    {
        if (!Events.TryGetValue(typeof(T), out var del))
            return;

        del = Delegate.Remove(del, callback);

        if (del == null)
            Events.Remove(typeof(T));
        else
            Events[typeof(T)] = del;
    }

    public static void Publish<T>(T eventData)
    {
        if (Events.TryGetValue(typeof(T), out var del))
        {
            (del as Action<T>)?.Invoke(eventData);
        }
    }
}

public struct PiecePlacedEvent
{
    public Piece Piece;
    public int SlotIndex;

    public PiecePlacedEvent(Piece piece, int slotIndex)
    {
        Piece = piece;
        SlotIndex = slotIndex;
    }
}

public struct LinesClearedEvent
{
    public int TileCount;
    public int LineCount;

    public LinesClearedEvent(int tileCount, int lineCount)
    {
        TileCount = tileCount;
        LineCount = lineCount;
    }
}

public struct ComboEvent
{
    public int ComboCount;

    public ComboEvent(int comboCount)
    {
        ComboCount = comboCount;
    }
}

public struct ScoreChangedEvent
{
    public int Score;

    public ScoreChangedEvent(int score)
    {
        Score = score;
    }
}

public readonly struct GameStartedEvent
{
}

public readonly struct GameOverEvent
{
}

public readonly struct ShuffleEvent
{
}
public readonly struct PieceRotateEvent
{
}

public readonly struct BombPlacedEvent
{
}
public readonly struct GameReadyEvent { }
public readonly struct TrayChangedEvent { }
public readonly struct RecoveryAvailableEvent { }
