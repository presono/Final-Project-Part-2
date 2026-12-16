using UnityEngine;

public class PlayerMoveState : PlayerBaseState
{
    public PlayerMoveState(PlayerStateMachine ctx) : base(ctx) { }

    // enter normal movement state
    public override void Enter() { }

    // exit normal movement state
    public override void Exit() { }

    // handle movement, dash, punch, teleport, and stun
    public override void Tick(float deltaTime)
    {
        if (ctx.AttackTriggered && ctx.TryConsumePunchCharge())
        {
            ctx.SwitchState(ctx.PunchState);
            return;
        }

        if (ctx.DashTriggered && ctx.CanDash)
        {
            ctx.SwitchState(ctx.DashState);
            return;
        }

        if (ctx.StunTriggered)
        {
            ctx.TryActivateStun();
        }

        Vector2 moveInput = ctx.MoveInput;
        Vector3 moveDir = GetCameraRelativeDirection(moveInput);

        if (moveDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            ctx.transform.rotation = Quaternion.Slerp(ctx.transform.rotation, targetRot, 18f * deltaTime);
        }

        Vector3 velocity = moveDir * ctx.MoveSpeed + Vector3.down * 9.81f;
        ctx.Controller.Move(velocity * deltaTime);
    }

    // convert input relative to main camera
    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Vector3 fallback = new Vector3(input.x, 0f, input.y);
            return fallback.sqrMagnitude > 1f ? fallback.normalized : fallback;
        }

        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 dir = forward * input.y + right * input.x;
        return dir.sqrMagnitude > 1f ? dir.normalized : dir;
    }
}