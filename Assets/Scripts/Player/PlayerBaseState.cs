public abstract class PlayerBaseState
{
    protected PlayerStateMachine ctx;

    public PlayerBaseState(PlayerStateMachine ctx)
    {
        this.ctx = ctx;
    }

    // run setup when entering state
    public abstract void Enter();

    // run frame logic while in state
    public abstract void Tick(float deltaTime);

    // run cleanup when exiting state
    public abstract void Exit();
}