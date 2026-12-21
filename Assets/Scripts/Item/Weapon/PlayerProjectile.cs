using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] LayerMask hitMask;
    [SerializeField] float radius = 0.2f;
    [SerializeField] float lifetime = 5f;
    [SerializeField] ParticleSystem particleSystem;
    [SerializeField] bool destroyOnHit;

    Rigidbody rb;
    HashSet<EnemyAI> hitEnemies = new();
    float damage;
    float stunTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Init(float damage, float stunTime, Vector3 velocity)
    {
        this.damage = damage;
        this.stunTime = stunTime;

        rb.linearVelocity = velocity;
        Destroy(gameObject, lifetime);
    }

    void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;
        float distance = velocity.magnitude * Time.fixedDeltaTime;

        RaycastHit[] hits = Physics.SphereCastAll(rb.position, radius, velocity.normalized, distance, hitMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < hits.Length && enabled; i++)
            Hit(hits[i]);
    }

    void Hit(RaycastHit hit)
    {
        bool isEnemy = hit.collider.TryGetComponent(out EnemyAI enemy);

        if (isEnemy && hitEnemies.Add(enemy))
        {
            enemy.TakeDamage(damage, stunTime, AttackDirection.None, hit.point);
            HitmarkerUI.Instance.TriggerHitmarker();
        }

        if (!isEnemy || destroyOnHit)
            Stop();
    }

    void Stop()
    {
        enabled = false;
        rb.isKinematic = true;

        if (particleSystem) particleSystem.Stop();

        foreach (MeshRenderer mr in GetComponentsInChildren<MeshRenderer>())
            mr.enabled = false;

        Destroy(gameObject, 3f);
    }
}