using System;
using System.Collections;
using UnityEngine;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public class EnemyAI : MonoBehaviour
{
    public Action<EnemyAI> OnEnemyKilled;
    public static Action<EnemyAI> OnAnyEnemyKilled;

    [Header("Components")]
    [SerializeField] EnemyMovement movement;
    [SerializeField] EnemyAttack attack;

    [Header("Stats")]
    [SerializeField] float maxHealth = 100f;
    [SerializeField, Min(1)] int threat = 1;

    [Header("AI Settings")]
    [SerializeField] float thinkInterval = 0.5f;
    [SerializeField] float aggroRange = 30f;

    [Header("References")]
    [SerializeField] Animator animator;
    [SerializeField] float hitAnimationLength = 0.5f;

    [Header("VFX")]
    [SerializeField] ParticleSystem[] hitVFXParticles;
    [SerializeField] AudioClip hitSFX;
    [SerializeField] GameObject deathVFXPrefab;
    [SerializeField] AudioClip deathSFX;
    [SerializeField] AudioSource audioSource;

    [Header("Appearance")]
    [SerializeField] bool randomizeSelf = false;
    [SerializeField] GameObject[] possibleRandomParts;

    [Header("Hit Flash")]
    [SerializeField] Material flashMaterial;
    [SerializeField] float flashDuration = 0.08f;

    [Header("Drops")]
    [SerializeField] LootDropItem dropPrefab;
    [SerializeField] ItemDrop[] itemDrops;

    MeshRenderer[] renderers;
    Material[][] originalMaterials;
    Material[][] flashMaterials;
    Coroutine flashRoutine;

    PlayerState target;
    float currentHealth;
    float nextThinkTime;
    float stunEndTime;
    bool isDead;
    bool isAggro;

    public int Threat => threat;
    public float HealthPercent => currentHealth / maxHealth;

    bool IsStunned => Time.time < stunEndTime;

    void Awake()
    {
        currentHealth = maxHealth;
        CacheMaterials();
    }

    void Start()
    {
        target = PlayerState.Instance;
        RandomizeSelf();
    }

    void Update()
    {
        bool active = target && !isDead && !IsStunned;

        if (active && !isAggro)
            isAggro = Vector3.Distance(transform.position, target.transform.position) <= aggroRange;

        if (active && isAggro)
            Tick();
    }

    void Tick()
    {
        if (!attack.IsAttacking && Time.time >= nextThinkTime)
        {
            nextThinkTime = Time.time + thinkInterval;
            Think();
        }

        movement.Face(target.transform.position);
        animator.SetFloat("Speed", movement.IsMoving ? 1f : 0f, 0.15f, Time.deltaTime);
    }

    void Think()
    {
        Vector3 targetPosition = target.transform.position;
        float distance = Vector3.Distance(transform.position, targetPosition);

        bool tooClose = distance < attack.MinRange;
        bool tooFar = distance > attack.Range;

        bool canAttackHere = !tooFar && (attack.AttacksWhileMoving || !tooClose);

        if (canAttackHere && attack.IsReady)
        {
            attack.Execute(target);
            return;
        }

        if (canAttackHere && attack.ChaseWhileOnCooldown)
        {
            movement.MoveTo(targetPosition);
        }

        else if (tooClose)
        {
            movement.MoveAwayFrom(targetPosition);
        }

        else if (tooFar)
        {
            movement.MoveTo(targetPosition);
        }

        else if (attack.AttacksWhileMoving)
        {
            movement.Strafe(targetPosition);
        }

        else
        {
            movement.Stop();
        }
    }

    public bool TakeDamage(float damage, float stunTime, AttackDirection attackDirection, Vector3 hitPoint)
    {
        isAggro = true;
        bool killed = false;

        if (!isDead)
        {
            UIManager.Instance.DisplayDamageNumber(transform, hitPoint, damage);
            RunStats.Instance.DamageDealt += damage;
            
            currentHealth -= damage;
            killed = currentHealth <= 0f;

            if (killed)
            {
                Die();
            }

            else
            {
                PlayHitFX();

                if (stunTime > 0f)
                    Stun(stunTime, attackDirection);
            }
        }

        return killed;
    }
    
    void Stun(float duration, AttackDirection attackDirection)
    {
        attack.Cancel();
        movement.Stop();
        stunEndTime = Time.time + duration;
        attack.nextAttackTime = Time.time + attack.Cooldown;

        PlayHitAnimation(attackDirection, duration);
    }

    public void PlayAttackAnimation()
    {
        animator.SetTrigger("Attack");
    }

    void PlayHitAnimation(AttackDirection attackDirection, float duration)
    {
        animator.ResetTrigger("Attack");

        switch (attackDirection)
        {
            case AttackDirection.Left:
                animator.SetTrigger("HitLeft");
                break;
            case AttackDirection.Right:
                animator.SetTrigger("HitRight");
                break;
            default:
                animator.SetTrigger("SmallHit");
                break;
        }
    }

    void PlayHitFX()
    {
        // Flash();

        if (audioSource && hitSFX)
            audioSource.PlayOneShot(hitSFX);

        foreach (ParticleSystem ps in hitVFXParticles)
            ps.Play();
    }

    void Die()
    {
        isDead = true;
        attack.Cancel();
        movement.Stop();

        TriggerItemDrops();
        PlayDeathFX();

        OnEnemyKilled?.Invoke(this);
        OnAnyEnemyKilled?.Invoke(this);
        Destroy(gameObject);
    }

    void PlayDeathFX()
    {
        if (deathSFX)
            AudioSource.PlayClipAtPoint(deathSFX, transform.position, 0.2f);

        if (deathVFXPrefab)
        {
            GameObject deathFX = Instantiate(deathVFXPrefab, transform.position, transform.rotation);

            foreach (Rigidbody deathRb in deathFX.GetComponentsInChildren<Rigidbody>())
                deathRb.AddForce(-transform.forward * 10f, ForceMode.Impulse);

            Destroy(deathFX, 10f);
        }
    }

    void TriggerItemDrops()
    {
        foreach (ItemDrop itemDrop in itemDrops)
        {
            if (itemDrop.RollDrop())
            {
                LootDropItem dropItemObj = Instantiate(dropPrefab, transform.position, transform.rotation);
                dropItemObj.Init(itemDrop.item);
            }
        }
    }

    void RandomizeSelf()
    {
        if (randomizeSelf)
        {
            transform.localScale *= UnityEngine.Random.Range(0.9f, 1.1f);
            foreach (GameObject part in possibleRandomParts)
            {
                if (UnityEngine.Random.value <= 0.2f)
                {
                    part.SetActive(false);
                }
            }
        }
    }

    void CacheMaterials()
    {
        renderers = GetComponentsInChildren<MeshRenderer>();
        originalMaterials = new Material[renderers.Length][];
        flashMaterials = new Material[renderers.Length][];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].sharedMaterials;

            flashMaterials[i] = new Material[originalMaterials[i].Length];
            Array.Fill(flashMaterials[i], flashMaterial);
        }
    }

    void Flash()
    {
        if (flashMaterial)
        {
            if (flashRoutine != null)
                StopCoroutine(flashRoutine);

            flashRoutine = StartCoroutine(FlashRoutine());
        }
    }

    IEnumerator FlashRoutine()
    {
        SetMaterials(flashMaterials);

        yield return new WaitForSeconds(flashDuration);

        SetMaterials(originalMaterials);
        flashRoutine = null;
    }

    void SetMaterials(Material[][] materials)
    {
        for (int i = 0; i < renderers.Length; i++)
            renderers[i].sharedMaterials = materials[i];
    }
}