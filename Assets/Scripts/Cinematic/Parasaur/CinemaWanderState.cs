using UnityEngine;

public class CinemaWanderState : DinoStateBase
{
    public override string Name => "Wander";

    private const float ReachedThreshold = 1.5f;

    private Vector3 origin;
    private float pauseTimer;
    private bool isPausing;

    public CinemaWanderState(DinosaurContext ctx) : base(ctx) { }

    public override void Enter()
    {
        origin = ctx.Transform.position;
        if (ctx.Agent != null)
        {
            ctx.Agent.speed = ctx.Speed * 0.38f;
            ctx.Agent.isStopped = false;
        }
        CinemaDinoAnimator.SetWalking(ctx.Animator);  // 👈 wander = walking
        PickNewDestination();
    }

    public override void Tick(float dt)
    {
        if (ctx.Agent == null || !ctx.Agent.isOnNavMesh) return;

        if (isPausing)
        {
            pauseTimer -= dt;
            if (pauseTimer <= 0f)
            {
                isPausing = false;
                CinemaDinoAnimator.SetWalking(ctx.Animator);  // 👈 resume walking
                PickNewDestination();
            }
            return;
        }

        if (!ctx.Agent.pathPending && ctx.Agent.remainingDistance <= ReachedThreshold)
        {
            isPausing = true;
            pauseTimer = Random.Range(ctx.WanderMinPause, ctx.WanderMaxPause);
            ctx.Agent.isStopped = true;
            ctx.Agent.ResetPath();
            CinemaDinoAnimator.SetIdle(ctx.Animator);  // 👈 pause = idle
        }
    }

    private void PickNewDestination()
    {
        Vector2 circle = Random.insideUnitCircle * ctx.WanderRadius;
        Vector3 destination = origin + new Vector3(circle.x, 0f, circle.y);
        SetDestination(destination);
    }
}