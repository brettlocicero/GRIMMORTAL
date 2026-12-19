using System.Linq;
using UnityEngine;

public class RoomObject : MonoBehaviour
{
    [Header("Enemies")]
    [SerializeField] EnemyAI[] enemyPrefabs;
    [SerializeField] int maxAlive = 30;

    [Header("Spawning")]
    [SerializeField] bool spawningEnabled = false;
    [SerializeField] float spawnRadius = 25f;
    [SerializeField] LayerMask groundMask;
    [SerializeField] float rayHeight = 50f;
    [SerializeField] float spawnInterval = 0.4f;

    [Header("Threat Budget")]
    [SerializeField] float startBudget = 5f;
    [SerializeField] float endBudget = 60f;
    [SerializeField] float rampDuration = 300f;
    [SerializeField, Range(0f, 1f)] float refillThreshold = 0.4f;
    [SerializeField] float threatStepTime = 60f;

    Transform player;
    bool spawning;
    bool refilling;
    float elapsed;
    float spawnTimer;
    int alive;
    int aliveThreat;

    void Start()
    {
        player = FindAnyObjectByType<PlayerState>().transform;
        StartEnemySpawning();
    }

    void Update()
    {
        if (spawning)
            HandleSpawning();
    }

    public void StartEnemySpawning()
    {
        if (!spawningEnabled) return;

        elapsed = 0f;
        spawnTimer = 0f;
        alive = 0;
        aliveThreat = 0;
        spawning = true;
    }

    void HandleSpawning()
    {
        elapsed += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawn();
        }
    }

    void TrySpawn()
    {
        float budget = Mathf.Lerp(startBudget, endBudget, elapsed / rampDuration);

        // Start a new wave once the player has cleared most of the threat
        if (aliveThreat <= budget * refillThreshold)
            refilling = true;

        EnemyAI prefab = refilling && alive < maxAlive ? PickEnemy(budget) : null;

        // Nothing fits anymore, so the wave is done
        if (prefab)
            Spawn(prefab);

        else
            refilling = false;
    }

    // Stronger enemies unlock as time passes, and only what fits the remaining budget is picked
    EnemyAI PickEnemy(float budget)
    {
        int unlockedThreat = 1 + (int)(elapsed / threatStepTime);

        EnemyAI[] options = enemyPrefabs
            .Where(enemy => enemy.Threat <= unlockedThreat && aliveThreat + enemy.Threat <= budget)
            .ToArray();

        return options.Length > 0 ? options[Random.Range(0, options.Length)] : null;
    }

    void Spawn(EnemyAI prefab)
    {
        Vector2 circle = Random.insideUnitCircle.normalized * spawnRadius;
        Vector3 origin = player.position + new Vector3(circle.x, rayHeight, circle.y);

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayHeight * 2f, groundMask))
        {
            Vector3 spawnPoint = hit.point + Vector3.up * 3f;
            EnemyAI enemy = Instantiate(prefab, spawnPoint, Quaternion.identity, transform);
            enemy.OnEnemyKilled += HandleEnemyKilled;

            alive++;
            aliveThreat += enemy.Threat;
        }
    }

    void HandleEnemyKilled(EnemyAI enemy)
    {
        alive--;
        aliveThreat -= enemy.Threat;
    }
}