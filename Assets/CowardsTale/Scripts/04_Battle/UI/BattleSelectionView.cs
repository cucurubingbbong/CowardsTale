using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

/// <summary>
/// 전투 메뉴 전환과 행동 예약
/// </summary>
[DefaultExecutionOrder(200)]
public sealed class BattleSelectionView : MonoBehaviour
{
    /// <summary>
    /// 선택 중인 메뉴
    /// </summary>
    private enum Menu
    {
        /// <summary>
        /// 메뉴 닫힘
        /// </summary>
        None,

        /// <summary>
        /// 파이 메뉴
        /// </summary>
        Action,

        /// <summary>
        /// 기본 공격 목록
        /// </summary>
        Attack,

        /// <summary>
        /// 스킬 목록
        /// </summary>
        Skill,

        /// <summary>
        /// 거리 조절
        /// </summary>
        Move,

        /// <summary>
        /// 방어 확인
        /// </summary>
        Guard,

        /// <summary>
        /// 도주 확인
        /// </summary>
        Escape
    }

    /// <summary>
    /// 전투 진행
    /// </summary>
    [Header("전투")]
    [SerializeField] private BattleManager m_battle;

    /// <summary>
    /// 구도 전환과 합 연출
    /// </summary>
    [SerializeField] private BattleClashView m_clash;

    /// <summary>
    /// 전장 카메라
    /// </summary>
    [SerializeField] private Camera m_camera;

    /// <summary>
    /// 장착한 스킬
    /// </summary>
    [SerializeField] private SkillData m_smite;

    /// <summary>
    /// 플레이어 상태
    /// </summary>
    [SerializeField] private BattleUnitView m_player;

    /// <summary>
    /// 전장 순서의 적
    /// </summary>
    [SerializeField] private BattleUnitView[] m_enemies;

    /// <summary>
    /// 적마다 두 개의 공격 슬롯
    /// </summary>
    [SerializeField] private BattleSlotView[] m_slots;

    /// <summary>
    /// 대상 확인용 연결선
    /// </summary>
    [SerializeField] private BattleLink m_link;

    /// <summary>
    /// 플레이어 선택 범위
    /// </summary>
    [SerializeField] private Button m_select;

    /// <summary>
    /// 행동 가능 표식
    /// </summary>
    [SerializeField] private RectTransform m_ready;

    /// <summary>
    /// 머리 위 원형 행동 메뉴
    /// </summary>
    [Header("선택")]
    [SerializeField] private GameObject m_actions;

    /// <summary>
    /// 능력치와 거리 격자
    /// </summary>
    [SerializeField] private BattleActionView m_detail;

    /// <summary>
    /// 지도와 전장에서 함께 쓰는 유닛 정보
    /// </summary>
    [SerializeField] private BattleInspectView m_info;

    /// <summary>
    /// 공격 대상 변경 안내
    /// </summary>
    [SerializeField] private GameObject m_targetHint;

    /// <summary>
    /// 무기 공격
    /// </summary>
    [SerializeField] private GameObject m_attacks;

    /// <summary>
    /// 스킬 사용
    /// </summary>
    [SerializeField] private GameObject m_skill;

    /// <summary>
    /// 전진과 후퇴
    /// </summary>
    [SerializeField] private GameObject m_move;

    /// <summary>
    /// 방어 예약
    /// </summary>
    [SerializeField] private GameObject m_guard;

    /// <summary>
    /// 도주 확인
    /// </summary>
    [SerializeField] private GameObject m_escape;

    /// <summary>
    /// 예약한 행동과 실행 버튼
    /// </summary>
    [SerializeField] private GameObject m_plan;

    /// <summary>
    /// 예약 슬롯 표시
    /// </summary>
    [SerializeField] private TMP_Text[] m_orders;

    /// <summary>
    /// 예약 칸별 행동 그림
    /// </summary>
    [SerializeField] private Image[] m_orderIcons;

    /// <summary>
    /// 무기 공격 그림
    /// </summary>
    [SerializeField] private Sprite m_attackIcon;

    /// <summary>
    /// 스킬 그림
    /// </summary>
    [SerializeField] private Sprite m_skillIcon;

    /// <summary>
    /// 방어 그림
    /// </summary>
    [SerializeField] private Sprite m_guardIcon;

    /// <summary>
    /// 현재 턴과 남은 행동 횟수
    /// </summary>
    [SerializeField] private TMP_Text m_turn;

    /// <summary>
    /// 수행 불가 알림
    /// </summary>
    [SerializeField] private CanvasGroup m_notice;

    /// <summary>
    /// 결과 표시
    /// </summary>
    [Header("전투 종료")]
    [SerializeField] private GameObject m_result;

    /// <summary>
    /// 복귀 버튼
    /// </summary>
    [SerializeField] private TMP_Text m_returnLabel;

    /// <summary>
    /// 승리 또는 패배
    /// </summary>
    [SerializeField] private TMP_Text m_outcome;

    /// <summary>
    /// 열려 있는 메뉴
    /// </summary>
    private Menu m_menu;

    /// <summary>
    /// 알림이 사라질 시각
    /// </summary>
    private float m_hideTime;

    /// <summary>
    /// 직전 프레임에 입력이 가능했는지
    /// </summary>
    private bool m_wasReady;

    /// <summary>
    /// 현재 턴
    /// </summary>
    private BattleTurn IsTurn => m_battle.IsTurn;

    /// <summary>
    /// 공격 대상을 고를 수 있는 메뉴인지
    /// </summary>
    private bool IsAiming => m_menu == Menu.Attack || m_menu == Menu.Skill;

    /// <summary>
    /// 실행 전인 행동이 있는지
    /// </summary>
    private bool IsPending => IsTurn.IsCount > IsTurn.IsExecuted;

    /// <summary>
    /// 지도 또는 전장에서 상세 정보를 보고 있는지
    /// </summary>
    private bool IsInspecting => m_info.gameObject.activeSelf;

    /// <summary>
    /// 수첩 지도의 유닛 선택 연결
    /// </summary>
    private void OnEnable() => m_detail.IsGrid.Selected += Inspect;

    /// <summary>
    /// 파이 선택 , 메뉴가 열려 있으면 정보 표시
    /// </summary>
    public void SelectPlayer()
    {
        if (IsInspecting && m_info.IsFirstSlot < 0) CloseInfo();
        else if (m_battle.IsInputReady && m_menu == Menu.None && !IsInspecting) Open(Menu.Action);
        else Inspect(IsTurn.IsPlayerUnit);
    }

    /// <summary>
    /// 공격 목록 표시
    /// </summary>
    public void ShowAttacks() => Open(Menu.Attack);

    /// <summary>
    /// 스킬 목록 표시
    /// </summary>
    public void ShowSkill() => Open(Menu.Skill);

    /// <summary>
    /// 방어 효과와 예약 버튼 표시
    /// </summary>
    public void ShowGuard() => Open(Menu.Guard);

    /// <summary>
    /// 도주 확인
    /// </summary>
    public void ShowEscape() => Open(Menu.Escape);

    /// <summary>
    /// 예약 전 , 턴마다 한 번 거리 조절
    /// </summary>
    public void ShowMove()
    {
        if (IsPending || IsTurn.IsMoved) Notify();
        else Open(Menu.Move);
    }

    /// <summary>
    /// 선택한 칸 수만큼 전진 또는 후퇴
    /// </summary>
    /// <param name="argStep">전진은 양수 , 후퇴는 음수</param>
    public void Move(int argStep)
    {
        if (m_battle.TryMove(argStep)) Open(Menu.Action);
        else Notify();
    }

    /// <summary>
    /// 원형 메뉴와 상세 메뉴 전환 , 다음 적 행동 예고
    /// </summary>
    /// <param name="argMenu">열 메뉴</param>
    private void Open(Menu argMenu)
    {
        if (argMenu != Menu.None && !m_battle.IsInputReady) return;
        // 공격, 스킬, 방어는 예약 한 칸 필요
        bool _reserve = argMenu == Menu.Attack || argMenu == Menu.Skill || argMenu == Menu.Guard;
        if (_reserve && IsTurn.IsCount == BattleTurn.m_actionsPerTurn)
        {
            Notify();
            return;
        }
        CloseInfo();
        m_notice.alpha = 0f;
        m_detail.HidePreview();
        m_menu = argMenu;
        m_actions.SetActive(argMenu == Menu.Action);
        m_plan.SetActive(argMenu == Menu.Action && IsPending);
        m_detail.gameObject.SetActive(_reserve || argMenu == Menu.Move);
        m_targetHint.SetActive(IsAiming);
        m_attacks.SetActive(argMenu == Menu.Attack);
        m_skill.SetActive(argMenu == Menu.Skill);
        m_move.SetActive(argMenu == Menu.Move);
        m_guard.SetActive(argMenu == Menu.Guard);
        m_escape.SetActive(argMenu == Menu.Escape);
        m_clash.Focus(argMenu == Menu.Action);

        // 공격 대상을 지정할 때만 적 슬롯 표시
        foreach (BattleSlotView _slot in m_slots) _slot.gameObject.SetActive(IsAiming);

        if (m_detail.gameObject.activeSelf) Target(IsPriority());
        if (m_plan.activeSelf) DrawOrders();
    }

    /// <summary>
    /// 다음 행동 기준 ATB가 가장 높은 적 슬롯
    /// </summary>
    /// <param name="argEnemy">선택한 적 , 비어 있으면 생존한 적 전체</param>
    /// <returns>전장 슬롯 번호 , 대상이 없으면 -1</returns>
    private int IsPriority(BattleUnit argEnemy = null)
    {
        // 앞서 예약한 합으로 소모되는 슬롯도 반영
        int _index = -1;
        float _max = -1f;
        for (int _i = 0; _i < IsTurn.IsSlots.Count; _i++)
        {
            // 쓰러진 적 제외
            BattleSlot _slot = IsTurn.IsSlots[_i];
            if (!_slot.IsOwner.IsAlive || (argEnemy != null && _slot.IsOwner != argEnemy)) continue;
            float _atb = IsTurn.IsForecast(_slot);
            if (_atb <= _max) continue;
            _index = _i;
            _max = _atb;
        }
        return _index;
    }

    /// <summary>
    /// 전장에서 누른 적의 정보 표시
    /// </summary>
    /// <param name="argEnemy">적 배치 순서</param>
    public void SelectEnemy(int argEnemy)
    {
        if (argEnemy < 0 || argEnemy >= m_enemies.Length) return;
        if (IsInspecting && m_info.IsFirstSlot == argEnemy * 2) CloseInfo();
        else Inspect(IsTurn.IsSlots[argEnemy * 2].IsOwner);
    }

    /// <summary>
    /// 지도 또는 전장에서 선택한 유닛 정보 표시
    /// </summary>
    /// <param name="argUnit">살펴볼 생존 유닛</param>
    private void Inspect(BattleUnit argUnit)
    {
        if (m_clash.IsPlaying || m_battle.IsFinished || m_menu == Menu.Escape || !argUnit.IsAlive) return;

        // 같은 적을 다시 살펴볼 때 직접 지정한 슬롯 유지
        bool _book = m_detail.gameObject.activeSelf;
        bool _player = argUnit == IsTurn.IsPlayerUnit;
        int _first = -1;
        BattleUnitView _view = m_player;
        if (!_player)
        {
            // 대상 변경 시 예상 ATB가 높은 슬롯 선택
            int _index = IsPriority(argUnit);
            if (_index < 0) return;
            int _enemy = IsTurn.IsSlots[_index].IsEnemyIndex;
            _first = _enemy * 2;
            _view = m_enemies[_enemy];
            if (_book && IsTurn.IsEnemyUnit != argUnit) Aim(_index);
        }

        if (_book) m_detail.ShowPosition(IsTurn, argUnit, _view.IsName);
        m_detail.HidePreview();
        m_info.Show(IsTurn, _view.IsName, _first, _book);
        m_info.Repaint(IsAiming && !_player ? m_battle.IsPlan() : IsTurn, m_slots, IsAiming);
        m_plan.SetActive(false);
        ShowStatus(_view);
        m_clash.Inspect(_view, _player, _book);
    }

    /// <summary>
    /// 전장의 적 슬롯에 마우스를 올렸을 때 행동 예고
    /// </summary>
    /// <param name="argIndex">전장 슬롯 순서</param>
    public void PreviewSlot(int argIndex)
    {
        if (m_clash.IsPlaying || m_battle.IsFinished || argIndex < 0 || argIndex >= m_slots.Length) return;

        // 충전 중에는 실제 슬롯 , 예약 중에는 정산 이후의 슬롯
        BattleTurn _plan = IsPending ? m_battle.IsPlan() : IsTurn;
        m_detail.ShowIntent(_plan, argIndex, m_slots[argIndex].IsName);
    }

    /// <summary>
    /// 적 정보 창의 슬롯에도 같은 행동 예고 표시
    /// </summary>
    /// <param name="argRow">정보 창의 위 , 아래 줄 순서</param>
    public void PreviewInfoSlot(int argRow)
    {
        if (IsInspecting && m_info.IsFirstSlot >= 0) PreviewSlot(m_info.IsFirstSlot + argRow);
    }

    /// <summary>
    /// 정보 창에서 같은 적의 공격 슬롯 변경
    /// </summary>
    /// <param name="argRow">정보 창의 위 , 아래 줄 순서</param>
    public void PickSlot(int argRow)
    {
        if (!IsInspecting || !IsAiming || m_info.IsFirstSlot < 0 || argRow < 0 || argRow > 1) return;
        Target(m_info.IsFirstSlot + argRow);
        m_info.Repaint(m_battle.IsPlan(), m_slots, true);
        PreviewInfoSlot(argRow);
    }

    /// <summary>
    /// 이름표와 발밑 게이지 표시 전환
    /// </summary>
    /// <param name="argSubject">살펴볼 유닛 , 비어 있으면 전체 복원</param>
    private void ShowStatus(BattleUnitView argSubject)
    {
        m_player.ShowStatus(argSubject);
        foreach (BattleUnitView _enemy in m_enemies) _enemy.ShowStatus(argSubject);
    }

    /// <summary>
    /// 정보 창 닫기 , 기존 예약 유지
    /// </summary>
    public void CloseInfo()
    {
        if (!IsInspecting) return;
        m_detail.HidePreview();
        m_info.gameObject.SetActive(false);
        ShowStatus(null);
        m_plan.SetActive(m_menu == Menu.Action && IsPending);
        m_clash.Focus(m_menu == Menu.Action);
        if (m_detail.gameObject.activeSelf && IsTurn.IsEnemyUnit != null)
            m_detail.ShowPosition(IsTurn, IsTurn.IsEnemyUnit, m_enemies[IsTurn.IsTarget.IsEnemyIndex].IsName);
    }

    /// <summary>
    /// 목표 슬롯 변경과 공격 예고 갱신
    /// </summary>
    /// <param name="argIndex">적 공격 슬롯 번호</param>
    public void Target(int argIndex)
    {
        if (!m_battle.IsInputReady || !m_detail.gameObject.activeSelf || argIndex < 0 || argIndex >= IsTurn.IsSlots.Count) return;
        // 쓰러진 적의 슬롯은 지도와 공격 예고에서 제외
        BattleSlot _target = IsTurn.IsSlots[argIndex];
        if (!_target.IsOwner.IsAlive) return;
        Aim(argIndex);
        m_detail.ShowPosition(IsTurn, _target.IsOwner, m_enemies[_target.IsEnemyIndex].IsName);
    }

    /// <summary>
    /// 공격 예약 전 대상 지정과 판정 갱신
    /// </summary>
    /// <param name="argIndex">살아 있는 적의 슬롯 번호</param>
    private void Aim(int argIndex)
    {
        m_battle.Aim(IsTurn.IsSlots[argIndex]);
        // 예약으로 바뀐 스킬과 충전량을 수첩과 전장에 같이 표시
        BattleTurn _plan = m_battle.IsPlan();
        m_detail.Repaint(m_battle, m_slots[argIndex].IsName, m_smite, _plan.IsSlots[argIndex]);
        for (int _i = 0; _i < m_slots.Length; _i++)
            m_slots[_i].Repaint(_plan.IsSlots[_i], _i == argIndex);
    }

    /// <summary>
    /// 공격 동작 예약
    /// </summary>
    /// <param name="argIndex">선택한 공격의 순서</param>
    public void Attack(int argIndex)
    {
        // 사거리 밖이거나 빈칸이 없으면 알림
        int _before = IsTurn.IsCount;
        m_battle.Attack(argIndex);
        FinishChoice(_before);
    }

    /// <summary>
    /// 강타 예약
    /// </summary>
    public void ChooseSmite()
    {
        // 예약한 마나까지 확인
        int _before = IsTurn.IsCount;
        m_battle.UseSkill(m_smite);
        FinishChoice(_before);
    }

    /// <summary>
    /// 다음 적 공격 방어
    /// </summary>
    public void ChooseGuard()
    {
        // 방어는 별도 대상 없음
        int _before = IsTurn.IsCount;
        m_battle.Guard();
        FinishChoice(_before);
    }

    /// <summary>
    /// 성공하면 목록 복귀 , 실패하면 현 위치 유지
    /// </summary>
    /// <param name="argBefore">선택 전의 예약 수</param>
    private void FinishChoice(int argBefore)
    {
        if (argBefore == IsTurn.IsCount) Notify();
        else Open(Menu.Action);
    }

    /// <summary>
    /// 선택한 칸부터 예약 취소
    /// </summary>
    /// <param name="argIndex">취소할 첫 칸</param>
    public void Revise(int argIndex)
    {
        if (!m_battle.IsInputReady || argIndex < IsTurn.IsExecuted || argIndex >= IsTurn.IsCount) return;
        IsTurn.UndoFrom(argIndex);
        Open(Menu.Action);
    }

    /// <summary>
    /// 한 칸 이상 예약한 행동 실행
    /// </summary>
    public void Commit()
    {
        if (!m_battle.IsInputReady || !IsPending) return;
        Open(Menu.None);
        m_battle.Commit();
    }

    /// <summary>
    /// 수행 불가 액션바 표시
    /// </summary>
    public void Notify()
    {
        m_notice.alpha = 1f;
        m_hideTime = Time.unscaledTime + 1.6f;
    }

    /// <summary>
    /// 정보 창 , 메뉴 , 예약 , 플레이어 순으로 취소
    /// </summary>
    public void Cancel()
    {
        if (IsInspecting)
        {
            CloseInfo();
            return;
        }
        if (m_menu == Menu.None) return;
        if (m_menu != Menu.Action) Open(Menu.Action);
        else if (IsPending) Revise(IsTurn.IsCount - 1);
        else Open(Menu.None);
    }

    /// <summary>
    /// 우클릭 취소와 원형 메뉴 방향키 입력 , 알림 페이드
    /// </summary>
    private void Update()
    {
        if (m_notice.alpha > 0f) m_notice.alpha = Mathf.Clamp01((m_hideTime - Time.unscaledTime) * 4f);
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            Cancel();
            return;
        }
        if (m_menu != Menu.Action || IsInspecting) return;

        // 화면의 상하좌우 배치와 같은 방향
        if (Input.GetKeyDown(KeyCode.UpArrow)) ShowAttacks();
        else if (Input.GetKeyDown(KeyCode.RightArrow)) ShowSkill();
        else if (Input.GetKeyDown(KeyCode.DownArrow)) ShowGuard();
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) ShowMove();
        else if (Input.GetKeyDown(KeyCode.Space)) Commit();
    }

    /// <summary>
    /// 카메라 갱신 후 행동권과 유닛 표시 동기화
    /// </summary>
    private void LateUpdate()
    {
        // 행동권이 남으면 다음 명령부터 이어서 선택
        bool _ready = m_battle.IsInputReady;
        if (_ready && !m_wasReady && IsTurn.IsExecuted > 0) Open(Menu.Action);
        if (!_ready && m_wasReady) Open(Menu.None);
        if (IsInspecting)
        {
            if (m_clash.IsPlaying || m_battle.IsFinished) CloseInfo();
            else
            {
                m_info.Reveal(m_clash.IsInspectBlend);
                if (!_ready || !m_wasReady)
                {
                    m_info.Repaint(IsTurn, m_slots, IsAiming);
                    m_detail.RefreshIntent();
                }
            }
        }
        m_wasReady = _ready;
        m_select.interactable = !m_clash.IsPlaying && !m_battle.IsFinished;
        m_ready.gameObject.SetActive(_ready && m_menu == Menu.None && !IsInspecting);
        if (m_ready.gameObject.activeSelf)
            m_ready.anchoredPosition = Vector2.up * (38f + 5f * Mathf.Sin(Time.unscaledTime * 4f));

        DrawUnits();
        if (m_menu == Menu.Action && !IsInspecting) FitWheel();
        m_turn.SetText("{0}턴     남은 행동  {1}회", Mathf.Max(1, IsTurn.IsRound),
            _ready ? BattleTurn.m_actionsPerTurn - IsTurn.IsCount : IsTurn.IsRemainingActions);
        m_result.SetActive(m_battle.IsFinished);
        if (!m_result.activeSelf) return;
        m_outcome.text = IsTurn.IsPlayerUnit.IsAlive ? "전투 승리" : "전투 패배";
        m_returnLabel.text = GameSceneManager.Instance != null ? "필드 복귀" : "타이틀";
    }

    /// <summary>
    /// 창 크기가 바뀌면 전투 수첩을 화면 하단에 맞춤
    /// </summary>
    private void OnRectTransformDimensionsChange()
    {
        if (m_info != null) m_info.FitPaper();
        if (m_detail == null) return;

        // 기준 화면에서 수첩이 차지하는 높이 약 41%
        Rect _screen = ((RectTransform)transform).rect;
        RectTransform _book = (RectTransform)m_detail.transform;
        float _ratio = Mathf.Min(_screen.width / _book.rect.width, _screen.height * .41f / _book.rect.height);
        _book.localScale = Vector3.one * Mathf.Clamp01(_ratio);
    }

    /// <summary>
    /// 머리 위 여백에 맞춰 파이 메뉴 크기 조절
    /// </summary>
    private void FitWheel()
    {
        // 하단 중앙 피벗에서 캔버스 끝까지의 거리
        RectTransform _wheel = (RectTransform)m_actions.transform;
        RectTransform _canvas = (RectTransform)transform;
        Vector3 _bottom = _canvas.InverseTransformPoint(_wheel.position);
        float _height = _canvas.rect.yMax - _bottom.y;
        // 머리 위를 기준으로 좌우 중 좁은 쪽에 맞춤
        float _width = Mathf.Min(_bottom.x - _canvas.rect.xMin, _canvas.rect.xMax - _bottom.x) * 2f;
        float _scale = Mathf.Min(_width / _wheel.rect.width, _height / _wheel.rect.height);
        _wheel.localScale = Vector3.one * Mathf.Clamp01(_scale);
    }

    /// <summary>
    /// 유닛 위치와 게이지 , 대상 슬롯 갱신
    /// </summary>
    private void DrawUnits()
    {
        // 화면 구도에 맞춘 발 위치
        bool _playing = m_clash.IsPlaying;
        m_player.Repaint(m_camera, IsTurn.IsPlayerUnit, IsTurn.IsPlayerAtb, _playing, false);
        for (int _i = 0; _i < m_enemies.Length; _i++)
        {
            // 두 슬롯 중 높은 충전량을 발밑에 표시
            int _first = _i * 2;
            BattleSlot _slot = IsTurn.IsSlots[_first];
            float _atb = Mathf.Max(_slot.IsAtb, IsTurn.IsSlots[_first + 1].IsAtb);
            bool _hover = m_slots[_first].IsPointed || m_slots[_first + 1].IsPointed;
            m_enemies[_i].Repaint(m_camera, _slot.IsOwner, _atb, _playing, _hover);
            m_enemies[_i].Mark(IsTurn.IsDistance(_slot.IsOwner), IsAiming && IsTurn.IsEnemyUnit == _slot.IsOwner);
        }

        // 평소에는 표식만 남기고 슬롯을 가리킬 때만 연결선 표시
        if (IsAiming && !IsInspecting)
        {
            for (int _i = 0; _i < m_slots.Length; _i++)
            {
                if (!m_slots[_i].IsPointed) continue;
                m_link.gameObject.SetActive(true);
                m_link.Connect(m_player.IsCenter + m_player.transform.TransformVector(Vector3.right * 55f),
                    m_slots[_i].IsPosition, IsTurn.IsForecast(IsTurn.IsSlots[_i]) >= BattleTurn.m_clashStart);
                return;
            }
        }
        m_link.gameObject.SetActive(false);
    }

    /// <summary>
    /// 예약한 행동의 그림과 이름 , 대상 표시
    /// </summary>
    private void DrawOrders()
    {
        for (int _i = 0; _i < m_orders.Length; _i++)
        {
            // 확정 전인 명령만 취소 가능
            var _order = IsTurn.IsOrder(_i);
            if (_i < IsTurn.IsExecuted || _order.command == null)
            {
                m_orderIcons[_i].enabled = false;
                m_orders[_i].text = _i < IsTurn.IsExecuted ? $"{_i + 1}   완료" : $"{_i + 1}     —";
                continue;
            }
            // 원형 메뉴에서 본 행동 그림과 예약 명령 연결
            var (_name, _icon) = _order.command switch
            {
                AttackCommand _attack => (_attack.IsName, m_attackIcon),
                SkillCommand _skill => (_skill.IsSkill.IsSkillName, m_skillIcon),
                _ => ("방어", m_guardIcon)
            };
            m_orderIcons[_i].sprite = _icon;
            m_orderIcons[_i].enabled = true;
            // 예약 대상의 슬롯 이름 표시
            for (int _j = 0; _j < m_slots.Length; _j++)
                if (IsTurn.IsSlots[_j] == _order.target) _name += "   " + m_slots[_j].IsName;
            m_orders[_i].text = $"{_i + 1}   {_name}";
        }
    }

    /// <summary>
    /// 도주 확인 후 전투 종료
    /// </summary>
    public void Escape()
    {
        if (m_menu == Menu.Escape) Leave();
    }

    /// <summary>
    /// 전투 결과 화면에서 복귀
    /// </summary>
    public void ReturnToField()
    {
        if (m_battle.IsFinished) Leave();
    }

    /// <summary>
    /// 필드 복귀 , 전투 씬 단독 실행 시 타이틀로 이동
    /// </summary>
    private void Leave()
    {
        if (GameSceneManager.Instance != null) GameSceneManager.Instance.LoadScene(SceneName.Game);
        else SceneManager.LoadScene(SceneName.Title);
    }

    /// <summary>
    /// 현재 전투 다시 시작
    /// </summary>
    public void Retry()
    {
        if (m_battle.IsFinished) SceneManager.LoadScene(SceneName.Battle);
    }

    /// <summary>
    /// 지도 선택 연결 해제와 전장 구도 복원
    /// </summary>
    private void OnDisable()
    {
        if (m_detail != null && m_detail.IsGrid != null) m_detail.IsGrid.Selected -= Inspect;
        if (m_info != null && IsInspecting) CloseInfo();
        if (m_detail != null) m_detail.HidePreview();
        if (m_clash != null) m_clash.Focus(false);
    }
}
