using System;
using TMPro;
using UnityEngine;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

/// <summary>
/// 전투 수첩의 유닛 정보와 슬롯별 충전량
/// </summary>
public sealed class BattleInspectView : MonoBehaviour
{
    /// <summary>
    /// 체력 , 마나 또는 ATB 한 줄
    /// </summary>
    [Serializable]
    private class Gauge
    {
        /// <summary>
        /// 항목 또는 슬롯 이름
        /// </summary>
        [SerializeField] internal TMP_Text m_name;

        /// <summary>
        /// 현재 줄에 표시 중인 적 기술
        /// </summary>
        internal string m_skill;

        /// <summary>
        /// 현재 수치와 최대치
        /// </summary>
        [SerializeField] private TMP_Text m_value;

        /// <summary>
        /// 현재 충전량
        /// </summary>
        [SerializeField] internal Image m_fill;

        /// <summary>
        /// 수치와 막대 갱신
        /// </summary>
        /// <param name="argValue">현재 수치</param>
        /// <param name="argMax">최대치</param>
        internal void Repaint(float argValue, float argMax)
        {
            m_value.SetText("{0} / {1}", Mathf.FloorToInt(argValue), argMax);
            m_fill.fillAmount = argMax > 0f ? argValue / argMax : 0f;
        }
    }

    /// <summary>
    /// 카메라 전환에 맞춰 표시할 종이
    /// </summary>
    [SerializeField] private CanvasGroup m_paper;

    /// <summary>
    /// 수첩의 이름표
    /// </summary>
    [SerializeField] private TMP_Text m_name;

    /// <summary>
    /// 플레이어 기준 거리
    /// </summary>
    [SerializeField] private TMP_Text m_distance;

    /// <summary>
    /// 버프가 적용된 공격력
    /// </summary>
    [SerializeField] private TMP_Text m_power;

    /// <summary>
    /// 버프가 적용된 방어력
    /// </summary>
    [SerializeField] private TMP_Text m_defense;

    /// <summary>
    /// 현재 체력
    /// </summary>
    [SerializeField] private Gauge m_hp;

    /// <summary>
    /// 플레이어는 마나와 ATB , 적은 두 슬롯의 ATB
    /// </summary>
    [SerializeField] private Gauge[] m_rows;

    /// <summary>
    /// 첫 줄의 합 구간과 행동 시점
    /// </summary>
    [SerializeField] private GameObject m_marks;

    /// <summary>
    /// 마나 막대 색상
    /// </summary>
    [SerializeField] private Color m_mana;

    /// <summary>
    /// 공격과 스킬 메뉴에서만 사용하는 슬롯 버튼
    /// </summary>
    [SerializeField] private Button[] m_slots;

    /// <summary>
    /// 공격을 지정한 줄의 표시
    /// </summary>
    [SerializeField] private Image[] m_selected;

    /// <summary>
    /// 표시 중인 적의 첫 슬롯 번호 , 플레이어는 -1
    /// </summary>
    public int IsFirstSlot { get; private set; }

    /// <summary>
    /// 선택한 유닛 맞은편에 정보 창 표시
    /// </summary>
    /// <param name="argTurn">현재 전투</param>
    /// <param name="argName">전장 표시명</param>
    /// <param name="argFirst">첫 슬롯 번호 , 플레이어는 -1</param>
    /// <param name="argBook">하단 수첩이 열려 있는지</param>
    public void Show(BattleTurn argTurn, string argName, int argFirst, bool argBook)
    {
        IsFirstSlot = argFirst;
        foreach (Gauge _row in m_rows) _row.m_skill = null;
        // 적의 두 슬롯은 체력과 능력치 공유
        bool _player = argFirst < 0;
        BattleUnit _unit = _player ? argTurn.IsPlayerUnit : argTurn.IsSlots[argFirst].IsOwner;
        m_name.text = argName;
        m_distance.text = _player ? "플레이어" : $"거리  {argTurn.IsDistance(_unit)}칸";
        m_power.SetText(_player ? "공격력   {0}" : "기본 위력   {0}", _unit.IsAttackPower(_unit.IsBaseAttack));
        m_defense.SetText("방어력   {0}", _unit.IsDefense);
        m_hp.Repaint(_unit.IsHp, _unit.IsMaxHp);
        m_rows[0].m_fill.color = _player ? m_mana : m_rows[1].m_fill.color;
        m_marks.SetActive(!_player);
        if (_player)
        {
            m_rows[0].m_name.text = "마나";
            m_rows[0].Repaint(_unit.IsMana, _unit.IsMaxMana);
            m_rows[1].m_name.text = "ATB";
        }

        // 수첩을 펼치면 위쪽 전장의 가운데 정렬
        RectTransform _paper = (RectTransform)transform;
        _paper.anchorMin = _paper.anchorMax = new Vector2(_player ? .75f : .25f, argBook ? .69f : .5f);
        gameObject.SetActive(true);
        FitPaper();
    }

    /// <summary>
    /// 카메라가 대상에 가까워질 때 정보 창 표시
    /// </summary>
    /// <param name="argBlend">조사 카메라 전환 비율</param>
    public void Reveal(float argBlend)
    {
        m_paper.alpha = Mathf.InverseLerp(0f, .75f, argBlend);
    }

    /// <summary>
    /// 창 크기가 바뀌면 수첩과 겹치지 않게 조절
    /// </summary>
    public void FitPaper()
    {
        // 캔버스 기준 종이 한 장이 차지할 최대 크기
        RectTransform _paper = (RectTransform)transform;
        Rect _screen = ((RectTransform)_paper.parent).rect;
        float _scale = Mathf.Min(_screen.width * .43f / _paper.rect.width, _screen.height * .43f / _paper.rect.height);
        _paper.localScale = Vector3.one * Mathf.Clamp01(_scale);
    }

    /// <summary>
    /// 현재 ATB 갱신과 선택한 슬롯 강조
    /// </summary>
    /// <param name="argTurn">현재 전투</param>
    /// <param name="argSlots">전장 슬롯 표시 순서</param>
    /// <param name="argAiming">공격 대상을 지정할 수 있는지</param>
    public void Repaint(BattleTurn argTurn, BattleSlotView[] argSlots, bool argAiming)
    {
        // 플레이어의 두 번째 줄은 현재 ATB
        bool _player = IsFirstSlot < 0;
        if (_player) m_rows[1].Repaint(argTurn.IsPlayerAtb, BattleTurn.m_maxAtb);
        for (int _i = 0; _i < m_rows.Length; _i++)
        {
            // 선택 가능한 적 슬롯에만 클릭 허용
            int _index = IsFirstSlot + _i;
            bool _pick = !_player && argAiming;
            m_slots[_i].interactable = _pick;
            m_selected[_i].enabled = _pick && argTurn.IsSlots[_index] == argTurn.IsTarget;
            if (_player) continue;
            // 공격 대상 선택 중에는 예약 이후의 행동 표시
            BattleSlot _slot = argTurn.IsSlots[_index];
            string _skill = _slot.IsOwner.IsAlive ? _slot.IsName : "행동 취소";
            if (m_rows[_i].m_skill != _skill)
            {
                m_rows[_i].m_skill = _skill;
                m_rows[_i].m_name.text = $"{argSlots[_index].IsName}   {_skill}";
            }
            m_rows[_i].Repaint(_slot.IsAtb, BattleTurn.m_maxAtb);
        }
    }
}
