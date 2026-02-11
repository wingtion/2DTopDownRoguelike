using UnityEngine;
using UnityEngine.UI; 

public class ShurikenAbility : MonoBehaviour
{
    [Header("Ability Settings")]
    public GameObject shurikenPrefab;
    public KeyCode activationKey = KeyCode.E;

    [Header("Stats")]
    public float damage = 20f;
    public float flySpeed = 12f;
    public float maxDistance = 7f;
    public float cooldown = 5f;

    [Header("Spread Settings")]
    [Range(0, 360)] public float spreadAngle = 45f;

    [Header("UI Reference")]
    public Image cooldownOverlay; 

    private float nextFireTime = 0f;

    void Update()
    {
        HandleCooldownUI();

        if (Input.GetKeyDown(activationKey) && Time.time >= nextFireTime)
        {
            SpawnShurikens();
        }
    }

    void HandleCooldownUI()
    {
        if (cooldownOverlay == null) return;

        if (Time.time < nextFireTime)
        {
            float timeRemaining = nextFireTime - Time.time;

            float percentage = timeRemaining / cooldown;

            cooldownOverlay.fillAmount = percentage;
        }
        else
        {
            cooldownOverlay.fillAmount = 0f;
        }
    }

    void SpawnShurikens()
    {
        if (shurikenPrefab == null) return;

        nextFireTime = Time.time + cooldown;

        if (cooldownOverlay != null) cooldownOverlay.fillAmount = 1f;

        int shurikenCount = 5;
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 baseDir = (mousePos - (Vector2)transform.position).normalized;
        float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;

        float startAngle = baseAngle - (spreadAngle / 2f);
        float angleStep = spreadAngle / (shurikenCount - 1);

        for (int i = 0; i < shurikenCount; i++)
        {
            float currentAngle = startAngle + (angleStep * i);
            Vector3 spawnDir = new Vector3(Mathf.Cos(currentAngle * Mathf.Deg2Rad), Mathf.Sin(currentAngle * Mathf.Deg2Rad), 0);

            GameObject shuriken = Instantiate(shurikenPrefab, transform.position, Quaternion.identity);
            ReturningShuriken script = shuriken.GetComponent<ReturningShuriken>();

            if (script != null)
            {
                script.Setup(spawnDir, damage, flySpeed, maxDistance, transform);
            }
        }
    }
}