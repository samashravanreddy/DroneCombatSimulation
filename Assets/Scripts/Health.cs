using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    [Header("Optional UI")]
    public HealthBar healthBar; // assign only if this object has a health bar

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log(gameObject.name + " took damage, health = " + currentHealth);

        if (healthBar != null)
        {
            healthBar.SetHealth(currentHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
{
    Debug.Log(gameObject.name + " destroyed!");

    if (CompareTag("Drone"))
    {
        // If drone destroyed → game over
        FindObjectOfType<GameManager>().GameOver();
    }
    else if (CompareTag("Enemy"))
    {
        // If enemy destroyed, check if all enemies are gone
        if (GameObject.FindGameObjectsWithTag("Enemy").Length <= 1)
        {
            FindObjectOfType<GameManager>().WinGame();
        }
    }

    Destroy(gameObject);
}

}
