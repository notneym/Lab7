using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            GameManager gameManager = FindFirstObjectByType<GameManager>();

            if (gameManager != null)
                gameManager.RegisterEnemyKill();

            Destroy(gameObject);
        }
    }
}