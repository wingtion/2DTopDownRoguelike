using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    public float healAmount = 25f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.RestoreHealth(healAmount);
            Debug.Log($"Player healed for {healAmount}. Health: {playerHealth.currentHealth}");
            Destroy(gameObject);
        }
    }
}