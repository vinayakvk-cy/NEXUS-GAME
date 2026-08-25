using System;

public static class GameplayEventSystem
{
    public static event Action<AttackDirection> OnAttack;

    public static void RecordAttack(
        AttackDirection direction)
    {
        OnAttack?.Invoke(direction);
    }
}

public enum AttackDirection
{
    Left,
    Right,
    Center
}