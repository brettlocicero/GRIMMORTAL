
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponObject : ItemObject
{
    [Header("Weapon References")]
    [SerializeField] Animation attackAnimation;
    [SerializeField] Transform hitSpot;
    [SerializeField] RingInventory ringInventory;
    [SerializeField] CanvasGroup crosshairUI;

    [Header("Blocking")]
    [SerializeField] Vector3 blockPosition;
    [SerializeField] Vector3 blockRotation;
    [SerializeField] float blockLerpSpeed = 12f;

    [Header("VFX")]
    [SerializeField] ParticleSystem attackParticles;

    bool inAttack = false;
    bool isBlocking = false;

    WeaponSO weapon;
    WeaponStats stats = new();
    WeaponContext passiveContext;
    float attackTimer = 0f;
    int comboIndex = 0;
    float chargeTime = 0f;

    Vector3 blockPositionOffset;
    Quaternion blockRotationOffset = Quaternion.identity;

    AudioSource audioSource;
    CinemachineShakeManager cinemachineShake;

    public bool IsBlocking => isBlocking;

    InputAction AttackKey => InputManager.Actions.Player.Attack1;
    InputAction BlockKey => InputManager.Actions.Player.Attack2;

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

        HandleBlocking();
        HandleAttack();
        HandleCrosshairUI();
    }

    void HandleBlocking()
    {
        bool shouldBlock = BlockKey.IsPressed() && !inAttack && !IsBusy() && !playerController.IsSprinting;
        isBlocking = shouldBlock;

        Vector3 targetPosition = isBlocking ? blockPosition : Vector3.zero;
        Quaternion targetRotation = isBlocking ? Quaternion.Euler(blockRotation) : Quaternion.identity;

        blockPositionOffset = Vector3.Lerp(blockPositionOffset, targetPosition, blockLerpSpeed * Time.deltaTime);
        blockRotationOffset = Quaternion.Slerp(blockRotationOffset, targetRotation, blockLerpSpeed * Time.deltaTime);

        posOffset = blockPositionOffset;
        rotOffset = blockRotationOffset;
    }

    bool IsBusy()
    {
        return playerController.SensitivityLocked;
    }

    bool CanAttack()
    {
        return !(inAttack || isBlocking || IsBusy() || playerController.IsSprinting);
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
        ringInventory.Trigger(AttackEvent.Passive, passiveContext);

        bool pressedAttack = AttackKey.WasPressedThisFrame();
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

        attackAnimation.Rewind();
        attackAnimation.Play(attack.animationClip.name);

        comboIndex = ++comboIndex % weapon.attacks.Length;

        yield return WindupWorker(attack);
        
        playerController.ApplyImpact(attack.movementImpact, attack.sensitivityImpact);

        float chargePercent = attack.maxChargeTime > 0f ? chargeTime / attack.maxChargeTime : 0f;
        bool isHeavyAttack = chargePercent >= attack.projectileChargeThreshold;

        weaponContext.Damage = attack.damage * Mathf.Lerp(1f, attack.chargeDamageMultiplier, chargePercent) * stats.DamageMultiplier;

        ringInventory.Trigger(AttackEvent.OnAttack, weaponContext);

        cinemachineShake.ShakeCamera(attack.camShakeIntensity, attack.camShakeDuration, 0.5f, 80f);
        PlayAttackAudio(isHeavyAttack);

        if (attackParticles) attackParticles.Play();

        if (attack.projectile && isHeavyAttack)
            LaunchProjectile(attack, weaponContext);

        if (attack.useHitbox)
            TriggerAttackHitbox(attack, weaponContext);

        inAttack = false;
    }

    IEnumerator WindupWorker(Attack attack)
    {
        AnimationState state = attackAnimation[attack.animationClip.name];
        bool charging = attack.maxChargeTime > 0f;
        chargeTime = 0f;

        while (charging || state.time < attack.attackDelay)
        {
            charging = charging && chargeTime < attack.maxChargeTime && AttackKey.IsPressed();

            if (charging)
            {
                bool atApex = state.time >= attack.attackDelay;
                state.speed = atApex ? 0f : attack.chargeSpeed;
                chargeTime += Time.deltaTime;
            }
            else
            {
                state.speed = 1f;
            }

            float windup = Mathf.InverseLerp(0f, attack.attackDelay, state.time);
            playerController.ApplyImpact(attack.movementImpact * windup, attack.sensitivityImpact * windup);
            yield return null;
        }

        state.speed = 1f;
    }

    void LaunchProjectile(Attack attack, WeaponContext weaponContext)
    {
        PlayerProjectile projectile = Instantiate(attack.projectile, hitSpot.position, hitSpot.rotation);
        projectile.Init(weaponContext.Damage, attack.stunTime, cameraTransform.forward * attack.projectileForce);
    }

    void TriggerAttackHitbox(Attack attack, WeaponContext weaponContext)
    {
        Collider[] hits = Physics.OverlapSphere(hitSpot.position, weapon.range, LayerMask.GetMask("Enemy", "Breakable"));

        if (hits.Length > 0)
        {
            audioSource.PlayOneShot(weapon.contactSound);
            StartCoroutine(HitstopWorker(attack.animationClip.name, 0.15f));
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
        HitmarkerUI.Instance.TriggerHitmarker();
        ringInventory.Trigger(AttackEvent.OnHit, weaponContext);

        List<EnemyAI> killedEnemies = new();

        foreach (EnemyAI enemy in weaponContext.HitEnemies)
        {
            Vector3 hitPoint = enemy.GetComponent<Collider>().ClosestPoint(hitSpot.position);

            if (enemy.TakeDamage(weaponContext.Damage, weaponContext.StunTime, attack.direction, hitPoint))
                killedEnemies.Add(enemy);
        }

        weaponContext.KilledEnemies = killedEnemies.ToArray();

        if (killedEnemies.Count > 0)
            ringInventory.Trigger(AttackEvent.OnKill, weaponContext);
    }

    IEnumerator HitstopWorker(string clipName, float duration)
    {
        AnimationState state = attackAnimation[clipName];
        state.speed = 0f;

        yield return new WaitForSeconds(duration);

        state.speed = 1f;
    }

    void PlayAttackAudio(bool isHeavyAttack)
    {
        audioSource.pitch = Random.Range(weapon.attackSoundPitchRange.x, weapon.attackSoundPitchRange.y);
        audioSource.PlayOneShot(isHeavyAttack ? weapon.heavyAttackSound : weapon.attackSound);
    }

    void HandleCrosshairUI()
    {
        crosshairUI.alpha = !isBlocking && !playerController.IsSprinting ? 1f : 0f;
    }
}
