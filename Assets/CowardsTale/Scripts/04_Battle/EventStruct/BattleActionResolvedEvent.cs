using System;
using System.Collections.Generic;

/// <summary>
/// 전투 행동 처리 완료 이벤트
/// </summary>
public readonly struct BattleActionResolvedEvent
{
    /// <summary>
    /// 행동 결과
    /// </summary>
    public BattleActionResult IsResult { get; }

    /// <summary>
    /// 실행 순서별 효과 판정
    /// </summary>
    public IReadOnlyList<BattleEffectResult> IsEffects { get; }

    /// <summary>
    /// 연출과 기록에 쓸 효과 , 합 우선
    /// </summary>
    public BattleEffectResult IsMainEffect { get; }

    /// <summary>
    /// 행동 한 번으로 깎인 체력 합계
    /// </summary>
    public int IsDamage { get; }

    /// <summary>
    /// 단일 효과의 행동 결과
    /// </summary>
    /// <param name="argEffect">실행한 효과</param>
    public BattleActionResolvedEvent(BattleEffectResult argEffect)
        : this(argEffect.IsResult, new[] { argEffect })
    {
    }

    /// <summary>
    /// 여러 효과의 행동 결과
    /// </summary>
    /// <param name="argResult">행동 전체의 결과</param>
    /// <param name="argEffects">실행 순서로 기록한 효과</param>
    public BattleActionResolvedEvent(
        BattleActionResult argResult, BattleEffectResult[] argEffects)
    {
        IsResult = argResult;
        IsEffects = Array.AsReadOnly(argEffects);

        // 버프 다음에 공격이 있으면 공격 기준으로 표시
        IsMainEffect = argEffects.Length > 0 ? argEffects[0] : default;
        IsDamage = 0;
        foreach (BattleEffectResult _effect in argEffects)
        {
            IsDamage += _effect.IsDamage;
            if (_effect.IsResult == BattleActionResult.Clash || IsMainEffect.IsResult == BattleActionResult.BuffApplied)
                IsMainEffect = _effect;
        }
    }
}
