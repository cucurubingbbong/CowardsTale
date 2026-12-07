public class PlayerInputState : BattleState
{
    public override void Submit(BattleManager battle, IBattleCommand command)
    {
        battle.ResolvePlayerAction(command);
    }
}