using UnityEngine;

public class RepositionState : IState
{
    private readonly WispGhostController ctx;

    public RepositionState(WispGhostController ctx)
    {
        this.ctx = ctx;
    }

    // request path to injured ally
    public void Enter()
    {
        if (ctx.ActiveHealTarget != null)
            ctx.PathFollower.RequestPathImmediate(ctx.ActiveHealTarget.transform.position);
    }

    // move into healing range of ally
    public void Tick(float deltaTime)
    {
        if (ctx.IsPlayerTooClose())
        {
            ctx.StateMachine.ChangeState(ctx.FleeState);
            return;
        }

        if (ctx.ActiveHealTarget == null || !ctx.ActiveHealTarget.NeedsHealing)
        {
            ctx.StateMachine.ChangeState(ctx.HoverScanState);
            return;
        }

        float dist = Vector3.Distance(ctx.transform.position, ctx.ActiveHealTarget.transform.position);
        if (dist <= ctx.HealRange)
        {
            ctx.StateMachine.ChangeState(ctx.MendSpiritState);
            return;
        }

        ctx.PathFollower.UpdatePath(ctx.ActiveHealTarget.transform.position);
        ctx.PathFollower.FollowPath(ctx.RepositionSpeed);
    }

    // exit reposition state cleanly
    public void Exit() { }
}