using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponObject : ItemObject
{
    enum HandPlacement { Left, Right };

    [Header("Weapon References")]
    [SerializeField] HandPlacement handPlacement;
    [SerializeField] Animation attackAnimation;
    [SerializeField] Transform hitSpot;
    [SerializeField] PlayerInventory playerInventory;

    [Header("VFX")]
    [SerializeField] ParticleSystem attackParticles;

    bool inAttack = false;
    bool isBlocking = false;

    WeaponSO weapon;
    WeaponStats stats = new();
    WeaponContext passiveContext;
    float attackTimer = 0f;
    int comboIndex = 0;

    AudioSource audioSource;
    CinemachineShakeManager cinemachineShake;

    public bool IsBlocking => isBlocking;

    protected override void Start()
    {
        base.Start();
        weapon = item as WeaponSO;
        passiveContext = new WeaponContext { Stats = stats };
        audioSource = GetComponent<AudioSource>();
        cinemachineShake = CinemachineShakeManager.Instance;
    }

    void OnEnable()
    {
        attackAnimation.Rewind();
        inAttack = false;
        isBlocking = false;
    }

    protected override void Update()
    {
        base.Update();
        stats.Tick(Time.deltaTime);
        HandleAttack();
    }

    bool IsBusy()
    {
        return playerController.SensitivityLocked;
    }

    bool CanAttack()
    {
        return !(inAttack || isBlocking || IsBusy());
    }

    WeaponContext CreateWeaponContext(Attack attack)
    {
        return new WeaponContext
        {
            Stats = stats,
            Damage = attack.damage,
            StunTime = attack.stunTime
        };
    }

    void HandleAttack()
    {
        attackTimer += Time.deltaTime;

        stats.AttackRate = weapon.attackRate;
        playerInventory.Trigger(AttackEvent.Passive, passiveContext);

        InputAction key = handPlacement.Equals(HandPlacement.Right) ? InputManager.Actions.Player.Attack1 : InputManager.Actions.Player.Attack2;
        bool pressedAttack = key.IsPressed();
        bool ready = attackTimer >= stats.AttackRate;

        if (pressedAttack && ready && CanAttack())
        {
            StartCoroutine(AttackWorker(weapon.attacks[comboIndex]));
            attackTimer = 0f;
        }
    }

    IEnumerator AttackWorker(Attack attack)
    {
        inAttack = true;
        WeaponContext weaponContext = CreateWeaponContext(attack);

        // Prepare VFX
        attackAnimation.Rewind();
        attackAnimation.Play(attack.animationClip.name);

        comboIndex = ++comboIndex % weapon.attacks.Length;

        AnimationState state = attackAnimation[attack.animationClip.name];
        yield return new WaitUntil(() => state.time >= attack.attackDelay);

        weaponContext.Damage = attack.damage * stats.DamageMultiplier;

        playerInventory.Trigger(AttackEvent.OnAttack, weaponContext);

        cinemachineShake.ShakeCamera(attack.camShakeIntensity, attack.camShakeDuration, 0.5f, 80f);
        PlayAttackAudio();

        if (attackParticles) attackParticles.Play();

        if (attack.projectile) LaunchProjectile(attack);
        if (attack.useHitbox) TriggerAttackHitbox(attack, weaponContext);

        inAttack = false;
    }

    void LaunchProjectile(Attack attack)
    {
        PlayerProjectile projectile = Instantiate(attack.projectile, hitSpot.position, hitSpot.rotation);
        projectile.Init(attack.damage, attack.stunTime, cameraTransform.forward * attack.projectileForce);
    }

    void TriggerAttackHitbox(Attack attack, WeaponContext weaponContext)
    {
        Collider[] hits = Physics.OverlapSphere(hitSpot.position, weapon.range, LayerMask.GetMask("Enemy", "Breakable"));

        if (hits.Length > 0)
        {
            audioSource.PlayOneShot(weapon.contactSound);
            StartCoroutine(HitstopWorker(attack.animationClip.name, 0.1f));
        }

        weaponContext.HitEnemies = hits
            .Select(hit => hit.GetComponent<EnemyAI>())
            .Where(enemy => enemy != null)
            .Distinct()
            .ToArray();

        if (weaponContext.HitEnemies.Length > 0)
            DamageEnemies(attack, weaponContext);
    }

    void DamageEnemies(Attack attack, WeaponContext weaponContext)
    {
        playerInventory.Trigger(AttackEvent.OnHit, weaponContext);

        List<EnemyAI> killedEnemies = new();

        foreach (EnemyAI enemy in weaponContext.HitEnemies)
        {
            Vector3 hitPoint = enemy.GetComponent<Collider>().ClosestPoint(hitSpot.position);

            if (enemy.TakeDamage(weaponContext.Damage, weaponContext.StunTime, attack.direction, hitPoint))
                killedEnemies.Add(enemy);
        }

        weaponContext.KilledEnemies = killedEnemies.ToArray();

        if (killedEnemies.Count > 0)
            playerInventory.Trigger(AttackEvent.OnKill, weaponContext);
    }

    IEnumerator HitstopWorker(string clipName, float duration)
    {
        AnimationState state = attackAnimation[clipName];
        state.speed = 0f;

        yield return new WaitForSeconds(duration);

        state.speed = 1f;
    }

    void PlayAttackAudio()
    {
        audioSource.pitch = Random.Range(weapon.attackSoundPitchRange.x, weapon.attackSoundPitchRange.y);
        audioSource.PlayOneShot(weapon.attackSound);
    }
}