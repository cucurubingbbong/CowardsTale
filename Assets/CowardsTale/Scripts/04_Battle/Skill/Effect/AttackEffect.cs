using System;
using UnityEngine;

/// <summary>
/// 스킬 공격 효과
/// </summary>
[Serializable]
public sealed class AttackEffect : SkillEffect
{
    /// <summary>
    /// 버프 적용 전 위력
    /// </summary>
    [SerializeField, Min(0)] private int m_power = 10;

    /// <summary>
    /// 버프를 적용하기 전 표시 위력
    /// </summary>
    public int IsPower => m_power;

    /// <summary>
    /// 스킬 공격 판정
    /// </summary>
    /// <param name="argContext">시전자와 공격 대상</param>
    /// <returns>공격 판정과 실제 피해량</returns>
    public override BattleEffectResult Apply(BattleActionContext argContext)
    {
        return argContext.ResolveAttack(m_power, this);
    }
}
