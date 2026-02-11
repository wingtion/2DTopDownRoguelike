using UnityEngine;

[CreateAssetMenu(fileName = "NewBossData", menuName = "Boss Data")]
public class BossData : ScriptableObject
{
    [Header("Stats")]
    public float maxHealth = 1000f; 
    public float moveSpeed = 1.5f;

    [Header("Projectile Attack Settings")]
    public bool hasProjectileAttack = true;
    public GameObject projectilePrefab;
    public float projectileAttackRate = 2f;
    public float projectileSpeed = 8f;
    public int projectileDamage = 20;

    [Header("Attack Pattern Settings")]
    public AttackPattern[] possiblePatterns = { AttackPattern.Burst, AttackPattern.Spread };
    public float patternChangeInterval = 5f;
    public int minBurstCount = 3;
    public int maxBurstCount = 5;
    public float minBurstDelay = 0.1f;
    public float maxBurstDelay = 0.2f;

    [Header("Audio Settings")]
    public AudioClip attackWarningSound;
    public float warningSoundVolume = 0.7f;

    public enum AttackPattern { Burst, Spread }
}