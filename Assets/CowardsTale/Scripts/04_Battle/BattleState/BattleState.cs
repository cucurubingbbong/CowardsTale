public abstract class BattleState
{
    public static readonly BattleState Charging = new ChargingState();
    public static readonly BattleState PlayerInput = new PlayerInputState();
    public static readonly BattleState Resolving = new ResolvingState();

    public virtual void Tick(BattleManager battle, float deltaTime) { }
    public virtual void Submit(BattleManager battle, IBattleCommand command) { }
}