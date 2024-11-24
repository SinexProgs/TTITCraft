namespace TTITCraft.GameStates;

public interface IGameState
{
    public void EnterState(IGameState previousState);
    public void ExitState(IGameState nextState);
    public void GlobalUpdate(float deltaTime);
    public void Update(float deltaTime);
    public void Render(float deltaTime);
    public void Unload();
}