using UnityEngine;

public class PlayerDashState : PlayerBaseState
{
    private float dashTimer;
    private Vector3 dashDirection;

    public PlayerDashState(PlayerStateMachine ctx) : base(ctx) { }

    // lock dash direction and trigger feedback
    public override void Enter()
    {
        dashTimer = ctx.DashDuration;
        ctx.StartDashCooldown();
        ctx.PlayDashFeedback();

        Vector2 moveInput = ctx.MoveInput;
        Vector3 inputDir = GetCameraRelativeDirection(moveInput);
        dashDirection = inputDir.sqrMagnitude > 0.01f ? inputDir.normalized : ctx.transform.forward;
        ctx.transform.rotation = Quaternion.LookRotation(dashDirection, Vector3.up);
    }

    // exit dash state
    public override void Exit() { }

    // move rapidly along dash direction until timer ends
    public override void Tick(float deltaTime)
    {
        Vector3 velocity = dashDirection * ctx.DashSpeed + Vector3.down * 9.81f;
        ctx.Controller.Move(velocity * deltaTime);

        dashTimer -= deltaTime;
        if (dashTimer <= 0f)
            ctx.SwitchState(ctx.MoveState);
    }

    // convert input relative to main camera
    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        Camera cam = Camera.main;
        if (cam == null) return new Vector3(input.x, 0f, input.y);

        Vector3 forward = cam.transform.forward;
        Vector3 right = cam.transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        return forward * input.y + right * input.x;
    }
}