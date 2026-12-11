/// <summary>
/// 방어 커맨드
/// </summary>
public class GuardCommand : IBattleCommand
{
    public BattleActionResolvedEvent Execute(BattleActionContext argContext)
    {
        BattleUnit _actor = argContext.Actor;
        _actor.BeginGuard();

        return new BattleActionResolvedEvent(new BattleEffectResult(BattleActionResult.Guard, _actor, _actor));
    }
}