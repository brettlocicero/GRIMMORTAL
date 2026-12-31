
using System.Collections;
using UnityEngine;

public class DasherAttack : EnemyAttack
{
    [Header("Dash")]
    [SerializeField] EnemyAI enemyAI;
    [SerializeField] NavMeshEnemyMovement movement;
    [SerializeField] float windupDuration = 1f;
    [SerializeField] float dashDuration = 0.4f;
    [SerializeField] float dashSpeed = 18f;

    Coroutine attackRoutine;

    public override bool ChaseWhileOnCooldown => true;

    public override void Execute(PlayerState target)
    {
        if (IsAttacking || !IsReady)
            return;

        IsAttacking = true;
        movement.Stop();

        attackRoutine = StartCoroutine(DashRoutine(target));
    }

    IEnumerator DashRoutine(PlayerState target)
    {
        enemyAI.PlayAttackAnimation();

        yield return new WaitForSeconds(windupDuration);

        if (!target)
        {
            FinishAttack();
            yield break;
        }

        // Capture direction towards player
        Vector3 direction = target.transform.position - transform.position;
        direction.y = 0f;
        direction.Normalize();

        movement.StartDash(direction);
        PlayAttackSound();

        // Apply dash velocity every frame
        float elapsed = 0f;

        while (elapsed < dashDuration)
        {
            movement.SetDashVelocity(direction, dashSpeed);
            elapsed += Time.deltaTime;
            yield return null;
        }

        FinishAttack();
    }

    void FinishAttack()
    {
        movement.EndDash();

        nextAttackTime = Time.time + cooldown;
        IsAttacking = false;
        attackRoutine = null;
    }

    public override void Cancel()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        movement.EndDash();
        IsAttacking = false;
    }
}
