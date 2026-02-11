using UnityEngine;

public class UpgradePickup2D : MonoBehaviour
{
    public StatType stat;
    public float amount;
    public Sprite icon;

    void Start()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && icon != null) sr.sprite = icon;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var handler = other.GetComponentInChildren<PlayerUpgradeHandler>();
        if (handler != null) handler.ApplyStat(stat, amount);
        Destroy(gameObject);
    }

    public static void SpawnUpgradePickup(StatType statType, float amountToGive, Sprite iconSprite, Vector3 pos)
    {
        GameObject go = new GameObject("UpgradePickup_" + statType);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = iconSprite;
        var col = go.AddComponent<BoxCollider2D>(); col.isTrigger = true;
        var rb = go.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic;
        var script = go.AddComponent<UpgradePickup2D>();
        script.stat = statType;
        script.amount = amountToGive;
        script.icon = iconSprite;
    }
}
