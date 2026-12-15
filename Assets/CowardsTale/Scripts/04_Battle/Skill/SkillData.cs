using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 스킬 이름과 소모량, 효과 목록
/// </summary>
[CreateAssetMenu(menuName = "Skill/Skills/Skill", fileName = "Skill")]
public sealed class SkillData : ScriptableObject
{
    // 스킬명
    [SerializeField] private string m_skillName;

    /// <summary>
    /// 플레이어가 사용할 때 소모할 마나
    /// </summary>
    [SerializeField, Min(0)] private int m_manaCost;

    /// <summary>
    /// 사용 거리(칸), 0은 제한 없음
    /// </summary>
    [SerializeField, Min(0)] private int m_range;

    /// <summary>
    /// 필요한 마나
    /// </summary>
    public int IsManaCost => m_manaCost;

    /// <summary>
    /// 최대 거리
    /// </summary>
    public int IsRange => m_range;

    /// <summary>
    /// 첫 공격 효과의 기본 위력
    /// </summary>
    public int IsPower => m_effects.Find(argEffect => argEffect is AttackEffect) is AttackEffect _attack
        ? _attack.IsPower : 0;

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
    /// <returns>스킬에 등록된 순서의 효과 결과</returns>
    public BattleActionResolvedEvent Apply(BattleActionContext argContext)
    {
        BattleEffectResult[] _results = new BattleEffectResult[m_effects.Count];

        for (int _index = 0; _index < m_effects.Count; _index++) _results[_index] = m_effects[_index].Apply(argContext);

        return new BattleActionResolvedEvent(BattleActionResult.SkillUsed, _results);
    }
}
