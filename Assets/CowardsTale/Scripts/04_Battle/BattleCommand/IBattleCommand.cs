/// <summary>
/// 전투 행동 명령
/// </summary>
public interface IBattleCommand
{
    /// <summary>
    /// 전투 행동 실행
    /// </summary>
    /// <param name="argContext">시전자와 대상</param>
    /// <returns>행동 결과와 효과별 판정</returns>
    BattleActionResolvedEvent Execute(BattleActionContext argContext);
}