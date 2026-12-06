using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class DeadState : State
{
    public StateManager stateManager;
    public NavMeshAgent navMeshAgent;
    public Animator animator;

    private bool deathStarted = false;
    private GameObject dinosaur;

    void Start()
    {
        stateManager = GetComponentInParent<StateManager>();
        navMeshAgent = GetComponentInParent<NavMeshAgent>();
        animator = GetComponentInParent<Animator>();

        dinosaur = stateManager.entityTransform.gameObject;
    }

    public override State RunCurrentState()
    {
        if (!deathStarted)
        {
            EnemyDinoDeath();
        }

        return this;
    }

    void EnemyDinoDeath()
    {
        deathStarted = true;

        Debug.Log(
            "DEATH STATE STARTED at: " +
            Time.time);

        if (navMeshAgent != null)
        {
            navMeshAgent.ResetPath();
            navMeshAgent.isStopped = true;
        }

        if (animator != null)
        {
            animator.SetTrigger("isDead");
        }

        StartCoroutine(DestroyAfterDeath());
    }

    IEnumerator DestroyAfterDeath()
    {
        Debug.Log(
            "Death coroutine started at: " +
            Time.time);

        yield return new WaitForSeconds(7f);

        Debug.Log(
            "7 seconds passed at: " +
            Time.time);

        if (dinosaur != null)
        {
            Debug.Log(
                "Destroying dinosaur at: " +
                Time.time);

            Destroy(dinosaur);
        }
    }
}
