using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    public int CurrentHealth => currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;

        Debug.Log(
            $"PLAYER HEALTH: {currentHealth}/{maxHealth}"
        );
    }

    public void TakeDamage(int damage)
    {
        damage = Mathf.Max(damage, 0);

        currentHealth -= damage;

        currentHealth =
            Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log(
            $"PLAYER TOOK {damage} DAMAGE. " +
            $"Health: {currentHealth}/{maxHealth}"
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("PLAYER DEFEATED");
    }
}