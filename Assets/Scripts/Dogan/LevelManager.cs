using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("XP/Level Settings")]
    public int currentXP = 0;
    public int currentLevel = 1;
    public int xpToNextLevel = 100;
    public float xpMultiplierPerLevel = 1.5f;

    [Header("UI")]
    public Slider levelSlider; 
    public TMP_Text levelText; 
    public string levelTextFormat = "Lvl {0}"; 

    [Header("Upgrade UI")]
    public GameObject upgradeScreen;
    public Transform upgradeOptionsContainer;
    public GameObject upgradeOptionPrefab;

    [Header("Available Upgrades")]
    public UpgradeItem[] allUpgrades;

    private PlayerStats playerStats;
    private PlayerUpgradeHandler upgradeHandler;
    private int pendingLevelUps = 0; 
    private bool isShowingUpgrade = false;

    [Header("Audio")] 
    public AudioClip levelUpSound;
    [Range(0f, 1f)] public float levelUpVolume = 0.8f;
    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        playerStats = FindObjectOfType<PlayerStats>();
        upgradeHandler = FindObjectOfType<PlayerUpgradeHandler>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        if (upgradeScreen != null)
            upgradeScreen.SetActive(false);

        InitializeLevelSlider();
    }

    void InitializeLevelSlider()
    {
        if (levelSlider != null)
        {
            levelSlider.minValue = 0;
            levelSlider.maxValue = xpToNextLevel;
            levelSlider.value = currentXP;
        }

        UpdateUI();
    }

    public void AddXP(int amount)
    {
        if (playerStats != null)
        {
            playerStats.AddXP(amount);
        }

        currentXP += amount;
        UpdateUI();

        int newPendingLevels = CalculatePendingLevelUps();

        if (newPendingLevels > 0)
        {
            pendingLevelUps = newPendingLevels;

            if (!isShowingUpgrade)
            {
                ProcessNextLevelUp();
            }
        }
    }

    int CalculatePendingLevelUps()
    {
        int tempXP = currentXP;
        int tempLevel = currentLevel;
        int tempXPToNext = xpToNextLevel;
        int levelsGained = 0;

        while (tempXP >= tempXPToNext)
        {
            tempXP -= tempXPToNext;
            tempLevel++;
            tempXPToNext = Mathf.RoundToInt(tempXPToNext * xpMultiplierPerLevel);
            levelsGained++;
        }

        return levelsGained;
    }

    void ProcessNextLevelUp()
    {
        if (pendingLevelUps <= 0) return;

        if (levelUpSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(levelUpSound, levelUpVolume);
        }

        isShowingUpgrade = true;

        currentLevel++;
        currentXP -= xpToNextLevel;
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * xpMultiplierPerLevel);
        pendingLevelUps--;

        Debug.Log($"LEVEL UP! Now level {currentLevel}. {pendingLevelUps} more pending.");

        ShowUpgradeOptions();
        UpdateUI();
    }

    void ShowUpgradeOptions()
    {
        if (upgradeScreen == null || upgradeOptionPrefab == null) return;

        foreach (Transform child in upgradeOptionsContainer)
            Destroy(child.gameObject);

        List<UpgradeItem> selectedUpgrades = new List<UpgradeItem>();
        List<UpgradeItem> availableUpgrades = new List<UpgradeItem>(allUpgrades);

        for (int i = 0; i < 3 && availableUpgrades.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableUpgrades.Count);
            selectedUpgrades.Add(availableUpgrades[randomIndex]);
            availableUpgrades.RemoveAt(randomIndex);
        }

        foreach (var upgrade in selectedUpgrades)
        {
            GameObject optionUI = Instantiate(upgradeOptionPrefab, upgradeOptionsContainer);
            UpgradeOptionUI uiScript = optionUI.GetComponent<UpgradeOptionUI>();

            if (uiScript != null)
            {
                uiScript.Setup(upgrade, () =>
                {
                    ApplyUpgrade(upgrade);
                    upgradeScreen.SetActive(false);

                    if (pendingLevelUps > 0)
                    {
                        ProcessNextLevelUp(); 
                    }
                    else
                    {
                        Time.timeScale = 1f; 
                        isShowingUpgrade = false;
                    }
                });
            }
        }

        upgradeScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    void ApplyUpgrade(UpgradeItem upgrade)
    {
        if (upgradeHandler != null)
        {
            upgradeHandler.ApplyStat(upgrade.stat, upgrade.baseAmount);
            Debug.Log($"Applied upgrade: {upgrade.itemName} (+{upgrade.baseAmount} {upgrade.stat})");
        }

        FindObjectOfType<PlayerStatsUI>()?.UpdateStats();
    }


    void UpdateUI()
    {
        if (levelSlider != null)
        {
            levelSlider.maxValue = xpToNextLevel;
            levelSlider.value = currentXP;
        }

        if (levelText != null)
        {
            levelText.text = string.Format(levelTextFormat, currentLevel);
        }
    }

    public bool IsUpgradeScreenOpen
    {
        get { return isShowingUpgrade; }
    }

    public float GetXPPercentage()
    {
        if (xpToNextLevel <= 0) return 0f;
        return Mathf.Clamp01((float)currentXP / xpToNextLevel);
    }

    public string GetXPProgressText()
    {
        return $"{currentXP}/{xpToNextLevel}";
    }

    [ContextMenu("Reset Level")]
    public void ResetLevel()
    {
        currentLevel = 1;
        currentXP = 0;
        xpToNextLevel = 100;
        UpdateUI();
        Debug.Log("Level reset to 1");
    }
}