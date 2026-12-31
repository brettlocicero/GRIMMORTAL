
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NavMeshEnemyMovement : EnemyMovement
{
    [Header("Movement")]
    [SerializeField] float strafeDistance = 3f;
    [SerializeField] float retreatDistance = 3f;

    NavMeshAgent agent;
    float defaultSpeed;
    float defaultStoppingDistance;

    bool isDashing;

    public override bool IsMoving => agent.velocity.sqrMagnitude > 0.01f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        defaultSpeed = agent.speed;
        defaultStoppingDistance = agent.stoppingDistance;
    }

    public override void MoveTo(Vector3 destination)
    {
        if (!agent.isOnNavMesh || isDashing)
            return;

        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    public override void MoveAwayFrom(Vector3 position)
    {
        if (!agent.isOnNavMesh || isDashing)
            return;

        Vector3 direction = (transform.position - position).normalized;
        MoveTo(transform.position + direction * retreatDistance);
    }

    public override void Strafe(Vector3 position)
    {
        if (!agent.isOnNavMesh || isDashing)
            return;

        Vector3 direction = (transform.position - position).normalized;
        Vector3 destination = position + direction * strafeDistance;
        MoveTo(destination);
    }

    public override void Stop()
    {
        if (!agent.isOnNavMesh)
            return;

        agent.isStopped = true;
        agent.ResetPath();
    }

    public override void Face(Vector3 position)
    {
        Vector3 direction = position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(direction);
    }

    public void StartDash(Vector3 direction)
    {
        if (!agent.isOnNavMesh)
            return;

        isDashing = true;
        agent.isStopped = false;
        agent.ResetPath();
        agent.velocity = Vector3.zero;
    }

    public void SetDashVelocity(Vector3 direction, float speed)
    {
        if (!agent.isOnNavMesh || !isDashing)
            return;

        agent.velocity = direction.normalized * speed;
    }

    public void EndDash()
    {
        isDashing = false;

        if (!agent.isOnNavMesh)
            return;

        agent.velocity = Vector3.zero;
        agent.ResetPath();
        agent.speed = defaultSpeed;
        agent.stoppingDistance = defaultStoppingDistance;
        agent.isStopped = true;
    }
}
