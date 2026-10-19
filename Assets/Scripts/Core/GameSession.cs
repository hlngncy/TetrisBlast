using UnityEngine;

// Only the turn coordinator may unlock input after a board mutation.
public static class GameSession
{
    public enum Phase { Menu, Resolving, Playing, GameOver }
    public static Phase State { get; private set; }
    public static bool CanInteract => State == Phase.Playing;
    public static Object DragOwner { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() { State = Phase.Menu; DragOwner = null; }

    public static bool TryBeginDrag(Object owner)
    {
        if (!CanInteract || DragOwner != null) return false;
        DragOwner = owner;
        return true;
    }
    public static void EndDrag(Object owner) { if (DragOwner == owner) DragOwner = null; }
    public static void StartNewGame()
    {
        State = Phase.Resolving;
        DragOwner = null;
        EventBus.Publish(new GameStartedEvent());
        // Every subscriber has reset before move availability is evaluated.
        EventBus.Publish(new GameReadyEvent());
    }
    public static void Resolve() { State = Phase.Resolving; DragOwner = null; }
    public static void Resume() { State = Phase.Playing; }
    public static void Finish()
    {
        if (State == Phase.GameOver) return;
        State = Phase.GameOver;
        DragOwner = null;
        EventBus.Publish(new GameOverEvent());
    }
}
