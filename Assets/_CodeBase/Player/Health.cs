using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    public int HealthPonits => currentHealth;
    public void Initialize()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        EventBus.Instance.OnHealthChanged?.Invoke(currentHealth);
        Debug.Log("HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Dead");
        EventBus.Instance.OnPlayerDied?.Invoke();
        Destroy(gameObject);
    }
}