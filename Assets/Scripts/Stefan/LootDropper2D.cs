using UnityEngine;

[System.Serializable]
public class LootItemRef
{
    public GameObject prefab; 
    public int amount = 1;
}

public class LootDropper2D : MonoBehaviour
{
    [Header("Currency Prefabs - Use Dogan/Efe's Pickup prefabs")]
    public GameObject coinPrefab; 
    public GameObject xpPrefab;   

    [Header("Currency amounts (random)")]
    public int minCoins = 1;
    public int maxCoins = 3;
    public int minXP = 1;
    public int maxXP = 3;

    public RarityLootTable lootTable;

    [Header("Drop settings")]
    public Transform dropPoint;
    public float spread = 0.4f;

    public void DropAllLoot()
    {
        DropCoins();
        DropXP();
        DropTableItem();
    }

    void DropCoins()
    {
        int totalCoins = Random.Range(minCoins, maxCoins + 1);

        if (coinPrefab != null)
        {
            GameObject go = Instantiate(coinPrefab, GetDropPosition(), Quaternion.identity);
            Pickup pickup = go.GetComponent<Pickup>();
            if (pickup != null)
                pickup.Setup(0, totalCoins); 
            else
                Debug.LogWarning("Coin prefab doesn't have Pickup component!");
        }
    }

    void DropXP()
    {
        int amount = Random.Range(minXP, maxXP + 1);

        if (xpPrefab != null)
        {
            GameObject go = Instantiate(xpPrefab, GetDropPosition(), Quaternion.identity);
            Pickup pickup = go.GetComponent<Pickup>();
            if (pickup != null)
                pickup.Setup(amount, 0); 
            else
                Debug.LogWarning("XP prefab doesn't have Pickup component!");
        }
    }

    void DropTableItem()
    {
        if (lootTable == null) return;
        var item = lootTable.GetRandomItem(); 
        if (item == null) return;

        UpgradePickup2D.SpawnUpgradePickup(item.stat, item.baseAmount, item.icon, GetDropPosition());
    }

    Vector3 GetDropPosition()
    {
        Vector3 basePos = (dropPoint != null) ? dropPoint.position : transform.position;
        Vector2 offset = Random.insideUnitCircle * spread;
        return basePos + (Vector3)offset;
    }
}