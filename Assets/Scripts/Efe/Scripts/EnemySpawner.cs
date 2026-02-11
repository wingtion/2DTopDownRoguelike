using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [Tooltip("Different prefabs for each enemy type")]
    public GameObject slowEnemyPrefab;
    public GameObject fastEnemyPrefab;
    public GameObject tankEnemyPrefab;
    public GameObject rangedEnemyPrefab;

    [Header("Wave Settings")]
    [Tooltip("Starting number of enemies per wave")]
    public int startingWaveSize = 8;
    [Tooltip("How many enemies to add each wave")]
    public int waveSizeIncrease = 3;
    [Tooltip("Time between waves in seconds")]
    public float timeBetweenWaves = 3f;
    [Tooltip("Time between individual enemy spawns in seconds")]
    public float timeBetweenSpawns = 0.8f;

    [Header("Enemy Composition (%)")]
    [Tooltip("Percent chance for each enemy type - should add to 100%")]
    [Range(0, 100)] public float slowEnemyChance = 40f;
    [Range(0, 100)] public float fastEnemyChance = 30f;
    [Range(0, 100)] public float tankEnemyChance = 15f;
    [Range(0, 100)] public float rangedEnemyChance = 15f;

    [Header("Difficulty Scaling")]
    [Tooltip("Increase enemy health each wave by this percent")]
    public float healthIncreasePerWave = 8f;
    [Tooltip("Increase enemy damage each wave by this percent")]
    public float damageIncreasePerWave = 5f;
    [Tooltip("Maximum enemy health multiplier")]
    public float maxHealthMultiplier = 4f;
    [Tooltip("Maximum enemy damage multiplier")]
    public float maxDamageMultiplier = 3f;

    [Header("Maximum Enemies")]
    [Tooltip("Maximum total enemies allowed in the scene at once")]
    public int maxEnemiesAlive = 20;
    [Tooltip("Maximum enemies that can spawn in a single wave")]
    public int maxWaveSize = 50;

    [Header("Spawn Area")]
    public Vector2 minBounds = new Vector2(-15f, -10f);
    public Vector2 maxBounds = new Vector2(15f, 10f);

    [Header("Spawn Distance from Player")]
    public float minDistanceFromPlayer = 10f;
    public float maxDistanceFromPlayer = 20f;
    public float maxSpawnAttempts = 50f;

    [Header("UI References - TextMeshPro")]
    public TMP_Text waveText;
    public TMP_Text enemyCountText;
    public TMP_Text timerText;
    public TMP_Text totalKilledText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TMP_Text waveReachedText;      
    public TMP_Text timeSurvivedText;    
    public TMP_Text finalKillsText;      

    [Header("Debug Info")]
    [SerializeField] private int currentWave = 0;
    [SerializeField] private int enemiesAlive = 0;
    [SerializeField] private bool isSpawning = false;
    [SerializeField] private float waveTimer = 0f;
    [SerializeField] private int totalEnemiesKilled = 0;
    [SerializeField] private float gameStartTime; 

    private GameObject player;
    private PlayerHealth playerHealth;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool gameRunning = true;

    [Header("Boss Settings")]
    public GameObject bossPrefab;
    public int bossWaveInterval = 3; 
    private bool isBossWave = false; 
    public BossWarningUI bossWarningUI; 

    void Start()
    {
        gameStartTime = Time.time;

        float totalChance = slowEnemyChance + fastEnemyChance + tankEnemyChance + rangedEnemyChance;
        if (Mathf.Abs(totalChance - 100f) > 0.1f)
        {
            Debug.LogWarning($"Enemy spawn chances add up to {totalChance}% instead of 100%! Normalizing...");

            float factor = 100f / totalChance;
            slowEnemyChance *= factor;
            fastEnemyChance *= factor;
            tankEnemyChance *= factor;
            rangedEnemyChance *= factor;
        }

        player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Target");

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (waveReachedText != null) waveReachedText.gameObject.SetActive(false);
        if (timeSurvivedText != null) timeSurvivedText.gameObject.SetActive(false);
        if (finalKillsText != null) finalKillsText.gameObject.SetActive(false);
        
        StartCoroutine(StartNextWave());
    }

    void Update()
    {
        if (!gameRunning) return;

        if (!IsPlayerAlive())
        {
            GameOver();
            return;
        }

        activeEnemies.RemoveAll(enemy => enemy == null);
        enemiesAlive = activeEnemies.Count;

        if (!isSpawning && enemiesAlive == 0)
        {
            waveTimer += Time.deltaTime;

            if (waveTimer >= timeBetweenWaves)
            {
                StartCoroutine(StartNextWave());
                waveTimer = 0f;
            }
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (waveText != null)
            waveText.text = $"<b>Wave:</b> {currentWave}";

        if (enemyCountText != null)
            enemyCountText.text = $"<b>Enemies:</b> {enemiesAlive}/{maxEnemiesAlive}";

        if (totalKilledText != null)
            totalKilledText.text = $"<b>Killed:</b> {totalEnemiesKilled}";

        if (timerText != null)
        {
            if (!isSpawning && enemiesAlive == 0)
            {
                float timeLeft = Mathf.Max(0, timeBetweenWaves - waveTimer);

                timerText.text = $"<b>Wave In:</b> {Mathf.CeilToInt(timeLeft)}s";
            }
            else
            {
                timerText.text = "";
            }
        }
    }

    void GameOver()
    {
        gameRunning = false;
        Debug.Log("<color=red>GAME OVER - Player died!</color>");
        StopAllCoroutines();

        float timeSurvived = Time.time - gameStartTime;
        int minutes = Mathf.FloorToInt(timeSurvived / 60f);
        int seconds = Mathf.FloorToInt(timeSurvived % 60f);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (waveReachedText != null)
        {
            waveReachedText.gameObject.SetActive(true);
            waveReachedText.text = $"Wave Reached: <color=yellow>{currentWave}</color>";
        }

        if (timeSurvivedText != null)
        {
            timeSurvivedText.gameObject.SetActive(true);
            timeSurvivedText.text = $"Time Survived: <color=yellow>{minutes}:{seconds:D2}</color>";
        }

        if (finalKillsText != null)
        {
            finalKillsText.gameObject.SetActive(true);
            finalKillsText.text = $"Total Kills: <color=yellow>{totalEnemiesKilled}</color>";
        }

        
    }

    IEnumerator StartNextWave()
    {
        if (!gameRunning) yield break;

        isSpawning = true;
        currentWave++;

        isBossWave = (currentWave % bossWaveInterval == 0);

        if (isBossWave)
        {
            if (bossWarningUI != null)
            {
                bossWarningUI.ShowWarning("BOSS INCOMING!");
            }
        }

        int waveSize = Mathf.Min(startingWaveSize + (waveSizeIncrease * (currentWave - 1)), maxWaveSize);

        if (isBossWave && bossPrefab != null)
        {
            SpawnBoss();
        }

        int spawnedThisWave = 0;
        for (int i = 0; i < waveSize; i++)
        {
            if (!gameRunning || !IsPlayerAlive()) break;

            while (enemiesAlive >= maxEnemiesAlive && gameRunning)
            {
                yield return new WaitForSeconds(1f);
            }

            SpawnRandomEnemy(currentWave);
            spawnedThisWave++;

            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        isSpawning = false;
        Debug.Log($"Wave {currentWave} spawning complete.");
    }

    void SpawnBoss()
    {
        Vector3 spawnPos = GetRandomSpawnPosition();
        GameObject boss = Instantiate(bossPrefab, spawnPos, Quaternion.identity);
        boss.name = "BOSS";

        activeEnemies.Add(boss);
        Debug.Log("<color=red>BOSS SPAWNED!</color>");
    }


    void SpawnRandomEnemy(int waveNumber)
    {
        if (!gameRunning) return;

        EnemyType enemyType = GetRandomEnemyType();
        GameObject prefabToSpawn = GetPrefabForType(enemyType);

        if (prefabToSpawn == null)
        {
            Debug.LogWarning($"No prefab assigned for enemy type: {enemyType}");
            return;
        }

        Vector3 spawnPos = GetRandomSpawnPosition();
        GameObject enemy = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        enemy.name = $"Wave{currentWave}_{enemyType}_Enemy";
        enemy.tag = "Enemy";

        Enemy enemyScript = enemy.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.enemyType = enemyType;
            enemyScript.minBounds = minBounds;
            enemyScript.maxBounds = maxBounds;

            enemyScript.ApplyTypeStats();

            if (waveNumber > 1)
            {
                float healthMultiplier = Mathf.Min(
                    1f + (healthIncreasePerWave / 100f * (waveNumber - 1)),
                    maxHealthMultiplier
                );
                float damageMultiplier = Mathf.Min(
                    1f + (damageIncreasePerWave / 100f * (waveNumber - 1)),
                    maxDamageMultiplier
                );

                enemyScript.maxHealth *= healthMultiplier;
                enemyScript.damage *= damageMultiplier;
                enemyScript.currentHealth = enemyScript.maxHealth;

                Debug.Log($"Wave {waveNumber} {enemyType}: Health x{healthMultiplier:F1} ({enemyScript.maxHealth}), Damage x{damageMultiplier:F1} ({enemyScript.damage})");
            }
            else
            {
                enemyScript.currentHealth = enemyScript.maxHealth;
            }
        }

        activeEnemies.Add(enemy);
        Debug.Log($"Spawned {enemy.name} at position {spawnPos}");
    }

    // UPDATE THIS METHOD
    EnemyType GetRandomEnemyType()
    {
        if (isBossWave)
        {
            return EnemyType.Fast;
        }

        float randomValue = Random.Range(0f, 100f);
        float cumulative = 0f;

        cumulative += slowEnemyChance;
        if (randomValue < cumulative) return EnemyType.Slow;

        cumulative += fastEnemyChance;
        if (randomValue < cumulative) return EnemyType.Fast;

        cumulative += tankEnemyChance;
        if (randomValue < cumulative) return EnemyType.Tank;

        return EnemyType.Ranged;
    }

    GameObject GetPrefabForType(EnemyType type)
    {
        switch (type)
        {
            case EnemyType.Slow: return slowEnemyPrefab;
            case EnemyType.Fast: return fastEnemyPrefab;
            case EnemyType.Tank: return tankEnemyPrefab;
            case EnemyType.Ranged: return rangedEnemyPrefab;
            default: return null;
        }
    }

    Vector3 GetRandomSpawnPosition()
    {
        if (player == null)
        {
            Debug.LogError("Player not found!");
            return Vector3.zero;
        }

        Vector3 playerPos = player.transform.position;

        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float distance = Random.Range(minDistanceFromPlayer, maxDistanceFromPlayer);

            float x = playerPos.x + Mathf.Cos(angle) * distance;
            float y = playerPos.y + Mathf.Sin(angle) * distance;

            x = Mathf.Clamp(x, minBounds.x, maxBounds.x);
            y = Mathf.Clamp(y, minBounds.y, maxBounds.y);

            Vector3 candidate = new Vector3(x, y, 0f);

            if (x >= minBounds.x && x <= maxBounds.x && y >= minBounds.y && y <= maxBounds.y)
            {
                float actualDistance = Vector3.Distance(candidate, playerPos);

                if (actualDistance >= minDistanceFromPlayer * 0.5f)
                {
                    return candidate;
                }
            }
        }

        Vector3 fallbackPos = new Vector3(
            Random.Range(minBounds.x, maxBounds.x),
            Random.Range(minBounds.y, maxBounds.y),
            0f
        );

        float fallbackDistance = Vector3.Distance(fallbackPos, playerPos);
        if (fallbackDistance < minDistanceFromPlayer)
        {
            Vector3 direction = (fallbackPos - playerPos).normalized;
            fallbackPos = playerPos + direction * minDistanceFromPlayer;

            fallbackPos.x = Mathf.Clamp(fallbackPos.x, minBounds.x, maxBounds.x);
            fallbackPos.y = Mathf.Clamp(fallbackPos.y, minBounds.y, maxBounds.y);
        }

        return fallbackPos;
    }

    bool IsPlayerAlive()
    {
        if (player == null) return false;

        if (playerHealth != null)
        {
            return playerHealth.currentHealth > 0;
        }

        return true;
    }

    public void OnEnemyDeath(GameObject enemy)
    {
        totalEnemiesKilled++;
        activeEnemies.Remove(enemy);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Vector3 bottomLeft = new Vector3(minBounds.x, minBounds.y, 0f);
        Vector3 bottomRight = new Vector3(maxBounds.x, minBounds.y, 0f);
        Vector3 topRight = new Vector3(maxBounds.x, maxBounds.y, 0f);
        Vector3 topLeft = new Vector3(minBounds.x, maxBounds.y, 0f);

        Gizmos.DrawLine(bottomLeft, bottomRight);
        Gizmos.DrawLine(bottomRight, topRight);
        Gizmos.DrawLine(topRight, topLeft);
        Gizmos.DrawLine(topLeft, bottomLeft);
    }
}