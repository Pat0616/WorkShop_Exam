using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class HostileWander : State
{
    public StateManager stateManager;
    public Transform target;
    public UnityEngine.AI.NavMeshAgent navMeshAgent;
    public Animator animator;
    public EnemyStatus entityStatus;

    [Header("State")]
    public ChasePrey chasePreyState;
    public DeadState deadState;

    [Header("Hostile Wandering")]
    public float wanderRadius = 30f;
    public float wanderInterval = 3f;
    public float preyScanRadius = 30f;

    public bool isDead;
    public bool isPreyDetected;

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
        if(isDead)
        {
            StopWandering();
            return deadState;
        }

        if (wanderCoroutine == null) 
        { 
            wanderCoroutine = StartCoroutine(WanderAround()); 
        }
        UpdateMovementAnimation();
        CheckNearbyPlayer();
        if (isPreyDetected)
        {
            StopWandering();
            return chasePreyState;
        }
        UpdateMovementAnimation();


        return this;
    }

    void UpdateMovementAnimation()
    {
        // Check if the NavMeshAgent is actually moving
        bool isMoving =
            navMeshAgent.velocity.magnitude > 0.01f;

        animator.SetBool("isMoving", isMoving);
    }

    void CheckDeath()
    {
        if (entityStatus.Health <= 0)
        {
            isDead = true;
        }
    }

    void OnDrawGizmosSelected()
    {
        // Draw a red sphere to visualize the prey scan radius
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, preyScanRadius);
    }

    void CheckNearbyPlayer()
    {
        float distanceToPlayer = Vector3.Distance(transform.position,target.position);
        if (distanceToPlayer <= preyScanRadius)
        {
            isPreyDetected = true;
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
                    if (isPreyDetected || isDead)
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
        isPreyDetected = false;
        if (wanderCoroutine != null)
        {
            StopCoroutine(wanderCoroutine);
            wanderCoroutine = null;
        }

        navMeshAgent.ResetPath();
    }

}
