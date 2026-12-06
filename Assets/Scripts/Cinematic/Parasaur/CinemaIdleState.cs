using UnityEngine;

public class CinemaIdleState : DinoStateBase
{
    public override string Name => "Idle";

    public CinemaIdleState(DinosaurContext ctx) : base(ctx) { }

    public override void Enter()
    {
        if (ctx.Agent != null && ctx.Agent.isOnNavMesh)
        {
            ctx.Agent.isStopped = true;
            ctx.Agent.ResetPath();
        }
        CinemaDinoAnimator.SetIdle(ctx.Animator);   // 👈 was SetTrigger("Idle")
    }
    // No Tick — stays still until something changes the state
}