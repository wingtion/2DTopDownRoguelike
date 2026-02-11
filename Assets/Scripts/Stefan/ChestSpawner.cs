using UnityEngine;

public class ChestSpawner : MonoBehaviour
{
    [Header("Chest Prefabs")]
    public GameObject commonChest;
    public GameObject rareChest;
    public GameObject epicChest;
    public GameObject legendaryChest;

    [Header("Spawn Settings")]
    public float spawnInterval = 10f;
    public float spawnRadius = 5f;
    public Transform player;

    [Header("Spawn Chances (%)")]
    [Range(0, 100)] public float commonChance = 50f;
    [Range(0, 100)] public float rareChance = 33f;
    [Range(0, 100)] public float epicChance = 12f;
    [Range(0, 100)] public float legendaryChance = 5f;

    [Header("Boundaries")]
    public bool useBoundaries = true;
    public Vector2 minBounds = new Vector2(-15f, -10f);
    public Vector2 maxBounds = new Vector2(15f, 10f);

    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        InvokeRepeating(nameof(SpawnChest), spawnInterval, spawnInterval);
    }

    void SpawnChest()
    {
        if (player == null) return;

        Vector2 spawnPos = (Vector2)player.position + Random.insideUnitCircle * spawnRadius;

        if (useBoundaries)
        {
            spawnPos.x = Mathf.Clamp(spawnPos.x, minBounds.x, maxBounds.x);
            spawnPos.y = Mathf.Clamp(spawnPos.y, minBounds.y, maxBounds.y);
        }

        GameObject chestToSpawn = GetChestByRarity();
        if (chestToSpawn != null)
            Instantiate(chestToSpawn, spawnPos, Quaternion.identity);
    }

    GameObject GetChestByRarity()
    {
        float roll = Random.Range(0f, 100f);

        if (roll < commonChance) return commonChest;
        else if (roll < commonChance + rareChance) return rareChest;
        else if (roll < commonChance + rareChance + epicChance) return epicChest;
        else return legendaryChest;
    }
}