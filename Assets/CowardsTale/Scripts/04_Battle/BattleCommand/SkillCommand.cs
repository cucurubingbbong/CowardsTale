/// <summary>
/// 지정된 스킬 에셋을 전투 행동 한 번으로 실행합니다.
/// </summary>
public sealed class SkillCommand : IBattleCommand
{
    // 시전자와 무관하게 재사용할 스킬 에셋
    private readonly SkillData m_skill;

    /// <summary>
    /// 예약한 스킬의 거리와 마나 확인용
    /// </summary>
    public SkillData IsSkill => m_skill;

    /// <summary>
    /// 실행할 스킬을 연결합니다.
    /// </summary>
    /// <param name="argSkill">이 커맨드에서 실행할 스킬입니다.</param>
    public SkillCommand(SkillData argSkill)
    {
        m_skill = argSkill;
    }
    public BattleActionResolvedEvent Execute(BattleActionContext argContext)
    {
        return m_skill.Apply(argContext);
    }
}
