using UnityEngine;

public abstract class DinoStateBase : IState
{
    public abstract string Name { get; }

    protected readonly DinosaurContext ctx;

    protected DinoStateBase(DinosaurContext ctx) => this.ctx = ctx;

    public virtual void Enter() { }
    public virtual void Tick(float deltaTime) { }
    public virtual void Exit() { }

    // Shared helper — sets a safe NavMesh destination
    protected bool SetDestination(Vector3 worldPos)
    {
        if (ctx.Agent == null || !ctx.Agent.isOnNavMesh) return false;
        var navHit = new UnityEngine.AI.NavMeshHit();
        if (UnityEngine.AI.NavMesh.SamplePosition(worldPos, out navHit, 3f, UnityEngine.AI.NavMesh.AllAreas))
        {
            ctx.Agent.isStopped = false;
            return ctx.Agent.SetDestination(navHit.position);
        }
        return false;
    }
}