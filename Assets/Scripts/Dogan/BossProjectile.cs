using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    private Vector2 direction;
    private float speed;
    private int damage;
    private Rigidbody2D rb;
    private Animator animator;

    public void Setup(Vector2 dir, float spd, int dmg)
    {
        direction = dir;
        speed = spd;
        damage = dmg;
        Destroy(gameObject, 3f); 
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        if (rb != null)
        {
            rb.linearVelocity = direction * speed;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
            HandleImpact();
        }
        else if (other.CompareTag("Ground") || other.CompareTag("Untagged"))
        {
            HandleImpact();
        }
    }

    private void HandleImpact()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        if (animator != null)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetTrigger("Impact");
            Destroy(gameObject, 0.4f);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}