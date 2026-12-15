/// <summary>
/// 방어 명령
/// </summary>
public class GuardCommand : IBattleCommand
{
    /// <summary>
    /// 방어 시작
    /// </summary>
    /// <param name="argContext">방어할 유닛 정보</param>
    /// <returns>방어 시작 결과</returns>
    public BattleActionResolvedEvent Execute(BattleActionContext argContext)
    {
        // 방어는 본인에게 적용
        BattleUnit _actor = argContext.IsActor;
        _actor.BeginGuard();

        return new BattleActionResolvedEvent(new BattleEffectResult(BattleActionResult.Guard, _actor, _actor));
    }
}
