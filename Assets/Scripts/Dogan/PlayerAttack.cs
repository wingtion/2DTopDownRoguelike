using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public GameObject slashPrefab;
    public Transform slashSpawnPoint;
    public float attackCooldown = 0.5f;
    public float damage = 20f;

    private float nextAttackTime = 0f;
    private Animator animator;
    private PlayerController controller;
    private PlayerUpgradeHandler upgradeHandler;

    [Header("Audio")] 
    public AudioClip attackSound;
    private AudioSource audioSource;
    [Range(0f, 1f)] public float attackVolume = 0.5f; 

    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<PlayerController>();
        upgradeHandler = GetComponent<PlayerUpgradeHandler>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        Vector2 attackDirection = GetMouseDirection();

        controller.SetAttacking(true); 

        animator.SetFloat("MoveX", attackDirection.x);
        animator.SetFloat("MoveY", attackDirection.y);
        animator.SetTrigger("Attack");

        if (attackSound != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);

            audioSource.PlayOneShot(attackSound, attackVolume);
        }

        Invoke(nameof(ResetAttack), 0.8f);
        AutoSlashCursor();
    }

    void ResetAttack()
    {
        controller.SetAttacking(false);
    }

    Vector2 GetMouseDirection()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector2 dir = (mouseWorldPos - transform.position);

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            return new Vector2(Mathf.Sign(dir.x), 0); 
        }
        else
        {
            return new Vector2(0, Mathf.Sign(dir.y)); 
        }
    }

    void AutoSlashCursor()
    {
        if (Camera.main == null || slashPrefab == null) return;

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector2 direction = (mouseWorldPos - slashSpawnPoint.position).normalized;

        GameObject slash = Instantiate(slashPrefab, slashSpawnPoint.position, Quaternion.identity);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        slash.transform.rotation = Quaternion.Euler(0, 0, angle);

        SlashEffect slashEffect = slash.GetComponent<SlashEffect>();
        if (slashEffect != null)
            slashEffect.damage = damage;

        if (upgradeHandler != null)
        {
            upgradeHandler.RegisterSlashEffect(slash);
        }
    }
}