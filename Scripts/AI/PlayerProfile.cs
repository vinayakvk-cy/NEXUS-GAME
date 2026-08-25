using UnityEngine;

public class PlayerProfile : MonoBehaviour
{
    [Header("Attack Statistics")]
    public int leftAttacks;
    public int rightAttacks;
    public int centerAttacks;

    public int TotalAttacks
    {
        get
        {
            return leftAttacks +
                   rightAttacks +
                   centerAttacks;
        }
    }

    public void RegisterAttack(AttackDirection direction)
    {
        switch (direction)
        {
            case AttackDirection.Left:
                leftAttacks++;
                break;

            case AttackDirection.Right:
                rightAttacks++;
                break;

            case AttackDirection.Center:
                centerAttacks++;
                break;
        }

        Debug.Log(
            $"Player DNA → " +
            $"Left: {leftAttacks}, " +
            $"Right: {rightAttacks}, " +
            $"Center: {centerAttacks}"
        );
    }

    public float GetLeftPercentage()
    {
        if (TotalAttacks == 0)
            return 0f;

        return (float)leftAttacks / TotalAttacks * 100f;
    }

    public float GetRightPercentage()
    {
        if (TotalAttacks == 0)
            return 0f;

        return (float)rightAttacks / TotalAttacks * 100f;
    }

    public float GetCenterPercentage()
    {
        if (TotalAttacks == 0)
            return 0f;

        return (float)centerAttacks / TotalAttacks * 100f;
    }

    public AttackDirection GetPreferredAttack()
    {
        if (TotalAttacks == 0)
            return AttackDirection.Center;

        if (leftAttacks >= rightAttacks &&
            leftAttacks >= centerAttacks)
        {
            return AttackDirection.Left;
        }

        if (rightAttacks >= leftAttacks &&
            rightAttacks >= centerAttacks)
        {
            return AttackDirection.Right;
        }

        return AttackDirection.Center;
    }
}