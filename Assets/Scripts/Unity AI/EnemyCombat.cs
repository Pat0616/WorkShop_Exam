using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    public EnemyStatus entityStatus;
    public Animator animator;
    public UnityEngine.AI.NavMeshAgent navMeshAgent;
    public Transform target;
    public StateManager stateManager;
    public EnemyWeapon entityWeapon;


    public void Start()
    {
        target = PlayerManager.instance.player.transform;
    }

    public void Attack()
    {
        animator.SetTrigger("Attack");
    }

    void FaceTarget()
    {
        Vector3 direction = (target.position - stateManager.entityTransform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        stateManager.entityTransform.rotation = Quaternion.Slerp(stateManager.entityTransform.rotation, lookRotation, Time.deltaTime * 20f);
    }

   


}
