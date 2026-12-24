using UnityEngine;

/// <summary>What the level's stat multiplier changes for this enemy (GDD 6b table).</summary>
public enum MultipliedStat { HP, HPAndFireRate, Amount, None }

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Game/Enemy Stats")]
public class EnemyStats : ScriptableObject
{
    [Header("Base")]
    public float maxHP = 3f;
    public float moveSpeed = 3f;
    public float contactDamage = 1f;

    [Header("Scaling")]
    public MultipliedStat multipliedStat = MultipliedStat.HP;
    [Tooltip("How many spawn for each 1 in a wave (Swarmer = 3).")]
    public int enemiesPerUnit = 1;

    [Header("Ranged Shooter only")]
    public float holdDistance = 7f;
    public float fireInterval = 5f;
    public float projectileSpeed = 6f;
    public float projectileDamage = 1f;

    [Header("Dasher only")]
    public float dashRange = 6f;
    public float dashWindup = 1f;
    public float dashSpeed = 16f;
    public float dashRecover = 0.8f;

    public float ScaledHP(float multiplier) =>
        multipliedStat == MultipliedStat.HP || multipliedStat == MultipliedStat.HPAndFireRate
            ? maxHP * multiplier : maxHP;

    public float ScaledFireInterval(float multiplier) =>
        multipliedStat == MultipliedStat.HPAndFireRate ? fireInterval / multiplier : fireInterval;

    public int ScaledAmount(int units, float multiplier) =>
        multipliedStat == MultipliedStat.Amount
            ? Mathf.RoundToInt(units * enemiesPerUnit * multiplier)
            : units * enemiesPerUnit;
}
