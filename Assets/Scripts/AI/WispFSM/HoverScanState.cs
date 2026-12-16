using UnityEngine;

public class HoverScanState : IState
{
    private readonly WispGhostController ctx;
    private int hoverIndex;

    public HoverScanState(WispGhostController ctx)
    {
        this.ctx = ctx;
    }

    // move toward current hover point
    public void Enter()
    {
        ctx.ActiveHealTarget = null;

        if (ctx.HoverPoints != null && ctx.HoverPoints.Length > 0)
            ctx.PathFollower.RequestPathImmediate(ctx.HoverPoints[hoverIndex].position);
    }

    // scan for danger or injured allies
    public void Tick(float deltaTime)
    {
        if (ctx.IsPlayerTooClose())
        {
            ctx.StateMachine.ChangeState(ctx.FleeState);
            return;
        }

        GhostHealth injuredAlly = ctx.FindInjuredAlly();
        if (injuredAlly != null)
        {
            ctx.ActiveHealTarget = injuredAlly;
            ctx.StateMachine.ChangeState(ctx.RepositionState);
            return;
        }

        if (ctx.HoverPoints == null || ctx.HoverPoints.Length == 0) return;

        Transform targetPoint = ctx.HoverPoints[hoverIndex];
        Vector3 flatDiff = targetPoint.position - ctx.transform.position;
        flatDiff.y = 0f;

        // advance hover point using flat distance
        if (flatDiff.magnitude < 1.5f || !ctx.PathFollower.HasPath)
        {
            hoverIndex = (hoverIndex + 1) % ctx.HoverPoints.Length;
            targetPoint = ctx.HoverPoints[hoverIndex];
            ctx.PathFollower.RequestPathImmediate(targetPoint.position);
        }

        ctx.PathFollower.UpdatePath(targetPoint.position);
        ctx.PathFollower.FollowPath(ctx.HoverSpeed);
    }

    // exit hover scan state
    public void Exit() { }
}