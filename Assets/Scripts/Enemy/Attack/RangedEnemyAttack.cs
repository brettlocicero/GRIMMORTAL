using System.Collections;
using UnityEngine;

public class RangedEnemyAttack : EnemyAttack
{
    [Header("Ranged")]
    [SerializeField] EnemyAI enemy;
    [SerializeField] Transform firePoint;
    [SerializeField] EnemyProjectile projectilePrefab;
    [SerializeField] int damage = 10;
    [SerializeField] float projectileSpeed = 20f;
    [SerializeField] float aimHeight = 1f;
    [SerializeField] float fireTime = 0.35f;
    [SerializeField] float duration = 0.8f;

    Coroutine attackRoutine;

    public override void Execute(PlayerState target)
    {
        IsAttacking = true;
        nextAttackTime = Time.time + cooldown;

        attackRoutine = StartCoroutine(AttackRoutine(target));
    }

    public override void Cancel()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        IsAttacking = false;
    }

    IEnumerator AttackRoutine(PlayerState target)
    {
        enemy.PlayAttackAnimation();

        yield return new WaitForSeconds(fireTime);

        Fire(target.transform.position + Vector3.up * aimHeight);
        PlayAttackSound();

        yield return new WaitForSeconds(Mathf.Max(0f, duration - fireTime));

        attackRoutine = null;
        IsAttacking = false;
    }

    void Fire(Vector3 aimPoint)
    {
        Vector3 direction = (aimPoint - firePoint.position).normalized;

        EnemyProjectile projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));
        projectile.Init(damage, direction * projectileSpeed);
    }
}