using UnityEngine;

public class LungeAttackState : IState
{
    private readonly HunterGhostController ctx;
    private Vector3 lungeDirection;
    private float lungeTimer;
    private bool hasDealtDamage;

    public LungeAttackState(HunterGhostController ctx)
    {
        this.ctx = ctx;
    }

    // lock lunge direction and clear path
    public void Enter()
    {
        ctx.PathFollower.ClearPath();
        lungeTimer = ctx.LungeDuration;
        hasDealtDamage = false;

        if (ctx.Sensors.TargetPlayer != null)
        {
            Vector3 toPlayer = ctx.Sensors.TargetPlayer.position - ctx.transform.position;
            toPlayer.y = 0f;
            lungeDirection = toPlayer.sqrMagnitude > 0.01f ? toPlayer.normalized : ctx.transform.forward;
            ctx.transform.rotation = Quaternion.LookRotation(lungeDirection, Vector3.up);
        }
        else
        {
            lungeDirection = ctx.transform.forward;
        }
    }

    // lunge forward and apply hit damage
    public void Tick(float deltaTime)
    {
        float moveStep = ctx.LungeSpeed * deltaTime;
        // stop moving if obstacle is ahead
        if (!Physics.SphereCast(ctx.transform.position, 0.5f, lungeDirection, out _, moveStep + 0.3f, ctx.Sensors.ObstacleLayer))
        {
            ctx.transform.position += lungeDirection * moveStep;
        }

        if (!hasDealtDamage && ctx.Sensors.TargetPlayer != null)
        {
            float dist = Vector3.Distance(ctx.transform.position, ctx.Sensors.TargetPlayer.position);
            if (dist <= ctx.AttackRange + 0.5f && ctx.Sensors.TargetPlayer.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeHit(ctx.AttackDamage, ctx.Sensors.TargetPlayer.position, lungeDirection, 6f);
                hasDealtDamage = true;
            }
        }

        lungeTimer -= deltaTime;
        if (lungeTimer <= 0f)
        {
            ctx.StartAttackCooldown();
            ctx.StateMachine.ChangeState(ctx.Sensors.CanSeePlayer() ? ctx.HuntState : ctx.InvestigateState);
        }
    }

    // exit lunge attack state
    public void Exit() { }
}