using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DashAbility : MonoBehaviour
{
    [Header("Dash Settings")]
    public KeyCode dashKey = KeyCode.F;
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float cooldown = 3f;

    [Header("UI Reference")]
    public Image cooldownOverlay;

    [Header("Visuals")]
    public GameObject dashGhostPrefab;
    public float ghostSpawnRate = 0.05f;
    public Color ghostColor = new Color(0.5f, 0.5f, 1f, 0.5f); 

    private Rigidbody2D rb;
    private PlayerController playerController;
    private PlayerHealth playerHealth;
    private SpriteRenderer playerSR; 

    private bool isDashing = false;
    private float nextDashTime = 0f;

    [Header("Audio")] 
    public AudioClip dashSound;
    private AudioSource audioSource;
    [Range(0f, 1f)] public float dashVolume = 0.4f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerController = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();
        playerSR = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        HandleCooldownUI();

        if (Input.GetKeyDown(dashKey) && Time.time >= nextDashTime && !isDashing)
        {
            StartCoroutine(PerformDash());
        }
    }

    void HandleCooldownUI()
    {
        if (cooldownOverlay == null) return;

        if (Time.time < nextDashTime)
        {
            float timeRemaining = nextDashTime - Time.time;
            cooldownOverlay.fillAmount = timeRemaining / cooldown;
        }
        else
        {
            cooldownOverlay.fillAmount = 0f;
        }
    }

    IEnumerator PerformDash()
    {
        isDashing = true;
        nextDashTime = Time.time + cooldown;

        if (dashSound != null && audioSource != null)
        {
            audioSource.pitch = 1f;

            audioSource.PlayOneShot(dashSound, dashVolume);
        }

        Vector2 dashDir = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        if (dashDir == Vector2.zero) dashDir = playerController.GetLastMovement();

        playerController.enabled = false;
        if (playerHealth != null) playerHealth.SetInvincible(true);

        rb.linearVelocity = dashDir * dashSpeed; 

        StartCoroutine(SpawnGhosts());

        yield return new WaitForSeconds(dashDuration);

        rb.linearVelocity = Vector2.zero;
        playerController.enabled = true;
        if (playerHealth != null) playerHealth.SetInvincible(false);

        isDashing = false;
    }

    IEnumerator SpawnGhosts()
    {
        while (isDashing)
        {
            if (dashGhostPrefab != null && playerSR != null)
            {
                GameObject ghost = Instantiate(dashGhostPrefab, transform.position, transform.rotation);

                SpriteRenderer ghostSR = ghost.GetComponent<SpriteRenderer>();

                if (ghostSR != null)
                {
                    ghostSR.sprite = playerSR.sprite;

                    ghostSR.flipX = playerSR.flipX;
                    ghostSR.flipY = playerSR.flipY;

                    ghostSR.color = ghostColor;
                }

                Destroy(ghost, 0.5f);
            }
            yield return new WaitForSeconds(ghostSpawnRate);
        }
    }
}