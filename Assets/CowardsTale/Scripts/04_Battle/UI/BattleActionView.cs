using System;
using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

/// <summary>
/// 전투 수첩 연출과 행동 목록 표시
/// </summary>
public sealed class BattleActionView : MonoBehaviour
{
    /// <summary>
    /// 공격 한 줄의 위력 , 사거리와 ATB
    /// </summary>
    [Serializable]
    private class AttackRow
    {
        /// <summary>
        /// 동작 이름
        /// </summary>
        [SerializeField] internal TMP_Text m_name;

        /// <summary>
        /// 위력과 사거리
        /// </summary>
        [SerializeField] internal TMP_Text m_info;

        /// <summary>
        /// 선택한 적의 예상 ATB
        /// </summary>
        [SerializeField] internal Image m_fill;

        /// <summary>
        /// 행동 후 추가될 ATB
        /// </summary>
        [SerializeField] internal Image m_gain;

        /// <summary>
        /// 합 또는 일방공격
        /// </summary>
        [SerializeField] internal TMP_Text m_mode;

        /// <summary>
        /// 거리 밖 공격은 흐리게 표시
        /// </summary>
        [SerializeField] internal CanvasGroup m_group;
    }

    /// <summary>
    /// 제본선 왼쪽 종이
    /// </summary>
    [Header("수첩")]
    [SerializeField] private Image m_leftPage;

    /// <summary>
    /// 제본선 오른쪽 종이
    /// </summary>
    [SerializeField] private Image m_rightPage;

    /// <summary>
    /// 능력치와 거리 지도
    /// </summary>
    [SerializeField] private CanvasGroup m_notes;

    /// <summary>
    /// 행동 목록과 돌아가기 버튼
    /// </summary>
    [SerializeField] private CanvasGroup m_commands;

    /// <summary>
    /// 수첩을 펼치는 시간(초)
    /// </summary>
    [SerializeField, Min(.01f)] private float m_openTime = .32f;

    /// <summary>
    /// 접힌 페이지의 시작 각도(도)
    /// </summary>
    [SerializeField, Range(0f, 90f)] private float m_foldAngle = 81f;

    /// <summary>
    /// 펼치는 동안 제본선 기울기(도)
    /// </summary>
    [SerializeField, Range(0f, 15f)] private float m_tilt = 6f;

    /// <summary>
    /// 접힌 종이의 그늘
    /// </summary>
    [SerializeField] private Color m_shade = new Color(.66f, .57f, .54f);

    /// <summary>
    /// 펼침 진행도 , 0은 접힘 , 1은 완료
    /// </summary>
    private float m_progress;

    /// <summary>
    /// 체력 게이지
    /// </summary>
    [Header("플레이어")]
    [SerializeField] private Image m_hp;

    /// <summary>
    /// 마나 게이지
    /// </summary>
    [SerializeField] private Image m_mana;

    /// <summary>
    /// 체력 수치
    /// </summary>
    [SerializeField] private TMP_Text m_hpText;

    /// <summary>
    /// 예약 후 남는 마나
    /// </summary>
    [SerializeField] private TMP_Text m_manaText;

    /// <summary>
    /// 기본 공격력과 방어력
    /// </summary>
    [SerializeField] private TMP_Text m_stat;

    /// <summary>
    /// 전장 격자
    /// </summary>
    [SerializeField] private BattleGrid m_grid;

    /// <summary>
    /// 유닛 선택을 받을 수첩 지도
    /// </summary>
    public BattleGrid IsGrid => m_grid;

    /// <summary>
    /// 현재 지정한 상대와 거리
    /// </summary>
    [SerializeField] private TMP_Text m_target;

    /// <summary>
    /// 공격별 판정
    /// </summary>
    [SerializeField] private AttackRow[] m_rows;

    /// <summary>
    /// 스킬 위력 , 사거리와 소모량
    /// </summary>
    [SerializeField] private TMP_Text m_skill;

    /// <summary>
    /// 공격을 시작할 슬롯의 예상 충전량
    /// </summary>
    [SerializeField] private TMP_Text m_atb;

    /// <summary>
    /// 상단 예측 종이
    /// </summary>
    [Header("공격 예측")]
    [SerializeField] private GameObject m_preview;

    /// <summary>
    /// 아군 이름 또는 선택한 동작
    /// </summary>
    [SerializeField] private TMP_Text m_previewName;

    /// <summary>
    /// 상대 슬롯과 스킬 이름
    /// </summary>
    [SerializeField] private TMP_Text m_previewSlot;

    /// <summary>
    /// 왼쪽 위력 또는 방어력 구분
    /// </summary>
    [SerializeField] private TMP_Text m_powerLabel;

    /// <summary>
    /// 아군의 사거리 또는 현재 체력
    /// </summary>
    [SerializeField] private TMP_Text m_playerInfo;

    /// <summary>
    /// 적의 공격 위력
    /// </summary>
    [SerializeField] private TMP_Text m_enemyPower;

    /// <summary>
    /// 적 기술의 추가 효과
    /// </summary>
    [SerializeField] private TMP_Text m_enemyInfo;

    /// <summary>
    /// 적 배치 순서별 초상화
    /// </summary>
    [SerializeField] private GameObject[] m_faces;

    /// <summary>
    /// 합과 일방공격 구분 그림
    /// </summary>
    [SerializeField] private Image m_symbol;

    /// <summary>
    /// 합 표시용 교차한 검
    /// </summary>
    [SerializeField] private Sprite m_crossed;

    /// <summary>
    /// 일방공격 표시용 검
    /// </summary>
    [SerializeField] private Sprite m_sword;

    /// <summary>
    /// 행동 예고 중인 슬롯 , 선택한 공격 대상과 별개
    /// </summary>
    private BattleSlot m_hoverSlot;

    /// <summary>
    /// 예약을 끝낸 시점의 대상 슬롯
    /// </summary>
    private BattleSlot m_intent;

    /// <summary>
    /// 수첩에서 선택한 슬롯 이름
    /// </summary>
    private string m_slotName;

    /// <summary>
    /// 합 유불리 또는 일방공격
    /// </summary>
    [SerializeField] private TMP_Text m_judgement;

    /// <summary>
    /// 파이의 첫 타 위력 또는 방어력
    /// </summary>
    [SerializeField] private TMP_Text m_compare;

    /// <summary>
    /// 피해를 받는 쪽과 예상 체력 감소량
    /// </summary>
    [SerializeField] private TMP_Text m_damage;

    /// <summary>
    /// 합 우세 색상
    /// </summary>
    [SerializeField] private Color m_advantage;

    /// <summary>
    /// 합 열세와 행동 불가 색상
    /// </summary>
    [SerializeField] private Color m_disadvantage;

    /// <summary>
    /// 현재 수첩의 전투
    /// </summary>
    private BattleManager m_battle;

    /// <summary>
    /// 스킬 목록에 표시한 스킬
    /// </summary>
    private SkillData m_selectedSkill;

    /// <summary>
    /// 커서 아래의 행동 , 슬롯 변경 시 다시 계산
    /// </summary>
    private IBattleCommand m_pointed;

    /// <summary>
    /// 상세 메뉴를 열 때만 수첩 펼치기
    /// </summary>
    private void OnEnable()
    {
        m_progress = 0f;
        DrawBook();
    }

    /// <summary>
    /// 전투 속도와 관계없이 펼침 진행
    /// </summary>
    private void Update()
    {
        if (m_progress >= 1f) return;
        m_progress = Mathf.MoveTowards(m_progress, 1f, Time.unscaledDeltaTime / m_openTime);
        DrawBook();
    }

    /// <summary>
    /// 왼쪽부터 수첩 펼치기 , 완료 후 입력 허용
    /// </summary>
    private void DrawBook()
    {
        // 오른쪽 페이지는 한 박자 늦게 펼침
        float _left = Mathf.SmoothStep(0f, 1f, m_progress / .9f);
        float _right = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.1f, 1f, m_progress));
        Quaternion _tilt = Quaternion.AngleAxis(m_tilt * (1f - _right), Vector3.right);
        m_leftPage.rectTransform.localRotation = _tilt * Quaternion.AngleAxis(-m_foldAngle * (1f - _left), Vector3.up);
        m_rightPage.rectTransform.localRotation = _tilt * Quaternion.AngleAxis(m_foldAngle * (1f - _right), Vector3.up);
        m_leftPage.color = Color.Lerp(m_shade, Color.white, _left);
        m_rightPage.color = Color.Lerp(m_shade, Color.white, _right);

        // 페이지가 펼쳐진 만큼 글자 표시
        m_notes.alpha = Mathf.InverseLerp(.36f, .9f, _left);
        m_commands.alpha = Mathf.InverseLerp(.36f, .9f, _right);
        m_notes.blocksRaycasts = m_commands.blocksRaycasts = m_progress >= 1f;
    }

    /// <summary>
    /// 지도 아래에 살펴보는 유닛의 이름과 거리 표시
    /// </summary>
    /// <param name="argTurn">현재 전투</param>
    /// <param name="argUnit">선택한 유닛</param>
    /// <param name="argName">전장 표시명</param>
    public void ShowPosition(BattleTurn argTurn, BattleUnit argUnit, string argName)
    {
        m_grid.Repaint(argTurn, argUnit);
        m_target.text = argUnit == argTurn.IsPlayerUnit
            ? $"{argName}     내 위치"
            : $"{argName}     거리 {argTurn.IsDistance(argUnit)}칸";
    }

    /// <summary>
    /// 상세 메뉴를 열거나 대상을 바꿀 때 갱신
    /// </summary>
    /// <param name="argBattle">행동과 유닛 정보</param>
    /// <param name="argSlotName">대상 슬롯 표시명</param>
    /// <param name="argSkill">장착 중인 스킬</param>
    /// <param name="argIntent">앞선 예약 이후의 적 슬롯</param>
    public void Repaint(BattleManager argBattle, string argSlotName, SkillData argSkill, BattleSlot argIntent)
    {
        m_slotName = argSlotName;
        m_intent = argIntent;
        m_battle = argBattle;
        m_selectedSkill = argSkill;

        // 이미 예약한 스킬의 마나 제외
        BattleTurn _turn = argBattle.IsTurn;
        BattleUnit _player = _turn.IsPlayerUnit;
        int _mana = _turn.IsFreeMana;
        m_hp.fillAmount = (float)_player.IsHp / _player.IsMaxHp;
        m_mana.fillAmount = (float)_mana / _player.IsMaxMana;
        m_hpText.SetText("{0} / {1}", _player.IsHp, _player.IsMaxHp);
        m_manaText.SetText("{0} / {1}", _mana, _player.IsMaxMana);
        m_stat.SetText("공격력  {0}     방어력  {1}", _player.IsAttackPower(_player.IsBaseAttack), _player.IsDefense);

        // 앞에서 예약한 행동이 끝났을 때의 판정
        float _atb = argIntent.IsAtb;
        bool _clash = _atb >= BattleTurn.m_clashStart && _atb < BattleTurn.m_maxAtb;
        m_atb.text = $"{argSlotName}    예상 ATB  {Mathf.FloorToInt(_atb)}";

        // 강타도 기본 공격과 같은 구간으로 판정
        string _mode = _clash ? "합" : "일방공격";
        if (!_turn.IsInRange(argSkill.IsRange)) _mode = "거리 부족";
        if (_mana < argSkill.IsManaCost) _mode = "마나 부족";
        m_skill.text = $"{argSkill.IsSkillName}     위력 {_player.IsAttackPower(argSkill.IsPower)}    {argSkill.IsRange}칸    마나 {argSkill.IsManaCost}     {_mode}";
        for (int _i = 0; _i < m_rows.Length; _i++)
        {
            // 거리가 모자라도 클릭 시 불가 안내 가능
            AttackCommand _attack = argBattle.IsAttack(_i);
            AttackRow _row = m_rows[_i];
            bool _inRange = _turn.IsInRange(_attack.IsRange);
            int _power = _player.IsAttackPower(_attack.IsPower(_player));
            // 두 번 이상 공격할 때만 타수 표시
            string _hits = _attack.IsHits > 1 ? $" x {_attack.IsHits}" : string.Empty;
            _row.m_name.text = _attack.IsName;
            _row.m_info.text = $"위력 {_power}{_hits}    {_attack.IsRange}칸";
            _row.m_fill.fillAmount = _atb / BattleTurn.m_maxAtb;
            _row.m_gain.fillAmount = _clash ? 0f : (_atb + _attack.IsCharge) / BattleTurn.m_maxAtb;
            _row.m_mode.text = !_inRange ? "거리 부족" : _clash ? "합" : "일방공격";
            _row.m_group.alpha = _inRange ? 1f : .48f;
        }

        if (m_pointed != null) DrawPreview();
    }

    /// <summary>
    /// 적 슬롯에 마우스를 올렸을 때 대상과 공격 정보 표시
    /// </summary>
    /// <param name="argPlan">예약을 반영한 전투 정보</param>
    /// <param name="argIndex">커서 아래 슬롯 순서</param>
    /// <param name="argName">슬롯 이름</param>
    public void ShowIntent(BattleTurn argPlan, int argIndex, string argName)
    {
        // 선택한 공격이나 슬롯은 그대로 유지
        BattleUnit _player = argPlan.IsPlayerUnit;
        BattleSlot _slot = argPlan.IsSlots[argIndex];
        m_pointed = null;
        ShowEnemy(_slot, argName);
        m_previewName.text = "파이";
        m_playerInfo.text = _player.IsGuarding ? "방어 중" : $"체력  {_player.IsHp} / {_player.IsMaxHp}";
        m_powerLabel.text = "방어력";
        m_compare.SetText("{0}", _player.IsDefense);
        m_symbol.sprite = m_sword;
        m_judgement.color = m_damage.color;
        m_judgement.text = "행동 예고";
        m_hoverSlot = _slot;
        RefreshIntent();
        if (argPlan.IsOver || !_slot.IsOwner.IsAlive) ShowBlocked("행동 취소", "앞선 예약 확인");
    }

    /// <summary>
    /// 충전 중에도 정보 창과 같은 ATB 표시
    /// </summary>
    internal void RefreshIntent()
    {
        if (m_hoverSlot == null) return;
        m_damage.SetText("ATB  {0} / {1}", Mathf.FloorToInt(m_hoverSlot.IsAtb), BattleTurn.m_maxAtb);
    }

    /// <summary>
    /// 오른쪽에 적의 스킬과 추가 효과 표시
    /// </summary>
    /// <param name="argSlot">예측할 적 슬롯</param>
    /// <param name="argName">슬롯 이름</param>
    private void ShowEnemy(BattleSlot argSlot, string argName)
    {
        m_preview.SetActive(true);
        for (int _i = 0; _i < m_faces.Length; _i++) m_faces[_i].SetActive(_i == argSlot.IsEnemyIndex);

        // 스킬을 넣지 않은 슬롯은 기본 공격
        SkillData _skill = argSlot.IsSkill;
        string _buff = _skill != null ? _skill.IsBuffInfo : string.Empty;
        m_previewSlot.text = $"{argName}   {argSlot.IsName}";
        m_enemyPower.SetText("{0}", argSlot.IsPower);
        m_enemyInfo.text = string.IsNullOrEmpty(_buff) ? "단일 공격" : _buff;
    }

    /// <summary>
    /// 공격 목록에서 커서가 올라간 줄의 판정 표시
    /// </summary>
    /// <param name="argIndex">공격 버튼과 같은 동작 순서</param>
    public void PreviewAttack(int argIndex)
    {
        m_pointed = m_battle.IsAttack(argIndex);
        DrawPreview();
    }

    /// <summary>
    /// 스킬에 마우스를 올렸을 때 판정 표시
    /// </summary>
    public void PreviewSkill()
    {
        m_pointed = m_battle.IsSkillCommand(m_selectedSkill);
        DrawPreview();
    }

    /// <summary>
    /// 현재 슬롯 기준 위력과 실제로 깎일 체력 표시
    /// </summary>
    private void DrawPreview()
    {
        if (!m_battle.IsInputReady || m_progress < 1f)
        {
            HidePreview();
            return;
        }

        // 클릭할 때와 같은 동작의 사거리와 마나
        BattleTurn _turn = m_battle.IsTurn;
        AttackCommand _attack = m_pointed as AttackCommand;
        int _range = _attack != null ? _attack.IsRange : m_selectedSkill.IsRange;
        m_hoverSlot = null;
        ShowEnemy(m_intent, m_slotName);
        m_previewName.text = _attack != null ? _attack.IsName : m_selectedSkill.IsSkillName;
        m_powerLabel.text = "위력";
        m_compare.text = "—";
        m_symbol.sprite = m_sword;
        m_playerInfo.text = _attack != null ? $"사거리  {_range}칸" : $"사거리  {_range}칸    마나 {m_selectedSkill.IsManaCost}";
        if (_turn.IsEnemyUnit == null || !_turn.IsEnemyUnit.IsAlive)
        {
            HidePreview();
            return;
        }
        if (!_turn.IsInRange(_range))
        {
            ShowBlocked("거리 부족", $"{_turn.IsDistance(_turn.IsEnemyUnit) - _range}칸 더 접근");
            return;
        }
        if (_attack == null && _turn.IsFreeMana < m_selectedSkill.IsManaCost)
        {
            ShowBlocked("마나 부족", $"마나 {m_selectedSkill.IsManaCost - _turn.IsFreeMana} 부족");
            return;
        }

        // 앞선 예약으로 전투가 끝나거나 대상이 쓰러진 경우
        BattleActionResolvedEvent? _result = m_battle.IsPreview(m_pointed);
        if (!_result.HasValue)
        {
            ShowBlocked("행동 불가", "앞선 예약 확인");
            return;
        }

        ShowDamage(_result.Value);
    }

    /// <summary>
    /// 합은 첫 타 위력 비교 , 피해는 행동 한 번의 합계
    /// </summary>
    /// <param name="argResult">선택한 공격의 예상 결과</param>
    private void ShowDamage(BattleActionResolvedEvent argResult)
    {
        // 첫 타가 합이면 양쪽의 실제 판정 위력 표시
        BattleEffectResult _hit = argResult.IsMainEffect;
        m_compare.SetText("{0}", _hit.IsValue);
        m_judgement.color = m_damage.color;
        if (_hit.IsResult == BattleActionResult.Clash)
        {
            m_symbol.sprite = m_crossed;
            m_enemyPower.SetText("{0}", _hit.IsCounterPower);
            if (_hit.IsClashDraw) m_judgement.text = "합 무승부";
            else
            {
                m_judgement.color = _hit.IsClashLost ? m_disadvantage : m_advantage;
                m_judgement.text = _hit.IsClashLost ? "합 불리" : "합 유리";
            }
        }
        else if (_hit.IsResult == BattleActionResult.OneSidedAttack)
        {
            m_judgement.text = "일방공격";
        }
        else
        {
            HidePreview();
            return;
        }

        // 후속 타격은 첫 타와 위력이 다를 수 있음
        if (m_pointed is AttackCommand && argResult.IsEffects.Count > 1)
        {
            string _power = _hit.IsValue.ToString();
            for (int _i = 1; _i < argResult.IsEffects.Count; _i++)
                _power += $" + {argResult.IsEffects[_i].IsValue}";
            m_playerInfo.text = $"연속 공격   {_power}";
        }

        if (argResult.IsDamage == 0) m_damage.text = "피해 없음";
        else m_damage.text = _hit.IsClashLost ? $"받는 피해  {argResult.IsDamage}" : $"주는 피해  {argResult.IsDamage}";
    }

    /// <summary>
    /// 예약할 수 없는 이유 표시
    /// </summary>
    /// <param name="argReason">행동 불가 사유</param>
    /// <param name="argHint">부족한 거리나 마나 안내</param>
    private void ShowBlocked(string argReason, string argHint)
    {
        m_judgement.color = m_disadvantage;
        m_judgement.text = argReason;
        m_damage.text = argHint;
    }

    /// <summary>
    /// 커서가 목록에서 벗어나면 예측 해제
    /// </summary>
    public void HidePreview()
    {
        m_pointed = null;
        m_hoverSlot = null;
        m_preview.SetActive(false);
    }

    /// <summary>
    /// 행동 선택이나 취소로 수첩을 닫을 때 예측 해제
    /// </summary>
    private void OnDisable() => HidePreview();
}
