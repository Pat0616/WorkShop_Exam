using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cornered : State
{
    public StateManager stateManager;
    public Transform target;
    public UnityEngine.AI.NavMeshAgent navMeshAgent;
    public Animator animator;
    public EnemyStatus entityStatus;

    [Header("States")]
    public Wander wanderState;
    public DeadState deadState;

    [Header("Attack Settings")]
    public float attackRange = 2.5f;
    public float PlayerFledRadius = 40f;

    public bool PlayerhasFled;
    public bool isDead;

    void Start()
    {
        target = PlayerManager.instance.player.transform;

        stateManager = GetComponentInParent<StateManager>();
        navMeshAgent = GetComponentInParent<UnityEngine.AI.NavMeshAgent>();
        animator = GetComponentInParent<Animator>();
        entityStatus = GetComponentInParent<EnemyStatus>();

        
    }


    public override State RunCurrentState()
    {
        CheckDeath();
        if(isDead)
        {
            PlayerhasFled = false;
            return deadState;
        }

        CheckPlayerDistance();
        if(PlayerhasFled)
        {
            PlayerhasFled = false;
            return wanderState;
        }

        AttackThePlayer();
        return this;

    }

    void CheckPlayerDistance()
    {
        float distance =
            Vector3.Distance(
                stateManager.entityTransform.position,
                target.position);

        if (distance >= PlayerFledRadius)
        {
            PlayerhasFled = true;
        }
        else
        {
            PlayerhasFled = false;
        }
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
}
