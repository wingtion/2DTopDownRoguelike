using UnityEngine;

[CreateAssetMenu(fileName = "RarityLootTable", menuName = "Loot/Rarity Loot Table")]
public class RarityLootTable : ScriptableObject
{
    [System.Serializable]
    public class Entry { public UpgradeItem item; public int weight = 1; }

    public Entry[] entries;

    public UpgradeItem GetRandomItem()
    {
        int total = 0;
        foreach (var e in entries) if (e != null) total += e.weight;
        if (total == 0) return null;

        int roll = Random.Range(0, total);
        int cur = 0;
        foreach (var e in entries)
        {
            cur += e.weight;
            if (roll < cur) return e.item;
        }
        return null;
    }
}
