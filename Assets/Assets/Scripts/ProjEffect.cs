using UnityEngine;
using System.Collections;

public class ProjectileEffect : MonoBehaviour
{
    public enum EffectType { Knockback, Stun, ZeroGravity }
    public EffectType myEffect;

    void Start()
    {
        myEffect = (EffectType)Random.Range(0, 3);

        Renderer ren = GetComponent<Renderer>();
        if (myEffect == EffectType.Knockback) ren.material.color = Color.red;
        if (myEffect == EffectType.Stun) ren.material.color = Color.yellow;
        if (myEffect == EffectType.ZeroGravity) ren.material.color = Color.blue;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyAI enemy = collision.gameObject.GetComponent<EnemyAI>();
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();

            switch (myEffect)
            {
                case EffectType.Knockback:
                    enemyRb.AddForce(transform.forward * 50f, ForceMode.Impulse);
                    break;

                case EffectType.Stun:
                    StartCoroutine(StunRoutine(enemy));
                    break;

                case EffectType.ZeroGravity:
                    enemyRb.useGravity = false;
                    enemyRb.AddForce(Vector3.up * 5f, ForceMode.VelocityChange);
                    break;
            }
            Destroy(gameObject);
        }
    }

    IEnumerator StunRoutine(EnemyAI e)
    {
        e.isStunned = true;

        Collider enemyCol = e.GetComponent<Collider>();
        if (enemyCol != null)
        {
            enemyCol.enabled = false;
        }

        yield return new WaitForSeconds(3f);
        if (e != null)
        {
            Destroy(e.gameObject);
        }
    }
}