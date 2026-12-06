using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ChasePrey : State
{
    public StateManager stateManager;
    public Transform target;
    public UnityEngine.AI.NavMeshAgent navMeshAgent;
    public Animator animator;
    public EnemyStatus entityStatus;

    [Header("State")]
    public HostileWander hostileWanderState;
    public DeadState deadState;

    [Header("Chasing Prey")]
    public float PreyLostThreshold = 30f;
    public float attackRange = 5f;

    public bool isPreyLost;
    public bool isDead;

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
            return deadState;
        }
        CheckPlayerFled();
        if(isPreyLost)
        {
            animator.SetBool("isMoving", false);
            animator.SetBool("isRunning", false);
            isPreyLost = false;
            return hostileWanderState;
        }
        AttackThePlayer();
        return this;
    }


    void CheckDeath()
    {
        if (entityStatus.Health <= 0)
        {
            isDead = true;
        }
    }

    void CheckPlayerFled()
    {
        float distance =
              Vector3.Distance(
                  stateManager.entityTransform.position,
                  target.position);

        if (distance >= PreyLostThreshold)
        {
            isPreyLost = true;
        }
        else
        {
            isPreyLost = false;
        }
    }

    void FaceTarget()
    {
        Vector3 direction = (target.position - stateManager.entityTransform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        stateManager.entityTransform.rotation = Quaternion.Slerp(stateManager.entityTransform.rotation, lookRotation, Time.deltaTime * 20f);
    }

    void AttackThePlayer()
    {
        float distance =
            Vector3.Distance(
                stateManager.entityTransform.position,
                target.position);

        // Player is outside attack range
        if (distance > attackRange)
        {
            // Move toward the player
            navMeshAgent.SetDestination(target.position);

            // Play movement animation
            animator.SetBool("isMoving", true);
            animator.SetBool("isRunning", true);

            // Face the player while approaching
            FaceTarget();
        }
        else
        {
            // Player is within attack range
            navMeshAgent.ResetPath();

            // Stop movement animation
            animator.SetBool("isMoving", false);
            animator.SetBool("isRunning", false);

            // Face the player
            FaceTarget();

            // Attack
            animator.SetTrigger("Attack");
        }
    }
}
