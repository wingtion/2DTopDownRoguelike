using UnityEngine;
using System.Collections;

public class BossController : Enemy
{
    [Header("Boss Specifics")]
    public BossData bossData; 

    private float nextProjectileAttackTime;
    private float nextPatternChangeTime;
    private BossData.AttackPattern currentPattern;
    private AudioSource audioSource;
    private Color bossOriginalColor;

    [Header("Sprite Settings")]
    public bool spriteFacesRight = true; 
    new void Start()
    {
        base.Start(); 

        if (bossData != null)
        {
            Initialize(bossData);
        }
        else
        {
            Debug.LogError("BossController: Missing BossData assignment!");
        }
    }

    public void Initialize(BossData data)
    {
        bossData = data;

        this.maxHealth = bossData.maxHealth;
        this.currentHealth = this.maxHealth;
        this.moveSpeed = bossData.moveSpeed;
        this.enemyType = EnemyType.Boss; 

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        nextProjectileAttackTime = Time.time + bossData.projectileAttackRate;
        nextPatternChangeTime = Time.time + bossData.patternChangeInterval;

        bossOriginalColor = spriteRenderer.color;
        SelectRandomPattern();

    }

    new void Update()
    {
        base.Update();

        if (target == null) return;

        if (bossData.hasProjectileAttack)
        {
            if (Time.time >= nextPatternChangeTime)
            {
                SelectRandomPattern();
                nextPatternChangeTime = Time.time + bossData.patternChangeInterval;
            }

            if (Time.time >= nextProjectileAttackTime)
            {
                TryProjectileAttack();
                nextProjectileAttackTime = Time.time + bossData.projectileAttackRate;
            }
        }
    }
    protected override void Die()
    {
        Debug.Log("BOSS DEFEATED!");

        base.Die();
    }

    protected override void UpdateFacingDirection()
    {
        if (target == null) return;

        float playerDirectionX = target.position.x - transform.position.x;

        if (Mathf.Abs(playerDirectionX) > 0.1f)
        {
            Vector3 newScale = transform.localScale;

            if (playerDirectionX > 0) 
            {
                newScale.x = spriteFacesRight ? Mathf.Abs(newScale.x) : -Mathf.Abs(newScale.x);
            }
            else 
            {
                newScale.x = spriteFacesRight ? -Mathf.Abs(newScale.x) : Mathf.Abs(newScale.x);
            }

            transform.localScale = newScale;
        }
    }

    void SelectRandomPattern()
    {
        if (bossData.possiblePatterns.Length > 0)
        {
            int randomIndex = Random.Range(0, bossData.possiblePatterns.Length);
            currentPattern = bossData.possiblePatterns[randomIndex];
            StartCoroutine(FlashColor(Color.yellow)); 
        }
    }

    public void TryProjectileAttack()
    {
        if (target == null) return;
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        if (bossData.attackWarningSound != null)
            audioSource.PlayOneShot(bossData.attackWarningSound, bossData.warningSoundVolume);

        yield return StartCoroutine(FlashColor(Color.red));

        FireProjectile();
    }

    IEnumerator FlashColor(Color color)
    {
        for (int i = 0; i < 2; i++)
        {
            spriteRenderer.color = color;
            yield return new WaitForSeconds(0.15f);
            spriteRenderer.color = bossOriginalColor;
            yield return new WaitForSeconds(0.15f);
        }
    }

    void FireProjectile()
    {
        switch (currentPattern)
        {
            case BossData.AttackPattern.Burst:
                StartCoroutine(FireBurst());
                break;
            case BossData.AttackPattern.Spread:
                FireSpread();
                break;
        }
    }

    IEnumerator FireBurst()
    {
        int burstCount = Random.Range(bossData.minBurstCount, bossData.maxBurstCount + 1);
        float burstDelay = Random.Range(bossData.minBurstDelay, bossData.maxBurstDelay);

        for (int i = 0; i < burstCount; i++)
        {
            if (target != null) FireSingleProjectile();
            yield return new WaitForSeconds(burstDelay);
        }
    }

    void FireSpread()
    {
        if (target == null) return;

        Vector2 baseDirection = (target.position - transform.position).normalized;
        int spreadCount = 5;
        float spreadAngle = 45f;

        for (int i = 0; i < spreadCount; i++)
        {
            float angleOffset = -spreadAngle / 2 + (spreadAngle / (spreadCount - 1)) * i;
            Vector2 dir = Quaternion.Euler(0, 0, angleOffset) * baseDirection;
            CreateProjectile(dir);
        }
    }

    void FireSingleProjectile()
    {
        if (target == null) return;
        Vector2 dir = (target.position - transform.position).normalized;
        CreateProjectile(dir);
    }

    void CreateProjectile(Vector2 direction)
    {
        Vector2 spawnPos = (Vector2)transform.position + (direction * 0.5f);
        GameObject projectile = Instantiate(bossData.projectilePrefab, spawnPos, Quaternion.identity);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        BossProjectile projScript = projectile.GetComponent<BossProjectile>();
        if (projScript != null)
        {
            projScript.Setup(direction, bossData.projectileSpeed, bossData.projectileDamage);
        }
    }
}