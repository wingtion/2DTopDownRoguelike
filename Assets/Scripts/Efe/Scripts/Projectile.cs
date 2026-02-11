using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector3 direction;
    private float speed;
    private float damage;
    private GameObject owner;
    private bool isLaunched = false;

    public float lifetime = 5f;
    private Rigidbody2D rb2d;
    private Rigidbody rb3d;

    void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        if (rb2d != null)
        {
            rb2d.gravityScale = 0f;
            rb2d.linearVelocity = Vector2.zero;
        }
        rb3d = GetComponent<Rigidbody>();
        if (rb3d != null)
        {
            rb3d.useGravity = false;
            rb3d.linearVelocity = Vector3.zero;
        }
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector3 dir, float spd, float dmg, GameObject own)
    {
        direction = dir.normalized;
        speed = spd;
        damage = dmg;
        owner = own;
        isLaunched = true;

        if (direction != Vector3.zero)
        {
            transform.up = direction;
        }
    }

    void Update()
    {
        if (!isLaunched) return;

        transform.position += direction * speed * Time.deltaTime;

        if (rb2d != null) rb2d.linearVelocity = Vector2.zero;
        if (rb3d != null) rb3d.linearVelocity = Vector3.zero;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == owner) return;

        if (other.CompareTag("Ground")) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log($"[ENEMY PROJECTILE] Hit player for {damage} damage");
            }
            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}