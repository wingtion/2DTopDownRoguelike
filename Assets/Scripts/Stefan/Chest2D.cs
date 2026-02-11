using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum ChestType { Heal, Upgrade }

[System.Serializable]
public class RaritySetting
{
    public Rarity rarity;
    public int costToOpen = 5;
    public float statMultiplier = 1f;
    public int healPotionCount = 1;
}


public class Chest2D : MonoBehaviour
{
    [Header("Chest identity")]
    public ChestType chestType = ChestType.Upgrade;
    public Rarity chestRarity = Rarity.Common;

    [Header("Rarity settings")]
    public RaritySetting[] raritySettings;

    [Header("UI References")]
    public GameObject openButtonPrefab;
    public Transform canvasTransform;
    public float infoDisplayTime = 2f;

    [Header("Prefabs & references")]
    public GameObject potionPrefab;
    public RarityLootTable lootTable;
    public Sprite openSprite;

    [Header("Audio")] 
    public AudioClip openSound;
    [Range(0f, 1f)] public float openVolume = 0.7f;
    private AudioSource audioSource;

    private bool opened = false;
    private SpriteRenderer sr;
    private GameObject openButtonInstance;
    private bool playerInTrigger = false;
    private PlayerStats playerStats;
    private Vector3 buttonOffset = new Vector3(0, 1.5f, 0);

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        audioSource = gameObject.AddComponent<AudioSource>();

        if (canvasTransform == null)
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
                canvasTransform = canvas.transform;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (opened || !other.CompareTag("Player")) return;

        if (LevelManager.Instance != null && LevelManager.Instance.IsUpgradeScreenOpen)
            return;

        playerInTrigger = true;
        playerStats = other.GetComponent<PlayerStats>();

        if (playerStats != null)
            CreateOpenButton();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInTrigger = false;
        playerStats = null;
        RemoveOpenButton();
    }

    void Update()
    {
        if (playerInTrigger && !opened && Input.GetKeyDown(KeyCode.E))
        {
            TryOpen();
        }

        if (LevelManager.Instance != null && LevelManager.Instance.IsUpgradeScreenOpen)
        {
            RemoveOpenButton();
            return;
        }

        if (playerInTrigger && openButtonInstance != null && !opened)
            UpdateButtonPosition();
    }

    void CreateOpenButton()
    {
        if (openButtonInstance != null || openButtonPrefab == null || canvasTransform == null)
            return;

        openButtonInstance = Instantiate(openButtonPrefab, canvasTransform);
        UpdateButtonPosition();

        Button button = openButtonInstance.GetComponentInChildren<Button>();
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(TryOpen);
        }

        TMP_Text coinText = openButtonInstance.GetComponentInChildren<TMP_Text>();
        var setting = GetSetting(chestRarity);

        if (coinText != null && setting != null)
        {
            coinText.text = setting.costToOpen.ToString();
        }
    }

    void UpdateButtonPosition()
    {
        if (Camera.main == null || openButtonInstance == null) return;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + buttonOffset);
        openButtonInstance.transform.position = screenPos;
    }

    void RemoveOpenButton()
    {
        if (openButtonInstance != null)
            Destroy(openButtonInstance);
    }

    public void TryOpen()
    {
        if (opened || playerStats == null) return;

        var setting = GetSetting(chestRarity);
        if (setting == null) return;

        if (!playerStats.SpendCoins(setting.costToOpen))
        {
            if (ChestUIManager.Instance != null)
            {
                ChestUIManager.Instance.Show($"Need {setting.costToOpen} coins!", Color.red, infoDisplayTime);
            }
            return;
        }

        opened = true;
        RemoveOpenButton();

        if (sr != null && openSprite != null)
            sr.sprite = openSprite;

        if (openSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(openSound, openVolume);
        }

        if (chestType == ChestType.Heal)
            OpenHealChest(setting);
        else
            OpenUpgradeChest(setting);

        float delay = (openSound != null) ? openSound.length : 0.5f;

        if (sr != null) sr.enabled = false;
        Destroy(gameObject, delay);
    }

    void OpenHealChest(RaritySetting setting)
    {
        Vector3 pos = transform.position + Vector3.up * 0.2f;

        for (int i = 0; i < setting.healPotionCount; i++)
        {
            Vector3 offset = Random.insideUnitCircle * 0.2f;
            Instantiate(potionPrefab, pos + offset, Quaternion.identity);
        }

        if (ChestUIManager.Instance != null)
        {
            ChestUIManager.Instance.Show($"Found {setting.healPotionCount} Health Potion!", Color.white, infoDisplayTime);
        }
    }

    void OpenUpgradeChest(RaritySetting setting)
    {
        if (lootTable == null) return;

        UpgradeItem item = lootTable.GetRandomItem();
        if (item == null) return;

        float finalAmount = item.baseAmount * setting.statMultiplier;

        PlayerUpgradeHandler handler = playerStats.GetComponent<PlayerUpgradeHandler>();
        if (handler != null)
            handler.ApplyStat(item.stat, finalAmount);

        FindObjectOfType<PlayerStatsUI>()?.UpdateStats();

        if (ChestUIManager.Instance != null)
        {
            ChestUIManager.Instance.Show($"{item.stat} +{finalAmount:F1}", GetRarityColor(chestRarity), infoDisplayTime);
        }
    }

    Color GetRarityColor(Rarity rarity)
    {
        return rarity switch
        {
            Rarity.Common => Color.white,
            Rarity.Rare => Color.green,
            Rarity.Epic => new Color(0.8f, 0.2f, 0.8f),
            Rarity.Legendary => new Color(1f, 0.8f, 0f),
            _ => Color.white
        };
    }

    RaritySetting GetSetting(Rarity r)
    {
        foreach (var s in raritySettings)
            if (s != null && s.rarity == r)
                return s;

        return null;
    }
}
