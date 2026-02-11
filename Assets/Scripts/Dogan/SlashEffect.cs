using UnityEngine;

public class SlashEffect : MonoBehaviour
{
    public float damage = 20f;
    public float lifetime = 0.3f;
    public float speed = 10f;

    [Header("Size Settings")]
    public float baseScale = 1f; 
    public float sizeMultiplier = 1f; 

    private Vector2 direction;

    private void Start()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0;
        direction = (mouseWorldPos - transform.position).normalized;

        ApplySizeScaling();

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"[SLASH] Hit: {collision.name}, Tag: {collision.tag}");

        Enemy enemy = collision.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            Debug.Log($"[SLASH HIT] Enemy {enemy.name} with {damage} damage");
            enemy.TakeDamage(damage);
            return;
        }
    }

    private void ApplySizeScaling()
    {
        PlayerUpgradeHandler upgradeHandler = FindObjectOfType<PlayerUpgradeHandler>();
        if (upgradeHandler != null)
        {
            sizeMultiplier = upgradeHandler.GetSizeMultiplier();
        }

        transform.localScale = Vector3.one * baseScale * sizeMultiplier;
    }

    public void SetSizeMultiplier(float multiplier)
    {
        sizeMultiplier = multiplier;
        transform.localScale = Vector3.one * baseScale * sizeMultiplier;
    }
}