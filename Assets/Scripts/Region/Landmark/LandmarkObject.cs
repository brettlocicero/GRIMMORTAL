using System.Collections;
using UnityEngine;

public class LandmarkObject : MonoBehaviour
{
    [Header("Enemies")]
    [SerializeField] EnemyAI[] enemyPrefabs;
    [SerializeField] int enemyCount = 5;

    [Header("Spawning")]
    [SerializeField] float spawnRadius = 20f;
    [SerializeField] float spawnDelay = 0.5f;
    [SerializeField] LayerMask groundMask;

    bool triggered;

    void OnTriggerEnter(Collider other)
    {
        if (!triggered && other.TryGetComponent(out PlayerState _))
        {
            triggered = true;
            StartCoroutine(SpawnEnemies());
        }
    }

    IEnumerator SpawnEnemies()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            yield return new WaitForSeconds(spawnDelay);
            SpawnEnemy(enemyPrefabs[Random.Range(0, enemyPrefabs.Length)]);
        }
    }

    void SpawnEnemy(EnemyAI prefab)
    {
        float rayHeight = 500f;
        Vector2 circle = Random.insideUnitCircle * spawnRadius;
        Vector3 origin = transform.position + new Vector3(circle.x, rayHeight, circle.y);

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayHeight * 2f, groundMask))
            Instantiate(prefab, hit.point, Quaternion.identity);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}