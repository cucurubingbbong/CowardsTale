using System;
using UnityEngine;

/// <summary>
/// 선택된 상대에게 지정한 위력으로 공격함
/// </summary>
[Serializable]
public sealed class AttackEffect : SkillEffect
{
    // 공격력 버프가 적용되기 전 스킬 위력
    [SerializeField, Min(0)] private int m_power = 10;

    /// <summary>
    /// 버프를 적용하기 전 표시 위력
    /// </summary>
    public int IsPower => m_power;

    public override BattleEffectResult Apply(BattleActionContext argContext)
    {
        return argContext.ResolveAttack(m_power, this);
    }
}
