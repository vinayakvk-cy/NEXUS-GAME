using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    [Header("Attack")]
    [SerializeField] private float attackDamage = 25f;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackCooldown = 0.5f;

    private float lastAttackTime;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            Attack(AttackDirection.Left);
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            Attack(AttackDirection.Right);
        }

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            Attack(AttackDirection.Center);
        }
    }

    private void Attack(AttackDirection direction)
    {
        if (Time.time - lastAttackTime < attackCooldown)
            return;

        lastAttackTime = Time.time;

        Debug.Log(
            $"PLAYER ATTACK: {direction}"
        );

        GameplayEventSystem.RecordAttack(direction);

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            attackRange
        );

        foreach (Collider hit in hits)
        {
            EnemyHealth enemyHealth =
                hit.GetComponent<EnemyHealth>();

            if (enemyHealth == null)
                continue;

            AdaptiveEnemy adaptiveEnemy =
                hit.GetComponent<AdaptiveEnemy>();

            if (adaptiveEnemy != null)
            {
                if (adaptiveEnemy.ShouldBlock(direction))
                {
                    Debug.Log(
                        $"🛡 ENEMY BLOCKED: {direction}"
                    );

                    continue;
                }
            }

            enemyHealth.TakeDamage(attackDamage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}