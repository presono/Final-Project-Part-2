using UnityEngine;

public class HauntPatrolState : IState
{
    private readonly HunterGhostController ctx;
    private int patrolIndex;

    public HauntPatrolState(HunterGhostController ctx)
    {
        this.ctx = ctx;
    }

    // request path to current patrol point
    public void Enter()
    {
        if (ctx.PatrolPoints != null && ctx.PatrolPoints.Length > 0)
            ctx.PathFollower.RequestPathImmediate(ctx.PatrolPoints[patrolIndex].position);
    }

    // patrol waypoints and check sensors
    public void Tick(float deltaTime)
    {
        if (ctx.Sensors.CanSeePlayer())
        {
            ctx.StateMachine.ChangeState(ctx.HuntState);
            return;
        }

        if (ctx.Sensors.HasHeardNoise)
        {
            ctx.StateMachine.ChangeState(ctx.InvestigateState);
            return;
        }

        if (ctx.PatrolPoints == null || ctx.PatrolPoints.Length == 0) return;

        Transform targetPoint = ctx.PatrolPoints[patrolIndex];
        Vector3 flatDiff = targetPoint.position - ctx.transform.position;
        flatDiff.y = 0f;

        // advance waypoint using flat xz distance
        if (flatDiff.magnitude < 1.5f || !ctx.PathFollower.HasPath)
        {
            patrolIndex = (patrolIndex + 1) % ctx.PatrolPoints.Length;
            targetPoint = ctx.PatrolPoints[patrolIndex];
            ctx.PathFollower.RequestPathImmediate(targetPoint.position);
        }

        ctx.PathFollower.UpdatePath(targetPoint.position);
        ctx.PathFollower.FollowPath(ctx.PatrolSpeed);
    }

    // exit patrol state cleanly
    public void Exit() { }
}