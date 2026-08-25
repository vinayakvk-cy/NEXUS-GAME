using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 10;

    public void Attack(GameObject target)
    {
        Debug.Log("================================");
        Debug.Log("ENEMY COMBAT → Attack() received");

        // 1. Check target
        if (target == null)
        {
            Debug.LogError(
                "ENEMY ATTACK FAILED → Target is NULL"
            );
            return;
        }

        Debug.Log(
            "ENEMY TARGET FOUND → " + target.name
        );

        // 2. Show attack information
        Debug.Log(
            "ENEMY ATTACK → " +
            target.name +
            " | Damage = " +
            attackDamage
        );

        // 3. Find PlayerHealth directly on Player
        PlayerHealth playerHealth =
            target.GetComponent<PlayerHealth>();

        // 4. If not found, search parent
        if (playerHealth == null)
        {
            playerHealth =
                target.GetComponentInParent<PlayerHealth>();
        }

        // 5. Check PlayerHealth
        if (playerHealth == null)
        {
            Debug.LogError(
                "ENEMY ATTACK FAILED → " +
                target.name +
                " DOES NOT HAVE PlayerHealth"
            );

            Debug.LogError(
                "Add PlayerHealth component to the Player GameObject."
            );

            return;
        }

        Debug.Log(
            "PLAYER HEALTH FOUND → Applying " +
            attackDamage +
            " damage"
        );

        // 6. Apply damage
        playerHealth.TakeDamage(attackDamage);

        // 7. Confirm
        Debug.Log(
            "ENEMY DAMAGE APPLIED → " +
            attackDamage
        );

        Debug.Log("================================");
    }
}