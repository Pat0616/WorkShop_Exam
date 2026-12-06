using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RunAway : State
{
    public StateManager stateManager;
    public Transform target;
    public NavMeshAgent navMeshAgent;
    public Animator animator;
    public EnemyStatus entityStatus;

    private Coroutine fleeCoroutine;

    [Header("State")]
    public WanderNeutral wanderNeutralState;
    public DeadState deadState;

    [Header("Run Away")]
    public float speedModifier = 3;
    public float fleeRadius = 28f;
    public float fleeDistance = 10f;

    public bool hasFled;
    public bool isDead;


    private float oldSpeed;
    private float doubledSpeed;
    void Start()
    {
        target = PlayerManager.instance.player.transform;

        stateManager = GetComponentInParent<StateManager>();
        navMeshAgent = GetComponentInParent<NavMeshAgent>();
        animator = GetComponentInParent<Animator>();
        entityStatus = GetComponentInParent<EnemyStatus>();

        oldSpeed = navMeshAgent.speed;
        doubledSpeed = navMeshAgent.speed * speedModifier;
    }



    public override State RunCurrentState()
    {
        if (fleeCoroutine == null)
        {
            fleeCoroutine = StartCoroutine(FleeFromPlayer());
        }

        CheckDeath();
        if (isDead)
        {
            return deadState;
        }

        if(hasFled)
        {
            navMeshAgent.speed = oldSpeed;
            StopFleeing();
            return wanderNeutralState;
        }

        UpdateMovementAnimation();
        return this;
    }

    void UpdateMovementAnimation()
    {
        navMeshAgent.speed = doubledSpeed;
        // Check if the NavMeshAgent is actually moving
        bool isMoving =
            navMeshAgent.velocity.magnitude > 0.1f;

        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isRunning", isMoving);
    }

    void CheckDeath()
    {
        if (entityStatus.Health <= 0)
        {
            isDead = true;
        }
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
        animator.SetBool("isMoving", false);
        animator.SetBool("isRunning", false);
        navMeshAgent.speed = oldSpeed;
        hasFled = false;
        if (fleeCoroutine != null)
        {
            StopCoroutine(fleeCoroutine);
            fleeCoroutine = null;
        }

        navMeshAgent.ResetPath();
    }
}
