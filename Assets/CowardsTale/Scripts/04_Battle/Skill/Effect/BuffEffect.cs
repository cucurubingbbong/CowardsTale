using System;
using UnityEngine;

/// <summary>
/// 능력치 증가 효과
/// </summary>
[Serializable]
public sealed class BuffEffect : SkillEffect
{
    /// <summary>
    /// 버프 적용 대상
    /// </summary>
    [SerializeField] private SkillTargetType m_target = SkillTargetType.Self;

    /// <summary>
    /// 변경할 능력치
    /// </summary>
    [SerializeField] private BuffStatType m_stat = BuffStatType.Attack;

    /// <summary>
    /// 능력치 증가량
    /// </summary>
    [SerializeField, Min(1)] private int m_bonus = 5;

    /// <summary>
    /// 버프 해제 조건
    /// </summary>
    [SerializeField] private BuffDurationType m_duration = BuffDurationType.UntilNextAttack;

    /// <summary>
    /// 유닛 기준 지속 턴 수
    /// </summary>
    [SerializeField, Min(1)] private int m_turnCount = 1;

    /// <summary>
    /// 슬롯에 표시할 능력치 , 적용량과 지속 시간
    /// </summary>
    public string IsDescription
    {
        get
        {
            // 버프 대상의 행동 기준
            string _stat = m_stat switch
            {
                BuffStatType.Attack => "공격력",
                BuffStatType.Defense => "방어력",
                _ => "속도"
            };
            return m_duration switch
            {
                BuffDurationType.UntilNextAttack when m_stat == BuffStatType.Attack => $"다음 공격 위력 +{m_bonus}",
                BuffDurationType.UntilNextAttack => $"다음 공격까지 {_stat} +{m_bonus}",
                BuffDurationType.OwnerTurns => $"{m_turnCount}턴 동안 {_stat} +{m_bonus}",
                _ => $"전투 종료까지 {_stat} +{m_bonus}"
            };
        }
    }

    /// <summary>
    /// 버프 적용
    /// </summary>
    /// <param name="argContext">시전자와 상대</param>
    /// <returns>버프를 받은 유닛과 실제 증가량</returns>
    public override BattleEffectResult Apply(BattleActionContext argContext)
    {
        // 버프 대상과 실제 적용량
        BattleUnit _receiver = m_target == SkillTargetType.Self ? argContext.IsActor : argContext.IsTarget;

        int _applied = _receiver.IsBuffs.AddBuff(m_stat, m_bonus, m_duration, m_turnCount);

        return new BattleEffectResult(BattleActionResult.BuffApplied, argContext.IsActor, _receiver, _applied, this);
    }
}
