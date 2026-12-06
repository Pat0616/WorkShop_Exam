using UnityEngine;

public class CinemaAttackState : DinoStateBase
{
    public override string Name => "Attack";

    private readonly float duration;
    private float timer;

    public CinemaAttackState(DinosaurContext ctx, float duration = 1.5f) : base(ctx)
    {
        this.duration = duration;
    }

    public override void Enter()
    {
        // Stop moving while attacking
        if (ctx.Agent != null && ctx.Agent.isOnNavMesh)
        {
            ctx.Agent.isStopped = true;
            ctx.Agent.ResetPath();
        }
        // Force idle pose, then fire the attack trigger
        CinemaDinoAnimator.SetIdle(ctx.Animator);
        CinemaDinoAnimator.TriggerAttack(ctx.Animator);
        timer = 0f;
    }

    public override void Tick(float dt)
    {
        timer += dt;
        if (timer >= duration)
        {
            // Hand control back to Idle automatically
            ctx.OnStateFinished?.Invoke();
        }
    }
}