using UnityEngine;

public class MendSpiritState : IState
{
    private readonly WispGhostController ctx;

    public MendSpiritState(WispGhostController ctx)
    {
        this.ctx = ctx;
    }

    // stop moving to channel heal
    public void Enter()
    {
        ctx.PathFollower.ClearPath();
    }

    // heal ally while staying in range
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
        if (dist > ctx.HealRange + 1f)
        {
            ctx.StateMachine.ChangeState(ctx.RepositionState);
            return;
        }

        Vector3 toAlly = ctx.ActiveHealTarget.transform.position - ctx.transform.position;
        toAlly.y = 0f;
        if (toAlly.sqrMagnitude > 0.01f)
            ctx.transform.rotation = Quaternion.Slerp(ctx.transform.rotation, Quaternion.LookRotation(toAlly), 8f * deltaTime);

        ctx.ActiveHealTarget.Heal(ctx.HealRate * deltaTime);
    }

    // exit mend spirit state
    public void Exit() { }
}