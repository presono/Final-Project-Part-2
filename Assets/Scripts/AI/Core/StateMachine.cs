public class StateMachine
{
    public IState CurrentState { get; private set; }
    public string CurrentStateName => CurrentState != null ? CurrentState.GetType().Name : "None";

    // switch cleanly to new state
    public void ChangeState(IState newState)
    {
        if (newState == null || CurrentState == newState) return;

        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }

    // update active state each frame
    public void Tick(float deltaTime)
    {
        CurrentState?.Tick(deltaTime);
    }
}