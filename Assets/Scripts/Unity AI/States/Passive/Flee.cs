using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Flee : State
{
    public StateManager stateManager;
    public Transform target;
    public NavMeshAgent navMeshAgent;
    public Animator animator;
    public EnemyStatus entityStatus;

    [Header("Flee Settings")]
    public float fleeRadius = 28f;
    public float fleeDistance = 10f;
    public float corneredThreshold = 0.4f;
    public float fleeSpeedModifier = 2f;

    [Header("States")]
    public Wander wanderState;
    public Cornered corneredState;
    public DeadState deadState;

    public bool hasFled;
    public bool isCornered;
    public bool isDead;

    private Coroutine fleeCoroutine;
    private float oldSpeed;
    private float newSpeed;
    void Start()
    {
        target = PlayerManager.instance.player.transform;

        stateManager = GetComponentInParent<StateManager>();
        navMeshAgent = GetComponentInParent<NavMeshAgent>();
        animator = GetComponentInParent<Animator>();
        entityStatus = GetComponentInParent<EnemyStatus>();

        oldSpeed = navMeshAgent.speed;
        newSpeed = navMeshAgent.speed * fleeSpeedModifier;
        
    }

    public override State RunCurrentState()
    {
        
        // Start fleeing only when this state is actually active
        if (fleeCoroutine == null)
        {
            fleeCoroutine = StartCoroutine(FleeFromPlayer());
        }

        CheckCorneredStatus();
        CheckDeath();

        // Death has the highest priority
        if (isDead)
        {
            StopFleeing();
            animator.SetBool("isMoving", false);
            animator.SetBool("isRunning", false);
            return deadState;
        }

        // Check if the dinosaur has become cornered
        if (isCornered)
        {
            isCornered = false;

            StopFleeing();
            animator.SetBool("isMoving", false);
            animator.SetBool("isRunning", false);
            return corneredState;
        }

        // Check if the dinosaur successfully escaped
        if (hasFled)
        {
            hasFled = false;

            StopFleeing();
            animator.SetBool("isMoving", false);
            animator.SetBool("isRunning", false);
            return wanderState;
        }
        UpdateMovementAnimation();
        return this;
    }

    IEnumerator FleeFromPlayer()
    {
        while (!isDead && !hasFled)
        {
            // Calculate direction away from the player
            Vector3 fleeDirection =
                transform.position - target.position;

            // Ignore vertical difference
            fleeDirection.y = 0f;

            // Normalize the direction
            fleeDirection.Normalize();

            // Create a point away from the player
            Vector3 fleePosition =
                transform.position + fleeDirection * fleeDistance;

            // Find a valid point on the NavMesh
            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                fleePosition,
                out hit,
                fleeDistance,
                NavMesh.AllAreas))
            {
                // Move toward the flee position
                navMeshAgent.SetDestination(hit.position);

                // Wait until the dinosaur reaches the destination
                while (navMeshAgent.pathPending ||
                       navMeshAgent.remainingDistance >
                       navMeshAgent.stoppingDistance)
                {
                    // Check distance from player
                    float distanceFromPlayer =
                        Vector3.Distance(
                            transform.position,
                            target.position);

                    // Dinosaur successfully escaped
                    if (distanceFromPlayer >= fleeRadius)
                    {
                        hasFled = true;
                        navMeshAgent.ResetPath();

                        fleeCoroutine = null;

                        yield break;
                    }

                    // Stop fleeing if dead
                    if (isDead)
                    {
                        navMeshAgent.ResetPath();

                        fleeCoroutine = null;

                        yield break;
                    }

                    yield return null;
                }
            }

            // Check distance again after reaching the destination
            float currentDistance =
                Vector3.Distance(
                    transform.position,
                    target.position);

            if (currentDistance >= fleeRadius)
            {
                hasFled = true;
                navMeshAgent.ResetPath();

                fleeCoroutine = null;

                yield break;
            }

            // Small delay before selecting another escape point
            yield return new WaitForSeconds(0.2f);
        }

        fleeCoroutine = null;
    }

    void StopFleeing()
    {
        isCornered = false;
        hasFled = false;
        navMeshAgent.speed = oldSpeed;
        if (fleeCoroutine != null)
        {
            StopCoroutine(fleeCoroutine);
            fleeCoroutine = null;
        }

        navMeshAgent.ResetPath();
    }

    void CheckCorneredStatus()
    {
        if (entityStatus.Health <
            entityStatus.MaxHealth * corneredThreshold)
        {
            isCornered = true;
        }
        else
        {
            isCornered = false;
        }
    }

    void CheckDeath()
    {
        navMeshAgent.speed = newSpeed;
        if (entityStatus.Health <= 0)
        {
            isDead = true;
        }
    }

    private void OnDrawGizmos()
    {
        // Flee radius
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            fleeRadius);

        // Flee distance
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(
            transform.position,
            fleeDistance);
    }

    void UpdateMovementAnimation()
    { // Check if the NavMeshAgent is actually moving
        bool isMoving = navMeshAgent.velocity.magnitude > 0.1f;
        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isRunning", isMoving);
    }
}