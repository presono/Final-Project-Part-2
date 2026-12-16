using System.Collections.Generic;
using UnityEngine;

public class PlayerPunchState : PlayerBaseState
{
    private float stateTimer;
    private readonly HashSet<Collider> hitTargets = new();

    public PlayerPunchState(PlayerStateMachine ctx) : base(ctx) { }

    // play punch feedback and reset hit tracking
    public override void Enter()
    {
        stateTimer = ctx.PunchDuration;
        hitTargets.Clear();
        ctx.PlayPunchFeedback();
        PerformPunchHitCheck();
    }

    // clear hit buffer on exit
    public override void Exit()
    {
        hitTargets.Clear();
    }

    // check active punch hitbox and return to move
    public override void Tick(float deltaTime)
    {
        PerformPunchHitCheck();

        stateTimer -= deltaTime;
        if (stateTimer <= 0f)
            ctx.SwitchState(ctx.MoveState);
    }

    // detect ghosts inside forward punch sphere
    private void PerformPunchHitCheck()
    {
        Vector3 hitOrigin = ctx.transform.position + ctx.transform.forward * (ctx.PunchRange * 0.6f);
        Collider[] hits = Physics.OverlapSphere(hitOrigin, ctx.PunchRadius, ctx.GhostLayer);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hitTargets.Contains(hits[i])) continue;
            hitTargets.Add(hits[i]);

            if (hits[i].TryGetComponent<IDamageable>(out var target))
            {
                Vector3 hitNormal = (hits[i].transform.position - ctx.transform.position).normalized;
                target.TakeHit(1f, hits[i].transform.position, hitNormal, 6f);
            }
        }
    }
}