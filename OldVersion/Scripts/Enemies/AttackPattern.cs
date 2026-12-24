using UnityEngine;


public abstract class AttackPattern : MonoBehaviour
{
    [Header("Timing")]
    public float telegraphDuration = 0.75f; 
    public float cooldownAfterUse = 2f;

    protected Boss boss;
    protected Transform player;

    public void Setup(Boss owningBoss, Transform playerTransform)
    {
        boss = owningBoss;
        player = playerTransform;
    }

    public abstract void Execute();
}
