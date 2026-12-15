using System;
using UnityEngine;

/// <summary>
/// 스킬 효과
/// </summary>
[Serializable]
public abstract class SkillEffect
{
    /// <summary>
    /// 효과 이름
    /// </summary>
    [SerializeField] private string m_effectName;

    /// <summary>
    /// 인스펙터에 표시할 이름
    /// </summary>
    public string IsEffectName => m_effectName;

    /// <summary>
    /// 스킬 효과 적용
    /// </summary>
    /// <param name="argContext">시전자와 대상</param>
    /// <returns>효과 판정 결과</returns>
    public abstract BattleEffectResult Apply(BattleActionContext argContext);
}
