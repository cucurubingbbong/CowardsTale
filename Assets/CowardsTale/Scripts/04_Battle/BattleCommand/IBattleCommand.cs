/// <summary>
/// 행동 커맨드
/// </summary>
public interface IBattleCommand
{
    /// <summary>
    /// 전달 받은 시전자와 타겟으로 행동 실행
    /// </summary>
    /// <param name="argContext">실행 정보</param>
    /// <returns></returns>
    BattleActionResolvedEvent Execute(BattleActionContext argContext);
}