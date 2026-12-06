using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Wander : State
{
    public StateManager stateManager;
    public Transform target;
    public NavMeshAgent navMeshAgent;
    public Animator animator;
    public EnemyStatus entityStatus;

    [Header("Detection")]
    public float lookRadius = 8f;

    [Header("States")]
    public Flee fleeState;
    public DeadState deadState;

    [Header("Wandering")]
    public float wanderRadius = 10f;
    public float wanderInterval = 3f;

    public bool canSeePlayer;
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
        // Start wandering only when this state is actually active
        if (wanderCoroutine == null)
        {
            wanderCoroutine = StartCoroutine(WanderAround());
        }

        CheckDeath();
        CheckPlayerNearby();

        // Player detected -> stop wandering and switch to Flee
        if (canSeePlayer)
        {
           

            StopWandering();
            animator.SetBool("isMoving", false);
            return fleeState;
        }

        // Enemy died -> stop wandering and switch to Dead
        if (isDead)
        {
            StopWandering();
            animator.SetBool("isMoving", false);
            return deadState;
        }

        UpdateMovementAnimation();
        return this;
    }

    void CheckPlayerNearby()
    {
        float distance =
            Vector3.Distance(transform.position, target.position);

        if (distance <= lookRadius)
        {
            canSeePlayer = true;
        }
        else
        {
            canSeePlayer = false;
        }
    }

    void CheckDeath()
    {
        if (entityStatus.Health <= 0)
        {
            
            isDead = true;
        }
    }

    IEnumerator WanderAround()
    {
        while (!isDead)
        {
            // Generate a random direction
            Vector3 randomDirection =
                Random.insideUnitSphere * wanderRadius;

            // Keep the movement on the horizontal plane
            randomDirection.y = 0f;

            // Convert the direction into a world position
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
                    // Stop wandering if the player is detected
                    if (canSeePlayer || isDead)
                    {
                        yield break;
                    }

                    yield return null;
                }
            }

            // Wait before choosing another destination
            yield return new WaitForSeconds(wanderInterval);
        }

        wanderCoroutine = null;
    }

    void StopWandering()
    {
        canSeePlayer = false;
        if (wanderCoroutine != null)
        {
            StopCoroutine(wanderCoroutine);
            wanderCoroutine = null;
        }

        navMeshAgent.ResetPath();
    }

    private void OnDrawGizmos()
    {
        // Player detection radius
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position,
            lookRadius);

        // Wandering radius
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(
            transform.position,
            wanderRadius);
    }

    void UpdateMovementAnimation() { // Check if the NavMeshAgent is actually moving
        bool isMoving = navMeshAgent.velocity.magnitude > 0.1f;
        animator.SetBool("isMoving", isMoving);
    }
}

