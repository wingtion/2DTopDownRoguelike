using UnityEngine;

public class Pickup : MonoBehaviour
{
    private int xp;
    private int coins;

    private bool isMagnetized = false;
    private Transform playerTarget;
    private float magnetSpeed = 12f; 

    public void Setup(int xpAmount, int coinAmount)
    {
        xp = xpAmount;
        coins = coinAmount;
    }

    public void ActivateMagnet(Transform target)
    {
        isMagnetized = true;
        playerTarget = target;
    }

    void Update()
    {
        if (isMagnetized && playerTarget != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, playerTarget.position, magnetSpeed * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerStats stats = other.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.AddXP(xp);
                stats.AddCoins(coins);
            }

            if (LevelManager.Instance != null && xp > 0)
            {
                LevelManager.Instance.AddXP(xp);
            }

            Destroy(gameObject);
        }
    }
}