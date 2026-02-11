using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using TMPro;
public enum EnemyType { Slow, Fast, Tank, Ranged, Boss}
public enum AttackType { Melee, Ranged }

public class Enemy : MonoBehaviour
{
    [Header("Identity")]
    public EnemyType enemyType = EnemyType.Slow;
    public string targetTag = "Player";

    [Header("Stats (Auto-set by Enemy Type)")]
    [HideInInspector] public AttackType attackType = AttackType.Melee;
    [HideInInspector] public float maxHealth = 50f;
    [HideInInspector] public float moveSpeed = 3.5f;
    [HideInInspector] public float damage = 10f;
    [HideInInspector] public float attackRange = 1.5f;
    [HideInInspector] public float attackCooldown = 1.5f;

    [Header("Spawn")]
    public float minSpawnDistance = 8f;  
    public float maxSpawnDistance = 15f;  
    
    [Header("Boundaries")]
    public bool constrainToBounds = true;
    public Vector2 minBounds = new Vector2(-15f, -10f);
    public Vector2 maxBounds = new Vector2(15f, 10f);

    [Header("Ranged")]
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;
    public float projectileSpeed = 15f;
    
    [Header("Ranged Tactics")]
    [Tooltip("Preferred minimum distance to the target for ranged enemies.")]
    public float rangedPreferredMin = 6f;
    [Tooltip("Preferred maximum distance to the target for ranged enemies. They will approach until within this.")]
    public float rangedPreferredMax = 10f;
    [Tooltip("Sideways strafe speed when within preferred ranged distance.")]
    public float strafeSpeed = 1.5f;

    protected Transform target;
    protected NavMeshAgent agent;
    protected Rigidbody2D rb2d;
    protected float lastAttackTime;
    protected Vector2 facingDirection;
    protected SpriteRenderer spriteRenderer;
    public bool useFlipRotation = true;

    public float currentHealth;
    private EnemyType lastEnemyType;

    [Header("Rewards")]
    public GameObject xpPrefab;
    public GameObject coinPrefab;
    public int xpAmount = 10;
    public int coinAmount = 5;

    [Header("Damage Flash")]
    public Material flashMaterial; 
    public float flashDuration = 0.35f; 

    private Material originalMaterial;
    private Coroutine flashRoutine;

    [Header("Damage Pop Up")] 
    public GameObject damagePopUpPrefab;
    public Color damageTextColor = Color.white;

    [Header("Effects")]
    public GameObject deathEffectPrefab;

    [Header("Magnet Drop")]
    public GameObject magnetPrefab;
    [Range(0, 100)] public float magnetDropChance = 1f; 


    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rb2d = GetComponent<Rigidbody2D>();
  
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (agent != null)
        {
            agent.updateRotation = false;
            agent.updateUpAxis = false;
        }
        
        if (rb2d != null)
        {
            rb2d.bodyType = RigidbodyType2D.Kinematic; 
            rb2d.gravityScale = 0f; 
            
            rb2d.constraints = RigidbodyConstraints2D.FreezeRotation;

            if ((rb2d.constraints & RigidbodyConstraints2D.FreezePositionX) != 0 ||
                (rb2d.constraints & RigidbodyConstraints2D.FreezePositionY) != 0)
            {
                Debug.LogError($"Enemy {name} has position constraints! Removing them.");
                rb2d.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
            
            rb2d.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb2d.interpolation = RigidbodyInterpolation2D.Interpolate; 
            
            Debug.Log($"Enemy {name} Rigidbody2D configured: bodyType={rb2d.bodyType}, constraints={rb2d.constraints}");
        }
        
        ApplyTypeStats();
        lastEnemyType = enemyType;
    }

    protected virtual void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
            playerObj = GameObject.FindGameObjectWithTag("Target");

        if (playerObj != null)
            target = playerObj.transform;
        else
            Debug.LogError($"Enemy {name} cannot find player with 'Player' or 'Target' tag!");

        
        if (spriteRenderer != null)
        {
            originalMaterial = spriteRenderer.material;
        }

        currentHealth = maxHealth;
        Debug.Log($"[ENEMY START] {name}: Health initialized to {currentHealth}/{maxHealth}");

        if (target == null)
        {
            Debug.LogError($"Enemy {name} cannot find target with tag '{targetTag}'. Make sure the Player object has the correct tag.");

        }
        else if (target == transform)
        {
            Debug.LogError($"Enemy {name} found itself as target! This should not happen.");
            target = null;
        }
        else
        {
            Debug.Log($"Enemy {name} (type: {enemyType}) found target: {target.name} at position {target.position}");
        }
        
        currentHealth = maxHealth;
        
        Vector3 pos = transform.position;
        pos.z = 0f;
        
        if (constrainToBounds)
        {
            pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
            pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);
        }
        
        transform.position = pos;
        
        if (rb2d != null)
        {
            rb2d.position = pos;
        }
        
        Debug.Log($"Enemy {name} starting at position {pos}");
        
        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.isStopped = false;
        }
    }

    protected virtual void Update()
    {
        if (enemyType != lastEnemyType)
        {
            ApplyTypeStats();
            lastEnemyType = enemyType;
            if (agent != null) agent.speed = moveSpeed;
        }

        if (target == null) return;

        UpdateFacingDirection();

        if (transform.position.z != 0f)
        {
            Vector3 pos = transform.position;
            pos.z = 0f;
            transform.position = pos;
        }
        
        float dist = Vector3.Distance(transform.position, target.position);
        if (Time.time - lastAttackTime >= attackCooldown && dist <= attackRange)
        {
            lastAttackTime = Time.time;
            if (attackType == AttackType.Melee) StartCoroutine(MeleeAttack());
            else StartCoroutine(RangedAttack());
        }
        
        {
            Vector3 currentPos = transform.position;
            Vector3 toTarget = (target.position - currentPos);
            Vector3 direction;
            
            if (attackType == AttackType.Ranged)
            {
              
                if (dist > rangedPreferredMax)
                {
                    
                    direction = toTarget.normalized;
                }
                else if (dist < rangedPreferredMin)
                {
                    
                    direction = (-toTarget).normalized;
                }
                else
                {
                    
                    Vector3 perp = new Vector3(-toTarget.y, toTarget.x, 0f).normalized;
                    direction = perp * (strafeSpeed / Mathf.Max(moveSpeed, 0.0001f));
                }
            }
            else
            {
                
                direction = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : Vector3.zero;
            }
            Vector3 newPos = currentPos + direction * moveSpeed * Time.deltaTime;

            
            if (constrainToBounds)
            {
                newPos.x = Mathf.Clamp(newPos.x, minBounds.x, maxBounds.x);
                newPos.y = Mathf.Clamp(newPos.y, minBounds.y, maxBounds.y);
                
                
                if ((currentPos.x <= minBounds.x && direction.x < 0) || 
                    (currentPos.x >= maxBounds.x && direction.x > 0))
                {
                    newPos.x = currentPos.x;
                }
                if ((currentPos.y <= minBounds.y && direction.y < 0) || 
                    (currentPos.y >= maxBounds.y && direction.y > 0))
                {
                    newPos.y = currentPos.y;
                }
            }

            newPos.z = 0f;
            transform.position = newPos;
            
            
            if (rb2d != null)
            {
                rb2d.position = new Vector2(newPos.x, newPos.y);
            }

            Debug.DrawLine(transform.position, target.position, Color.red);
        }
    }
    
    
    void FixedUpdate() { }

    public void StartDamageFlash()
    {
        if (spriteRenderer == null || flashMaterial == null) return;

       
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

       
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

    protected virtual void UpdateFacingDirection()
    {
        if (target == null) return;

        Vector3 directionToPlayer = target.position - transform.position;
        facingDirection = directionToPlayer.normalized;

        if (useFlipRotation)
        {
            if (spriteRenderer != null)
            {
                if (directionToPlayer.x < 0)
                {
                    spriteRenderer.flipX = true;  
                }
                else if (directionToPlayer.x > 0)
                {
                    spriteRenderer.flipX = false; 
                }
            }
        }
        else
        {
            float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }

    void LateUpdate()
    {
        if (constrainToBounds)
        {
            Vector3 pos = transform.position;
            bool outOfBounds = false;
            
            if (pos.x < minBounds.x || pos.x > maxBounds.x)
            {
                pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
                outOfBounds = true;
            }
            if (pos.y < minBounds.y || pos.y > maxBounds.y)
            {
                pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);
                outOfBounds = true;
            }
            
            if (outOfBounds)
            {
                pos.z = 0f;
                transform.position = pos;
                
                Debug.LogWarning($"Enemy {name} exceeded bounds at frame {Time.frameCount}! Forced back to {pos}");
                
                if (rb2d != null)
                {
                    rb2d.position = new Vector2(pos.x, pos.y);
                    rb2d.linearVelocity = Vector2.zero; 
                }
            }
        }
    }

    public void ApplyTypeStats()
    {
        switch (enemyType)
        {
            case EnemyType.Slow:
                maxHealth = 60f; moveSpeed = 2.5f; damage = 7f; attackRange = 1.5f; attackCooldown = 1.2f; attackType = AttackType.Melee;
                break;
            case EnemyType.Fast:
                maxHealth = 35f; moveSpeed = 4.5f; damage = 5f; attackRange = 1.2f; attackCooldown = 0.8f; attackType = AttackType.Melee;
                break;
            case EnemyType.Tank:
                maxHealth = 100f; moveSpeed = 1.8f; damage = 18f; attackRange = 1.8f; attackCooldown = 1.8f; attackType = AttackType.Melee;
                break;
            case EnemyType.Ranged:
                maxHealth = 50f; moveSpeed = 3f; damage = 8f; attackRange = 12f; attackCooldown = 3f; attackType = AttackType.Ranged;
                break;

            case EnemyType.Boss:
                maxHealth = 1000f;
                moveSpeed = 1.5f;
                damage = 20f;
                attackRange = 0f;
                break;
        }
    }

    void SpawnFarFromTarget()
    {
        if (target == null) return;
        Vector3 spawnPos = transform.position;
        
        if (constrainToBounds && 
            transform.position.x >= minBounds.x && transform.position.x <= maxBounds.x &&
            transform.position.y >= minBounds.y && transform.position.y <= maxBounds.y)
        {
            spawnPos = transform.position;
            spawnPos.z = 0f;
            Debug.Log($"Enemy {name} keeping editor position at {spawnPos}");
            return;
        }
        
        for (int i = 0; i < 50; i++)
        {
            Vector2 dir2D = Random.insideUnitCircle.normalized;
            Vector3 candidate = target.position + (Vector3)(dir2D * Random.Range(minSpawnDistance, maxSpawnDistance));
            
            if (constrainToBounds)
            {
                candidate.x = Mathf.Clamp(candidate.x, minBounds.x, maxBounds.x);
                candidate.y = Mathf.Clamp(candidate.y, minBounds.y, maxBounds.y);
            }
            
            if (agent != null)
            {
                NavMeshHit hit;
                if (NavMesh.SamplePosition(candidate, out hit, 10f, NavMesh.AllAreas))
                {
                    spawnPos = hit.position; break;
                }
            }
            else
            {
                spawnPos = candidate; break;
            }
        }
        spawnPos.z = 0f; 
        transform.position = spawnPos;
        
        Debug.Log($"Enemy {name} spawned at {spawnPos}, distance from target: {Vector3.Distance(spawnPos, target.position):F1}");
    }

    IEnumerator MeleeAttack()
    {
        if (target == null) yield break;

        Debug.Log($"[MELEE ATTACK] {name} ({enemyType}) attempting to attack {target.name}");

        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            Debug.Log($"[MELEE ATTACK] {name} dealt {damage} damage to {target.name}");
            playerHealth.TakeDamage(damage);
        }
        else
        {
            IDamageable dmg = target.GetComponent<IDamageable>();
            if (dmg != null)
            {
                Debug.Log($"[MELEE ATTACK - IDamageable] {name} dealt {damage} damage to {target.name}");
                dmg.TakeDamage(damage);
            }
            else
            {
                Debug.LogError($"[MELEE ATTACK] {target.name} has no PlayerHealth or IDamageable component!");
            }
        }

        yield return null;
    }

    IEnumerator RangedAttack()
    {
        if (projectilePrefab == null || target == null) yield break;
        Vector3 spawnPos = projectileSpawnPoint != null ? projectileSpawnPoint.position : transform.position;
        GameObject p = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        Projectile proj = p.GetComponent<Projectile>();
        Vector3 shootDir = (target.position - spawnPos).normalized;
        if (proj != null) proj.Launch(shootDir, projectileSpeed, damage, gameObject);
        else
        {
            Rigidbody rb = p.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = shootDir * projectileSpeed;
            Rigidbody2D rb2 = p.GetComponent<Rigidbody2D>();
            if (rb2 != null) rb2.linearVelocity = shootDir * projectileSpeed;
        }
        yield return null;
    }

    public void TakeDamage(float amount)
    {
        Debug.Log($"[ENEMY {name}] TakeDamage called with amount: {amount}, currentHealth: {currentHealth}, maxHealth: {maxHealth}");

        if (amount == 0 && currentHealth <= 0)
        {
            currentHealth = maxHealth;
            Debug.Log($"[ENEMY {name}] Initialized health from 0 to {currentHealth}");
            return;
        }

        if (amount < 0)
        {
            currentHealth = maxHealth;
            Debug.Log($"[ENEMY {name}] Initialized health to {currentHealth} (negative amount)");
            return;
        }

        if (damagePopUpPrefab != null)
        {
            Vector3 spawnPosition = transform.position + new Vector3(0, 0.5f, 0);
            GameObject popUp = Instantiate(damagePopUpPrefab, spawnPosition, Quaternion.identity);

            DamagePopUp popUpScript = popUp.GetComponent<DamagePopUp>();
            if (popUpScript != null)
            {
                popUpScript.Setup(amount, damageTextColor);
            }
        }

        currentHealth -= amount;
        StartDamageFlash();

        if (currentHealth <= 0f)
        {
            Debug.Log($"[ENEMY {name}] Health <= 0, calling Die()");
            Die();
        }
    }

    void DropRewards()
    {
        if (magnetPrefab != null)
        {
            float roll = Random.Range(0f, 100f);
            if (roll <= magnetDropChance)
            {
                Instantiate(magnetPrefab, transform.position, Quaternion.identity);
            }
        }

        if (xpPrefab != null)
        {
            GameObject xpDrop = Instantiate(xpPrefab, transform.position + Vector3.left * 0.3f, Quaternion.identity);

            Pickup pickup = xpDrop.GetComponent<Pickup>();
            if (pickup != null)
            {
                pickup.Setup(xpAmount, 0);
            }
        }

        if (coinPrefab != null)
        {
            GameObject coinDrop = Instantiate(coinPrefab, transform.position + Vector3.right * 0.3f, Quaternion.identity);

            Pickup pickup = coinDrop.GetComponent<Pickup>();
            if (pickup != null)
            {
                pickup.Setup(0, coinAmount);
            }
        }
    }

    protected virtual void Die()
    {
        if (deathEffectPrefab != null)
        {
            Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
        }

        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.OnEnemyDeath(gameObject);
        }

        DropRewards();
        Destroy(gameObject);
    }

}
