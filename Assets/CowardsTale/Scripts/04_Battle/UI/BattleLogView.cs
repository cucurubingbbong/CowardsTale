using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// 최근 전투 기록과 합 구간 설명
/// </summary>
public sealed class BattleLogView : MonoBehaviour
{
    /// <summary>
    /// 시전자와 대상 구분
    /// </summary>
    [SerializeField] private BattleManager m_battle;

    /// <summary>
    /// 전투 기록 창
    /// </summary>
    [SerializeField] private GameObject m_panel;

    /// <summary>
    /// 최근 행동 목록
    /// </summary>
    [SerializeField] private TMP_Text m_text;

    /// <summary>
    /// 전투 조작 설명
    /// </summary>
    [SerializeField] private GameObject m_help;

    /// <summary>
    /// 이번 전투의 최근 여섯 행동
    /// </summary>
    private readonly Queue<string> m_records = new();

    /// <summary>
    /// 기록 시작
    /// </summary>
    private void OnEnable() => EventBus.Subscribe<BattleActionResolvedEvent>(Record);

    /// <summary>
    /// 기록 종료
    /// </summary>
    private void OnDisable() => EventBus.Unsubscribe<BattleActionResolvedEvent>(Record);

    /// <summary>
    /// 기록 열기와 닫기
    /// </summary>
    public void ToggleLog()
    {
        m_help.SetActive(false);
        m_panel.SetActive(!m_panel.activeSelf);
    }

    /// <summary>
    /// 도움말 열기와 닫기
    /// </summary>
    public void ToggleHelp()
    {
        m_panel.SetActive(false);
        m_help.SetActive(!m_help.activeSelf);
    }

    /// <summary>
    /// 실제 정산된 공격과 방어 기록
    /// </summary>
    /// <param name="argResult">행동 한 번의 효과 목록</param>
    private void Record(BattleActionResolvedEvent argResult)
    {
        if (argResult.IsEffects.Count == 0) return;
        // 연속 공격도 행동 하나로 기록
        BattleEffectResult _effect = argResult.IsMainEffect;
        BattleTurn _turn = m_battle.IsTurn;
        int _damage = argResult.IsDamage;

        // 플레이어와 맞붙은 적의 순서
        string _enemy = $"슬라임 {(char)('A' + _turn.IsTarget.IsEnemyIndex)}";
        // 적 행동이 끝나면 슬롯은 이미 다음 스킬로 변경된 상태
        string _skill = _effect.IsSource != null ? _effect.IsSource.IsEffectName : null;
        string _action = string.IsNullOrEmpty(_skill) ? "기본 공격" : _skill;
        string _line = _effect.IsResult switch
        {
            BattleActionResult.Guard => "파이  방어 준비",
            BattleActionResult.GuardedEnemyAttack => $"{_enemy}   {_action} 방어",
            BattleActionResult.EnemyAttack => $"{_enemy}   {_action}   파이 -{_damage}",
            BattleActionResult.Clash when _effect.IsClashDraw => $"{_enemy}와 합 무승부",
            BattleActionResult.Clash when _effect.IsClashLost => $"합 패배   파이 -{_damage}",
            BattleActionResult.Clash => $"합 승리   {_enemy} -{_damage}",
            _ => $"일방공격   {_enemy} -{_damage}"
        };
        if (m_records.Count == 6) m_records.Dequeue();
        m_records.Enqueue(_line);
        m_text.text = string.Join("\n", m_records);
    }
}
