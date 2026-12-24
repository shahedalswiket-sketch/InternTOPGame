using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Game/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Health (GDD 6a)")]
    public float maxHP = 10f;
    public float iFrameDuration = 0.5f;

    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("Pistol")]
    [Tooltip("Shots per second.")]
    public float fireRate = 3f;
    public float damage = 1f;
    public int bulletCount = 1;
    public float bulletSpeed = 16f;
    [Tooltip("Degrees between bullets when more than one is fired.")]
    public float spreadAngle = 8f;
}
