using UnityEngine;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public int xp = 0;
    public int coins = 0;

    [Header("UI References")]
    public TMP_Text coinText;
    public string coinTextFormat = "{0}";

    void Start()
    {
        UpdateCoinUI();
    }

    public void AddXP(int amount)
    {
        xp += amount;
        Debug.Log("XP: " + xp);
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        Debug.Log("Coins: " + coins);
        UpdateCoinUI();
    }

    public bool SpendCoins(int amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            UpdateCoinUI();
            Debug.Log($"Spent {amount} coins. Remaining: {coins}");
            return true;
        }
        else
        {
            Debug.Log($"Not enough coins! Need {amount}, have {coins}");
            return false;
        }
    }

    public void SetCoins(int amount)
    {
        coins = amount;
        UpdateCoinUI();
    }

    void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = string.Format(coinTextFormat, coins);
        }
    }

    public void SetCoinTextFormat(string newFormat)
    {
        coinTextFormat = newFormat;
        UpdateCoinUI();
    }
}