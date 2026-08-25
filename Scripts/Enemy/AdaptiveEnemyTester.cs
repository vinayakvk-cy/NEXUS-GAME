using UnityEngine;
using UnityEngine.InputSystem;

public class AdaptiveEnemyTester : MonoBehaviour
{
    [SerializeField] private AdaptiveEnemy enemy;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // Press L to make the enemy learn.
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            enemy.LearnPlayer();
        }

        // Test LEFT defense.
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            enemy.TestDefense(
                AttackDirection.Left
            );
        }

        // Test RIGHT defense.
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            enemy.TestDefense(
                AttackDirection.Right
            );
        }

        // Test CENTER defense.
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            enemy.TestDefense(
                AttackDirection.Center
            );
        }
    }
}