using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 스킬 SOJ
/// </summary>
[CreateAssetMenu(menuName = "Skill/Skills/Skill", fileName = "Skill")]
public sealed class SkillData : ScriptableObject
{
    // 스킬명
    [SerializeField] private string m_skillName;

    // 효과 목록
    [SerializeReference, SubclassSelector]
    private List<SkillEffect> m_effects = new();

    // 스킬의 표시명
    public string SkillName => m_skillName;

    /// <summary>
    /// 스킬의 효과가 작동할수 있는지
    /// </summary>
    public bool IsConfigured => m_effects.Count > 0 && !m_effects.Contains(null);

    /// <summary>
    /// 효과적용
    /// </summary>
    /// <param name="argContext">전투 요청 컨텍스트</param>
    /// <returns></returns>
    public BattleActionResolvedEvent Apply(BattleActionContext argContext)
    {
        BattleEffectResult[] _results = new BattleEffectResult[m_effects.Count];

        for (int _index = 0; _index < m_effects.Count; _index++) _results[_index] = m_effects[_index].Apply(argContext);

        return new BattleActionResolvedEvent(BattleActionResult.SkillUsed, _results);
    }
}