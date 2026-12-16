using UnityEngine;

public class FleeState : IState
{
    private readonly WispGhostController ctx;

    public FleeState(WispGhostController ctx)
    {
        this.ctx = ctx;
    }

    // request immediate path away from player
    public void Enter()
    {
        ctx.PathFollower.RequestPathImmediate(ctx.GetFleePosition());
    }

    // flee until reaching safe distance
    public void Tick(float deltaTime)
    {
        if (ctx.Sensors.TargetPlayer == null)
        {
            ctx.StateMachine.ChangeState(ctx.HoverScanState);
            return;
        }

        float dist = Vector3.Distance(ctx.transform.position, ctx.Sensors.TargetPlayer.position);
        if (dist >= ctx.SafeDistance)
        {
            ctx.StateMachine.ChangeState(ctx.HoverScanState);
            return;
        }

        ctx.PathFollower.UpdatePath(ctx.GetFleePosition());
        ctx.PathFollower.FollowPath(ctx.FleeSpeed);
    }

    // exit flee state cleanly
    public void Exit() { }
}