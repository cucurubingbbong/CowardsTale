using System;
using UnityEngine;

/// <summary>
/// 기본 공격과 무기 동작
/// </summary>
[Serializable]
public class AttackCommand : IBattleCommand
{
    /// <summary>
    /// 행동 이름
    /// </summary>
    [SerializeField] private string m_name = "휘두르기";

    /// <summary>
    /// 기본 공격력에 더할 한 타의 위력
    /// </summary>
    [SerializeField] private int m_bonus;

    /// <summary>
    /// 타격 횟수
    /// </summary>
    [SerializeField, Min(1)] private int m_hits = 1;

    /// <summary>
    /// 공격 가능한 거리(칸)
    /// </summary>
    [SerializeField, Min(1)] private int m_range = 9;

    /// <summary>
    /// 공격 후 적 슬롯에 더할 ATB
    /// </summary>
    [SerializeField, Min(0)] private int m_charge = 10;

    /// <summary>
    /// 행동 이름
    /// </summary>
    public string IsName => m_name;

    /// <summary>
    /// 공격 거리
    /// </summary>
    public int IsRange => m_range;

    /// <summary>
    /// 타격 횟수
    /// </summary>
    public int IsHits => m_hits;

    /// <summary>
    /// 적 ATB 증가량
    /// </summary>
    public int IsCharge => m_charge;

    /// <summary>
    /// 버프 적용 전 한 타의 위력
    /// </summary>
    /// <param name="argActor">공격자</param>
    /// <returns>최소 1</returns>
    public int IsPower(BattleUnit argActor) => Math.Max(1, argActor.IsBaseAttack + m_bonus);

    /// <summary>
    /// 첫 타에 합 판정 , 합에서 이기면 남은 타격 진행
    /// </summary>
    /// <param name="argContext">공격자와 선택한 적 슬롯</param>
    /// <returns>실제로 맞붙은 횟수만큼의 판정 결과</returns>
    public BattleActionResolvedEvent Execute(BattleActionContext argContext)
    {
        // 합에서 소비한 슬롯은 후속 타격과 다시 합을 하지 않음
        int _power = IsPower(argContext.IsActor);
        BattleEffectResult _first = argContext.ResolveAttack(_power);
        if (m_hits == 1 || !argContext.IsTarget.IsAlive
            || (_first.IsResult == BattleActionResult.Clash && _first.IsValue <= _first.IsCounterPower))
            return new BattleActionResolvedEvent(_first);

        // 한 행동으로 묶어 ATB와 행동권은 한 번만 정산
        BattleEffectResult[] _results = new BattleEffectResult[m_hits];
        _results[0] = _first;
        int _count = 1;
        while (_count < m_hits && argContext.IsTarget.IsAlive)
            _results[_count++] = argContext.ResolveAttack(_power);
        if (_count < m_hits) Array.Resize(ref _results, _count);
        return new BattleActionResolvedEvent(_first.IsResult, _results);
    }
}
