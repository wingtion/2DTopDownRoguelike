using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeItem", menuName = "Loot/Upgrade Item")]
public class UpgradeItem : ScriptableObject
{
    public string itemName;
    public StatType stat;
    public float baseAmount = 1f; 
    public Sprite icon;
}
