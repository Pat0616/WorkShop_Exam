using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class WanderNeutral : State
{
    public StateManager stateManager;
    public Transform target;
    public NavMeshAgent navMeshAgent;
    public Animator animator;
    public EnemyStatus entityStatus;

    [Header("State")]
    public Retaliate retaliateState;
    public DeadState deadState;

    [Header("Wandering")]
    public float wanderRadius = 10f;
    public float wanderInterval = 3f;

    public bool isDead;

    private Coroutine wanderCoroutine;

    void Start()
    {
        target = PlayerManager.instance.player.transform;

        stateManager = GetComponentInParent<StateManager>();
        navMeshAgent = GetComponentInParent<NavMeshAgent>();
        animator = GetComponentInParent<Animator>();
        entityStatus = GetComponentInParent<EnemyStatus>();
    }

    public override State RunCurrentState()
    {
        CheckDeath();

        // Death has the highest priority
        if (isDead)
        {
            StopWandering();
            return deadState;
        }

        // Enemy has been attacked
        if (entityStatus.isAttacked)
        {
            StopWandering();
            return retaliateState;
        }

        // Start wandering if the coroutine isn't running
        if (wanderCoroutine == null)
        {
            wanderCoroutine = StartCoroutine(WanderAround());
        }

        UpdateMovementAnimation();

        return this;
    }

    IEnumerator WanderAround()
    {
        while (!isDead && !entityStatus.isAttacked)
        {
            // Generate a random direction
            Vector3 randomDirection =
                Random.insideUnitSphere * wanderRadius;

            // Keep movement horizontal
            randomDirection.y = 0f;

            // Convert direction into world position
            randomDirection += transform.position;

            // Find a valid point on the NavMesh
            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                randomDirection,
                out hit,
                wanderRadius,
                NavMesh.AllAreas))
            {
                // Move toward the random point
                navMeshAgent.SetDestination(hit.position);

                // Wait until the dinosaur reaches the destination
                while (navMeshAgent.pathPending ||
                       navMeshAgent.remainingDistance >
                       navMeshAgent.stoppingDistance)
                {
                    // Stop if attacked or dead
                    if (entityStatus.isAttacked || isDead)
                    {
                        wanderCoroutine = null;
                        yield break;
                    }

                    yield return null;
                }
            }

            // Wait before choosing another destination
            yield return new WaitForSeconds(wanderInterval);
        }

        // Make sure the reference is cleared
        wanderCoroutine = null;
    }

    void StopWandering()
    {
        if (wanderCoroutine != null)
        {
            StopCoroutine(wanderCoroutine);
            wanderCoroutine = null;
        }

        if (navMeshAgent != null)
        {
            navMeshAgent.ResetPath();
        }
    }

    void UpdateMovementAnimation()
    {
        // Check if the NavMeshAgent is actually moving
        bool isMoving =
            navMeshAgent.velocity.magnitude > 0.1f;

        animator.SetBool("isMoving", isMoving);
    }

    void CheckDeath()
    {
        if (entityStatus.Health <= 0)
        {
            isDead = true;
        }
    }
}

