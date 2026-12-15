/// <summary>
/// 스킬 사용 명령
/// </summary>
public sealed class SkillCommand : IBattleCommand
{
    /// <summary>
    /// 실행할 스킬
    /// </summary>
    private readonly SkillData m_skill;

    /// <summary>
    /// 예약한 스킬
    /// </summary>
    public SkillData IsSkill => m_skill;

    /// <summary>
    /// 스킬 연결
    /// </summary>
    /// <param name="argSkill">사용할 스킬</param>
    public SkillCommand(SkillData argSkill)
    {
        m_skill = argSkill;
    }

    /// <summary>
    /// 스킬 실행
    /// </summary>
    /// <param name="argContext">시전자와 대상</param>
    /// <returns>스킬에 등록된 효과별 판정 결과</returns>
    public BattleActionResolvedEvent Execute(BattleActionContext argContext)
    {
        return m_skill.Apply(argContext);
    }
}
