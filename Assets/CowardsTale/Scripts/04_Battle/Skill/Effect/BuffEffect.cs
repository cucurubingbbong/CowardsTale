using System;
using UnityEngine;

/// <summary>
/// 능력치 버프 부여함
/// </summary>
[Serializable]
public sealed class BuffEffect : SkillEffect
{
    [SerializeField] private SkillTargetType m_target = SkillTargetType.Self;

    // 버프로 올릴 능력치
    [SerializeField] private BuffStatType m_stat = BuffStatType.Attack;

    // 해당 능력치에 더할 수치
    [SerializeField, Min(1)] private int m_bonus = 5;

    // 버프를 해제할 기준
    [SerializeField] private BuffDurationType m_duration = BuffDurationType.UntilNextAttack;

    [SerializeField, Min(1)] private int m_turnCount = 1;
    public override BattleEffectResult Apply(BattleActionContext argContext)
    {
        BattleUnit _receiver = m_target == SkillTargetType.Self ? argContext.Actor : argContext.Target;

        int _applied = _receiver.Buffs.AddBuff(m_stat, m_bonus, m_duration, m_turnCount);

        return new BattleEffectResult(BattleActionResult.BuffApplied,argContext.Actor,_receiver,_applied,this);
    }
}