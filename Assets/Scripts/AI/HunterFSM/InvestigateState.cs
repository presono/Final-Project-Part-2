using UnityEngine;

public class InvestigateState : IState
{
    private readonly HunterGhostController ctx;
    private Vector3 investigateTarget;
    private float waitTimer;

    public InvestigateState(HunterGhostController ctx)
    {
        this.ctx = ctx;
    }

    // set target and start moving
    public void Enter()
    {
        investigateTarget = ctx.Sensors.HasHeardNoise
            ? ctx.Sensors.LastNoisePosition
            : ctx.Sensors.LastKnownPlayerPosition;

        waitTimer = 2f;
        ctx.PathFollower.RequestPathImmediate(investigateTarget);
    }

    // move to target then return patrolling
    public void Tick(float deltaTime)
    {
        if (ctx.Sensors.CanSeePlayer())
        {
            ctx.Sensors.ClearNoise();
            ctx.StateMachine.ChangeState(ctx.HuntState);
            return;
        }

        ctx.PathFollower.FollowPath(ctx.InvestigateSpeed);

        if (Vector3.Distance(ctx.transform.position, investigateTarget) < 1.2f || !ctx.PathFollower.HasPath)
        {
            waitTimer -= deltaTime;
            if (waitTimer <= 0f)
            {
                ctx.Sensors.ClearNoise();
                ctx.StateMachine.ChangeState(ctx.PatrolState);
            }
        }
    }

    // clear noise flag on exit
    public void Exit()
    {
        ctx.Sensors.ClearNoise();
    }
}