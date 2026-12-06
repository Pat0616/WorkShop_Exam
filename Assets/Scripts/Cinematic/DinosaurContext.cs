using UnityEngine;
using UnityEngine.AI;

public class DinosaurContext
{
    public Transform Transform;
    public Transform Target;
    public NavMeshAgent Agent;
    public Animator Animator;

    public float Speed = 3.5f;
    public float RotationSpeed = 5f;

    // Wander tuning
    public float WanderRadius = 8f;
    public float WanderMinPause = 1f;
    public float WanderMaxPause = 3f;

    public System.Action OnStateFinished;
}   
