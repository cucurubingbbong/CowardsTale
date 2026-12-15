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
    /// 마우스를 올린 동작 이름
    /// </summary>
    [SerializeField] private TMP_Text m_previewName;

    /// <summary>
    /// 선택한 슬롯과 공격 직전 ATB
    /// </summary>
    [SerializeField] private TMP_Text m_previewSlot;

    /// <summary>
    /// 합 유불리 또는 일방공격
    /// </summary>
    [SerializeField] private TMP_Text m_judgement;

    /// <summary>
    /// 첫 타의 위력 비교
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
    public void Repaint(BattleManager argBattle, string argSlotName, SkillData argSkill)
    {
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
        float _atb = _turn.IsForecast(_turn.IsTarget);
        bool _clash = _atb >= BattleTurn.m_clashStart;
        m_atb.text = $"{argSlotName}    예상 ATB  {Mathf.FloorToInt(_atb)}";
        m_previewSlot.text = $"{argSlotName}    ATB {Mathf.FloorToInt(_atb)}";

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
        m_preview.SetActive(true);
        m_previewName.text = _attack != null ? _attack.IsName : m_selectedSkill.IsSkillName;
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
        // 피해량이 0이어도 위력이 다르면 합 승패 구분
        BattleEffectResult _hit = argResult.IsMainEffect;
        m_judgement.color = m_compare.color;
        if (_hit.IsResult == BattleActionResult.Clash)
        {
            m_compare.text = $"위력  {_hit.IsValue} 대 {_hit.IsCounterPower}";
            if (_hit.IsClashDraw) m_judgement.text = "합 무승부";
            else
            {
                m_judgement.color = _hit.IsClashLost ? m_disadvantage : m_advantage;
                m_judgement.text = _hit.IsClashLost ? "합 불리" : "합 유리";
            }
        }
        else if (_hit.IsResult == BattleActionResult.OneSidedAttack)
        {
            // 다음 공격까지만 유지되는 버프는 첫 타에만 적용
            m_judgement.text = "일방공격";
            string _power = string.Empty;
            foreach (BattleEffectResult _effect in argResult.IsEffects)
            {
                if (_effect.IsResult != BattleActionResult.OneSidedAttack) continue;
                if (_power.Length > 0) _power += " + ";
                _power += _effect.IsValue;
            }
            m_compare.text = $"위력  {_power}";
        }
        else
        {
            HidePreview();
            return;
        }

        if (argResult.IsDamage == 0) m_damage.text = "0";
        else m_damage.text = _hit.IsClashLost ? $"내게  {argResult.IsDamage}" : $"적에게  {argResult.IsDamage}";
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
        m_compare.text = argHint;
        m_damage.text = "—";
    }

    /// <summary>
    /// 커서가 목록에서 벗어나면 예측 해제
    /// </summary>
    public void HidePreview()
    {
        m_pointed = null;
        m_preview.SetActive(false);
    }

    /// <summary>
    /// 행동 선택이나 취소로 수첩을 닫을 때 예측 해제
    /// </summary>
    private void OnDisable() => HidePreview();
}
