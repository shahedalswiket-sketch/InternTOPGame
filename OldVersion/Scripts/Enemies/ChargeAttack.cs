using UnityEngine;

public class ChargeAttack : AttackPattern
{
    public float chargeSpeed = 12f;
    public float chargeDuration = 0.6f;
    public float damage = 2f;

    public override void Execute()
    {
        StartCoroutine(DoCharge());
    }

    private System.Collections.IEnumerator DoCharge()
    {
      
        yield return new WaitForSeconds(telegraphDuration);

        Vector3 dir = (player.position - transform.position);
        dir.y = 0f;
        dir = dir.normalized;

        Rigidbody rb = boss.GetComponent<Rigidbody>();
        float timer = chargeDuration;

        while (timer > 0f)
        {
            Vector3 vel = rb.linearVelocity;
            vel.x = dir.x * chargeSpeed;
            vel.z = dir.z * chargeSpeed;
            rb.linearVelocity = vel;

            timer -= Time.deltaTime;
            yield return null;
        }

        Vector3 stopVel = rb.linearVelocity;
        stopVel.x = 0f; stopVel.z = 0f;
        rb.linearVelocity = stopVel;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth ph = collision.gameObject.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(damage);
        }
    }
}