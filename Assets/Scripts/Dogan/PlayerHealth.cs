using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance; 

    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI")]
    public Slider healthSlider;
    public TMP_Text healthText;
    public string healthTextFormat = "{0}/{1}";

    [Header("Damage Flash")]
    public Material flashMaterial;
    public float flashDuration = 0.35f;

    [Header("Audio")] 
    public AudioClip deathSound;
    [Range(0f, 1f)] public float deathVolume = 1f;
    private AudioSource audioSource;

    private SpriteRenderer spriteRenderer;
    private Material originalMaterial;
    private Coroutine flashRoutine;
    private bool isInvincible = false; 

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentHealth = maxHealth;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        UpdateHealthText();

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalMaterial = spriteRenderer.material;
        }
    }

    public void IncreaseMaxHealth(float amount)
    {
        float oldMax = maxHealth;
        maxHealth += amount;
        currentHealth += amount;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        UpdateHealthText();
    }

    public void SetInvincible(bool state)
    {
        isInvincible = state;
    }

    public void StartDamageFlash()
    {
        if (spriteRenderer == null || flashMaterial == null) return;
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(DamageFlashRoutine());
    }

    private IEnumerator DamageFlashRoutine()
    {
        spriteRenderer.material = flashMaterial;
        yield return new WaitForSeconds(flashDuration);
        if (spriteRenderer != null && originalMaterial != null)
        {
            spriteRenderer.material = originalMaterial;
        }
        flashRoutine = null;
    }

    public void TakeDamage(float amount)
    {
        if (isInvincible) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        StartDamageFlash();
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void RestoreHealth(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
    }

    public void UpdateHealthUI()
    {
        if (healthSlider != null) healthSlider.value = currentHealth;
        UpdateHealthText();
    }

    private void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = string.Format(healthTextFormat,
                Mathf.RoundToInt(currentHealth),
                Mathf.RoundToInt(maxHealth));
        }
    }

    public bool IsAlive()
    {
        return currentHealth > 0;
    }

    void Die()
    {
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound, deathVolume);
        }

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            if (spriteRenderer != null && originalMaterial != null)
            {
                spriteRenderer.material = originalMaterial;
            }
        }

        Time.timeScale = 0f;

        PlayerController playerController = GetComponent<PlayerController>();
        if (playerController != null) playerController.enabled = false;

        PlayerAttack playerAttack = GetComponent<PlayerAttack>();
        if (playerAttack != null) playerAttack.enabled = false;

        DashAbility dash = GetComponent<DashAbility>();
        if (dash != null) dash.enabled = false;

        ShurikenAbility shuriken = GetComponent<ShurikenAbility>();
        if (shuriken != null) shuriken.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.simulated = false;
    }
}