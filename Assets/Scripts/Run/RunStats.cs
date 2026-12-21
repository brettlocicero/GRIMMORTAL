using System.Collections.Generic;
using UnityEngine;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class RunStats : MonoBehaviour
{
    public static RunStats Instance;

    public int Kills { get; set; }
    public int Souls { get; set; }
    public int DamageTaken { get; set; }
    public float DamageDealt { get; set; }
    public float TimeAlive { get; set; }
    public List<ItemSO> Loot { get; } = new();

    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        EnemyAI.OnAnyEnemyKilled += AddKill;
    }

    void OnDisable()
    {
        EnemyAI.OnAnyEnemyKilled -= AddKill;
    }

    void Update()
    {
        TimeAlive += Time.deltaTime;
    }

    void AddKill(EnemyAI enemy)
    {
        Kills++;
    }

    public void Reset()
    {
        Kills = 0;
        Souls = 0;
        DamageTaken = 0;
        DamageDealt = 0f;
        TimeAlive = 0f;
        Loot.Clear();
    }
}