namespace TTITCraft.GameStates;

public interface IGameState
{
    public void EnterState();
    public void ExitState();
    public void Update(float deltaTime);
    public void Draw(float deltaTime);
}