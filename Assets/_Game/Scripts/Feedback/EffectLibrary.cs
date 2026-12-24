using UnityEngine;

/// <summary>Particle effects that do not belong to one specific prefab.</summary>
public class EffectLibrary : MonoBehaviour
{
    public static EffectLibrary Instance { get; private set; }

    public GameObject enemyDeath;
    public GameObject upgradePickup;

    private void Awake() => Instance = this;
}
