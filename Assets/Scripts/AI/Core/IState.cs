public interface IState
{
    // run logic on state enter
    void Enter();

    // run logic every frame
    void Tick(float deltaTime);

    // run logic on state exit
    void Exit();
}