using UnityEngine;

public class SlamAttack : AttackPattern
{
    public float slamRadius = 4f;
    public float damage = 3f;

    public override void Execute()
    {
        StartCoroutine(DoSlam());
    }

    private System.Collections.IEnumerator DoSlam()
    {
        
        yield return new WaitForSeconds(telegraphDuration);

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= slamRadius)
        {
            PlayerHealth ph = player.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(damage);
        }

    }
}