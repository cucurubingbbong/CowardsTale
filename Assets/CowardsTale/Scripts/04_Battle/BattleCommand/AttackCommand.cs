/// <summary>
/// 공격 커맨드
/// </summary>
public class AttackCommand : IBattleCommand
{
    public BattleActionResolvedEvent Execute(BattleActionContext argContext)
    {
        BattleEffectResult _effect = argContext.ResolveAttack(argContext.Actor.BaseAttack);
        return new BattleActionResolvedEvent(_effect);
    }
}