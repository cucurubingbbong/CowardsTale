using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 스킬 이름과 소모량 , 효과 목록
/// </summary>
[CreateAssetMenu(menuName = "Skill/Skills/Skill", fileName = "Skill")]
public sealed class SkillData : ScriptableObject
{
    /// <summary>
    /// 스킬 이름
    /// </summary>
    [SerializeField] private string m_skillName;

    /// <summary>
    /// 플레이어가 사용할 때 소모할 마나
    /// </summary>
    [SerializeField, Min(0)] private int m_manaCost;

    /// <summary>
    /// 사용 거리(칸) , 0은 제한 없음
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
    /// 첫 공격 효과의 위력 , 공격 효과가 없으면 0
    /// </summary>
    public int IsPower => m_effects.Find(argEffect => argEffect is AttackEffect) is AttackEffect _attack
        ? _attack.IsPower : 0;

    /// <summary>
    /// 실행 순서별 스킬 효과
    /// </summary>
    [SerializeReference, SubclassSelector]
    private List<SkillEffect> m_effects = new();

    /// <summary>
    /// 화면에 표시할 스킬 이름
    /// </summary>
    public string IsSkillName => m_skillName;

    /// <summary>
    /// 등록한 효과를 모두 실행할 수 있는지
    /// </summary>
    public bool IsConfigured => m_effects.Count > 0 && !m_effects.Contains(null);

    /// <summary>
    /// 슬롯에 표시할 공격 후 버프
    /// </summary>
    public string IsBuffInfo
    {
        get
        {
            // 첫 공격 뒤에 붙은 효과만 표시
            for (int _i = 1; _i < m_effects.Count; _i++)
                if (m_effects[_i] is BuffEffect _buff) return _buff.IsDescription;
            return string.Empty;
        }
    }

    /// <summary>
    /// 합에서 이미 정산한 공격을 제외하고 후속 버프 적용
    /// </summary>
    /// <param name="argContext">합에서 이긴 적 기준의 행동 정보</param>
    internal void ApplyAfterAttack(BattleActionContext argContext)
    {
        for (int _i = 1; _i < m_effects.Count; _i++)
            if (m_effects[_i] is BuffEffect _buff) _buff.Apply(argContext);
    }

    /// <summary>
    /// 등록 순서대로 스킬 효과 적용
    /// </summary>
    /// <param name="argContext">시전자와 대상</param>
    /// <returns>스킬 사용 결과와 효과별 판정</returns>
    public BattleActionResolvedEvent Apply(BattleActionContext argContext)
    {
        // 등록 순서와 같은 위치에 판정 결과 저장
        BattleEffectResult[] _results = new BattleEffectResult[m_effects.Count];

        for (int _index = 0; _index < m_effects.Count; _index++)
        {
            _results[_index] = m_effects[_index].Apply(argContext);
        }

        return new BattleActionResolvedEvent(BattleActionResult.SkillUsed, _results);
    }
}
