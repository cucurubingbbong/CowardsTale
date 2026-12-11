using TMPro;
using UnityEngine;
using Slider = UnityEngine.UI.Slider;

/// <summary>
/// 전투 상태와 유닛 위치 표시
/// </summary>
public sealed class BattleStatusView : MonoBehaviour
{
    /// <summary>현재 전투</summary>
    [SerializeField] private BattleManager m_battleManager;

    /// <summary>행동 패널의 적 ATB</summary>
    [SerializeField] private Slider m_enemyAtbSlider;

    /// <summary>적 발밑의 ATB</summary>
    [SerializeField] private Slider m_enemyFootAtbSlider;

    /// <summary>적 ATB 수치</summary>
    [SerializeField] private TMP_Text m_enemyAtbText;

    /// <summary>남은 행동 횟수</summary>
    [SerializeField] private TMP_Text m_remainingActionsText;

    /// <summary>행동 버튼 입력 영역</summary>
    [SerializeField] private CanvasGroup m_actionButtons;

    /// <summary>기본 공격 판정 표시</summary>
    [SerializeField] private TMP_Text m_attackModeText;

    /// <summary>강타 판정 표시</summary>
    [SerializeField] private TMP_Text m_skillModeText;

    /// <summary>버프를 반영한 플레이어 공격력</summary>
    [SerializeField] private TMP_Text m_playerAttackText;

    /// <summary>버프를 반영한 플레이어 방어력</summary>
    [SerializeField] private TMP_Text m_playerDefenseText;

    /// <summary>미니 격자의 기준이 되는 전장 범위</summary>
    [SerializeField] private BoxCollider m_mapPlane;

    /// <summary>전장의 플레이어 위치</summary>
    [SerializeField] private Transform m_player;

    /// <summary>전장의 적 위치</summary>
    [SerializeField] private Transform m_enemy;

    /// <summary>미니 격자의 플레이어 표식</summary>
    [SerializeField] private RectTransform m_playerMarker;

    /// <summary>미니 격자의 적 표식</summary>
    [SerializeField] private RectTransform m_enemyMarker;

    /// <summary>마지막으로 표시한 적 ATB 정수부</summary>
    private int m_lastEnemyAtb = -1;

    /// <summary>마지막으로 표시한 남은 행동 횟수</summary>
    private int m_lastRemainingActions = -1;

    /// <summary>마지막으로 표시한 공격력</summary>
    private int m_lastAttack = int.MinValue;

    /// <summary>마지막으로 표시한 방어력</summary>
    private int m_lastDefense = int.MinValue;

    /// <summary>전투 진행 후 HUD 갱신</summary>
    private void LateUpdate()
    {
        // 두 게이지가 공유하는 현재 충전량
        float _atb = m_battleManager.EnemyAtb;
        m_enemyAtbSlider.SetValueWithoutNotify(_atb);
        m_enemyFootAtbSlider.SetValueWithoutNotify(_atb);

        // 다음 판정 경계를 넘기 전까지 정수부만 표시
        int _wholeAtb = Mathf.FloorToInt(_atb);
        if (m_lastEnemyAtb != _wholeAtb)
        {
            m_lastEnemyAtb = _wholeAtb;
            m_enemyAtbText.SetText("적 ATB  {0} / {1}", _wholeAtb, BattleTurn.MaxAtb);
        }

        RefreshNumber(m_remainingActionsText, "남은 행동 {0}회", m_battleManager.RemainingActions, ref m_lastRemainingActions);
        if (m_actionButtons.interactable != m_battleManager.CanChoose)
            m_actionButtons.interactable = m_battleManager.CanChoose;

        // 기본 공격과 강타의 공통 판정
        string _mode = m_battleManager.CanClash ? "합" : "일방공격";
        if (m_attackModeText.text != _mode || m_skillModeText.text != _mode)
        {
            m_attackModeText.SetText(_mode);
            m_skillModeText.SetText(_mode);
        }

        // 현재 플레이어의 전투 능력치
        BattleUnit _player = m_battleManager.Turn.Player;
        RefreshNumber(m_playerAttackText, "{0}", _player.GetAttackPower(_player.BaseAttack), ref m_lastAttack);
        RefreshNumber(m_playerDefenseText, "{0}", _player.Defense, ref m_lastDefense);

        // 전장 바닥의 월드 XZ 범위
        Bounds _bounds = m_mapPlane.bounds;
        PlaceMarker(m_playerMarker, m_player.position, _bounds);
        PlaceMarker(m_enemyMarker, m_enemy.position, _bounds);
    }

    /// <summary>바뀐 수치만 표시</summary>
    /// <param name="argText">표시 대상</param>
    /// <param name="argFormat">수치 표시 형식</param>
    /// <param name="argValue">현재 수치</param>
    /// <param name="argPrevious">직전에 표시한 수치</param>
    private static void RefreshNumber(TMP_Text argText, string argFormat, int argValue, ref int argPrevious)
    {
        if (argValue == argPrevious) return;

        argPrevious = argValue;
        argText.SetText(argFormat, argValue);
    }

    /// <summary>월드 XZ 위치를 격자 범위 안에 표시</summary>
    /// <param name="argMarker">유닛 표식</param>
    /// <param name="argPosition">유닛의 월드 좌표</param>
    /// <param name="argBounds">전장 바닥의 월드 범위</param>
    private static void PlaceMarker(RectTransform argMarker, Vector3 argPosition, Bounds argBounds)
    {
        // 격자 왼쪽 아래 기준 0~1 좌표
        Vector2 _anchor = new Vector2(
            Mathf.InverseLerp(argBounds.min.x, argBounds.max.x, argPosition.x),
            Mathf.InverseLerp(argBounds.min.z, argBounds.max.z, argPosition.z));
        if (argMarker.anchorMin == _anchor && argMarker.anchorMax == _anchor) return;

        argMarker.anchorMin = _anchor;
        argMarker.anchorMax = _anchor;
    }
}
