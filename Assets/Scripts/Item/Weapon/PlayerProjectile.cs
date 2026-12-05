using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] LayerMask hitMask;
    [SerializeField] float radius = 0.2f;
    [SerializeField] float lifetime = 5f;
    [SerializeField] ParticleSystem particleSystem;

    Rigidbody rb;
    float damage;
    float stunTime;

    bool hasHit = false;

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

        if (Physics.SphereCast(rb.position, radius, velocity.normalized, out RaycastHit hit, distance, hitMask, QueryTriggerInteraction.Ignore))
            Hit(hit);
    }

    void Hit(RaycastHit hit)
    {
        if (hasHit) return;

        if (hit.collider.TryGetComponent(out EnemyAI enemy))
            enemy.TakeDamage(damage, stunTime, AttackDirection.None, hit.point);

        Destroy(gameObject, 3f);

        rb.isKinematic = true;
        if (particleSystem) particleSystem.Stop();
        foreach (MeshRenderer mr in GetComponentsInChildren<MeshRenderer>())
        {
            mr.enabled = false;
        }

        hasHit = true;
    }
}