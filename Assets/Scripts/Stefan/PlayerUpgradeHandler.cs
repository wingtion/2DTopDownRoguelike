using UnityEngine;
using System.Collections.Generic;

public enum StatType { Health, AttackDamage, AttackSpeed, AttackRange, CritChance, MovementSpeed, Size }

public class PlayerUpgradeHandler : MonoBehaviour
{
    private PlayerAttack playerAttack;
    private PlayerController playerController;
    private PlayerHealth playerHealth;

    private float sizeMultiplier = 1f;
    private List<GameObject> activeSlashEffects = new List<GameObject>();

    void Start()
    {
        playerAttack = GetComponent<PlayerAttack>();
        playerController = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();

        if (playerAttack == null) Debug.LogError("PlayerUpgradeHandler: PlayerAttack not found!");
        if (playerController == null) Debug.LogError("PlayerUpgradeHandler: PlayerController not found!");
        if (playerHealth == null) Debug.LogError("PlayerUpgradeHandler: PlayerHealth not found!");
    }

    void Update()
    {
        activeSlashEffects.RemoveAll(item => item == null);
    }

    public void ApplyStat(StatType stat, float amount)
    {
        Debug.Log($"=== APPLYING UPGRADE: {stat} +{amount} ===");

        switch (stat)
        {
            case StatType.Health:
                if (playerHealth != null)
                {
                    playerHealth.IncreaseMaxHealth(amount);
                    Debug.Log($"Max health increased by {amount}. New max: {playerHealth.maxHealth}");
                }
                break;

            case StatType.AttackDamage:
                if (playerAttack != null)
                {
                    float oldDamage = playerAttack.damage;
                    playerAttack.damage += amount;
                    Debug.Log($"Attack damage: {oldDamage} -> {playerAttack.damage}");
                }
                break;

            case StatType.AttackSpeed:
                if (playerAttack != null)
                {  
                    float oldCooldown = playerAttack.attackCooldown;
                    playerAttack.attackCooldown = Mathf.Max(0.1f, oldCooldown * (1f - (amount * 0.1f)));
                    Debug.Log($"Attack cooldown: {oldCooldown} -> {playerAttack.attackCooldown}");
                }
                break;

            case StatType.AttackRange:
                
                Debug.Log($"Attack range increased by {amount}");
                
                break;

            case StatType.CritChance:
                
                Debug.Log($"Crit chance increased by {amount}%");
                break;

            case StatType.MovementSpeed:
                if (playerController != null)
                {
                    float oldSpeed = playerController.moveSpeed;
                    playerController.moveSpeed += amount;
                    Debug.Log($"Movement speed: {oldSpeed} -> {playerController.moveSpeed}");
                }
                break;

            case StatType.Size:
                sizeMultiplier += amount * 0.1f;
                sizeMultiplier = Mathf.Max(0.5f, Mathf.Min(sizeMultiplier, 3f)); 

                UpdateAllSlashEffectsSize();

                Debug.Log($"Slash size multiplier: {sizeMultiplier}x");
                break;
        }

        Debug.Log($"=== UPGRADE APPLIED ===");
    }

    public void RegisterSlashEffect(GameObject slashEffect)
    {
        if (slashEffect != null)
        {
            activeSlashEffects.Add(slashEffect);

            SlashEffect effect = slashEffect.GetComponent<SlashEffect>();
            if (effect != null)
            {
                effect.SetSizeMultiplier(sizeMultiplier);
            }
        }
    }

    private void UpdateAllSlashEffectsSize()
    {
        foreach (GameObject slashEffect in activeSlashEffects)
        {
            if (slashEffect != null)
            {
                SlashEffect effect = slashEffect.GetComponent<SlashEffect>();
                if (effect != null)
                {
                    effect.SetSizeMultiplier(sizeMultiplier);
                }
            }
        }
    }

    public float GetSizeMultiplier()
    {
        return sizeMultiplier;
    }
}