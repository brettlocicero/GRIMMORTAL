using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] LayerMask worldMask;
    [SerializeField] float lifetime = 5f;

    int damage;

    public void Init(int damage, Vector3 velocity)
    {
        this.damage = damage;

        GetComponent<Rigidbody>().linearVelocity = velocity;
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        bool hitPlayer = other.TryGetComponent(out PlayerState player);
        bool hitWorld = (worldMask.value & (1 << other.gameObject.layer)) != 0;

        if (hitPlayer)
            player.Damage(damage);

        if (hitPlayer || hitWorld)
            Destroy(gameObject);
    }
}