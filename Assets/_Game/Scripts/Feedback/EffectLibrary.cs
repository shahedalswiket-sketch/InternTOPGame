using UnityEngine;

public class EffectLibrary : MonoBehaviour
{
    public static EffectLibrary Instance { get; private set; }

    public GameObject enemyDeath;
    public GameObject upgradePickup;

    private void Awake() => Instance = this;
}
