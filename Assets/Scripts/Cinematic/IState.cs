public interface IState
{
    string Name { get; }
    void Enter();
    void Tick(float deltaTime);
    void Exit();
}