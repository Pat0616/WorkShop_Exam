using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Retaliate : State
{
    public StateManager stateManager;
    public Transform target;
    public NavMeshAgent navMeshAgent;
    public Animator animator;
    public EnemyStatus entityStatus;

    [Header("State")]
    public WanderNeutral wanderNeutralState;
    public DeadState deadState;
    public RunAway runAwayState;

    [Header("Retaliate")]
    public float runAwayThreshold = .2f;
    public float PlayerFledThreshold = 35f;
    public float attackRange = 2.5f;

    public bool playerHasFled;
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

        if(entityStatus.Health < Mathf.RoundToInt(entityStatus.MaxHealth * runAwayThreshold))
        {
            animator.SetBool("isMoving", false);
            animator.SetBool("isRunning", false);
            return runAwayState;
        }

        CheckPlayerFled();
        if(playerHasFled)
        {
            animator.SetBool("isMoving", false);
            animator.SetBool("isRunning", false);
            playerHasFled = false;
            return wanderNeutralState;
        }

        AttackThePlayer();
        return this;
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

    void FaceTarget()
    {
        Vector3 direction = (target.position - stateManager.entityTransform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        stateManager.entityTransform.rotation = Quaternion.Slerp(stateManager.entityTransform.rotation, lookRotation, Time.deltaTime * 20f);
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

        if (distance >= PlayerFledThreshold)
        {
            playerHasFled = true;
        }
        else
        {
            playerHasFled = false;
        }
    }
}
