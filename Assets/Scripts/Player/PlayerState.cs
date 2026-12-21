using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class PlayerState : MonoBehaviour
{
    public static PlayerState Instance;

    [SerializeField] int maxHealth = 4;

    [Header("UI References")]
    [SerializeField] HealthChunkUI[] healthChunkUIs;
    [SerializeField] Image damageScreenRect;

    [Header("Damage Flash")]
    [SerializeField, Range(0f, 1f)] float flashAlpha = 0.4f;
    [SerializeField] float flashDuration = 0.3f;

    public static Action OnPlayerDied;
    PlayerCurrency playerCurrency;
    int health;

    public int Health => health;
    public bool IsDead => health <= 0;

    void Awake()
    {
        GetReferences();
        
        health = maxHealth;
        UpdateHealthUI();

        Instance = this;
    }

    void GetReferences()
    {
        playerCurrency = GetComponentInChildren<PlayerCurrency>();
    }

    public void Damage(int amount)
    {
        if (!IsDead)
        {
            health = Mathf.Max(0, health - amount);
            RunStats.Instance.DamageTaken += amount;
            UpdateHealthUI();
            PlayDamageFX();

            if (IsDead)
                OnPlayerDied?.Invoke();
        }
    }

    public void ResetHealth()
    {
        health = maxHealth;
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        for (int i = 0; i < maxHealth; i++)
        {
            healthChunkUIs[i].gameObject.SetActive(i < maxHealth);
            healthChunkUIs[i].SetHealthChunkStatus(i < health);
        }
    }

    void PlayDamageFX()
    {
        damageScreenRect.DOKill();
        damageScreenRect.DOFade(0f, flashDuration).From(flashAlpha);

        CinemachineShakeManager.Instance.ShakeCamera(2f, 0.25f, 0.2f, 95f);
    }

    public Transform GetPlayerTransform()
    {
        return transform;
    }

    public void AddCurrency(int amount)
    {
        playerCurrency.AddCurrency(amount);
    }

    public bool TrySpendCurrency(int amount)
    {
        return playerCurrency.TrySpend(amount);
    }
}