using System;
using UnityEngine;

/// <summary>
/// 스킬 효과의 기본 클래스
/// </summary>
[Serializable]
public abstract class SkillEffect
{
    // 효과명
    [SerializeField] private string m_effectName;

    /// <summary>
    /// 인스펙터 이름
    /// </summary>
    public string EffectName => m_effectName;
    public abstract BattleEffectResult Apply(BattleActionContext argContext);
}