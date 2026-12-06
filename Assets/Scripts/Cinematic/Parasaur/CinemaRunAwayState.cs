using UnityEngine;

public class CinemaRunAwayState : DinoStateBase
{
    public override string Name => "RunAway";

    private const float FleeDistance = 15f;
    private const float RecalculateInterval = 0.3f;
    private float recalcTimer;

    public CinemaRunAwayState(DinosaurContext ctx) : base(ctx) { }

    public override void Enter()
    {
        if (ctx.Agent != null)
        {
            ctx.Agent.speed = ctx.Speed;
            ctx.Agent.isStopped = false;
        }
        CinemaDinoAnimator.SetRunning(ctx.Animator);  // 👈 fleeing = running
        recalcTimer = 0f;
    }

    public override void Tick(float dt)
    {
        if (ctx.Target == null) return;

        recalcTimer -= dt;
        if (recalcTimer > 0f) return;
        recalcTimer = RecalculateInterval;

        // Direction away from target, projected on XZ
        Vector3 away = ctx.Transform.position - ctx.Target.position;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = ctx.Transform.forward;

        Vector3 fleePoint = ctx.Transform.position + away.normalized * FleeDistance;
        SetDestination(fleePoint);
    }
}