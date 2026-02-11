using UnityEngine;
using TMPro;

public class PlayerStatsUI : MonoBehaviour
{
    [Header("Text References")]
    public TMP_Text movementSpeedText;
    public TMP_Text attackSpeedText;
    public TMP_Text attackDamageText;
    public TMP_Text sizeText;

    private PlayerController playerController;
    private PlayerAttack playerAttack;
    private PlayerUpgradeHandler upgradeHandler;

    void Start()
    {
        playerController = FindObjectOfType<PlayerController>();
        playerAttack = FindObjectOfType<PlayerAttack>();
        upgradeHandler = FindObjectOfType<PlayerUpgradeHandler>();

        UpdateStats();
    }

    public void UpdateStats()
    {
        if (playerController != null)
        {
            movementSpeedText.text = $"Move Speed: {playerController.moveSpeed:F1}";
        }

        if (playerAttack != null)
        {
            attackDamageText.text = $"Attack Damage: {playerAttack.damage:F1}";
            attackSpeedText.text = $"Attack Speed: {GetAttackSpeed():F2}";
        }

        if (upgradeHandler != null)
        {
            sizeText.text = $"Size: {upgradeHandler.GetSizeMultiplier():F2}x";
        }
    }

    float GetAttackSpeed()
    {
        if (playerAttack.attackCooldown <= 0f)
            return 0f;

        return 1f / playerAttack.attackCooldown;
    }
}
