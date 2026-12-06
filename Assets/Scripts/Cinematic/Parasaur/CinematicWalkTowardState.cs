using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CinemaWalkTowardState : DinoStateBase
{
    public override string Name => "WalkToward";

    private const float StopDistance = 2.5f;

    public CinemaWalkTowardState(DinosaurContext ctx) : base(ctx) { }

    public override void Enter()
    {
        if (ctx.Agent != null)
        {
            ctx.Agent.speed = ctx.Speed;
            ctx.Agent.isStopped = false;
        }
        CinemaDinoAnimator.SetWalking(ctx.Animator);  // 👈 walking toward target
    }

    public override void Tick(float dt)
    {
        if (ctx.Target == null) return;

        float dist = Vector3.Distance(ctx.Transform.position, ctx.Target.position);
        if (dist <= StopDistance)
        {
            ctx.Agent.isStopped = true;
            ctx.Agent.ResetPath();
            return;
        }

        ctx.Agent.isStopped = false;
        SetDestination(ctx.Target.position);
    }
}
