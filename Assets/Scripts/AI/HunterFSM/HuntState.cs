using UnityEngine;

public class HuntState : IState
{
    private readonly HunterGhostController ctx;
    private float loseSightTimer;

    public HuntState(HunterGhostController ctx)
    {
        this.ctx = ctx;
    }

    // reset sight timer on hunt start
    public void Enter()
    {
        loseSightTimer = ctx.LoseSightTime;
    }

    // chase player or transition to attack
    public void Tick(float deltaTime)
    {
        if (ctx.Sensors.TargetPlayer == null)
        {
            ctx.StateMachine.ChangeState(ctx.PatrolState);
            return;
        }

        if (ctx.Sensors.CanSeePlayer())
        {
            loseSightTimer = ctx.LoseSightTime;
        }
        else
        {
            loseSightTimer -= deltaTime;
            if (loseSightTimer <= 0f)
            {
                ctx.StateMachine.ChangeState(ctx.InvestigateState);
                return;
            }
        }

        float distToPlayer = Vector3.Distance(ctx.transform.position, ctx.Sensors.TargetPlayer.position);
        if (distToPlayer <= ctx.AttackRange && ctx.CanAttack)
        {
            ctx.StateMachine.ChangeState(ctx.LungeState);
            return;
        }

        ctx.PathFollower.UpdatePath(ctx.GetHuntTargetPosition());
        ctx.PathFollower.FollowPath(ctx.HuntSpeed);
    }

    // exit hunt state cleanly
    public void Exit() { }
}