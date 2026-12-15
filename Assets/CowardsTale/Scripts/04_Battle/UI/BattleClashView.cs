using TMPro;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// 합 돌진과 충돌 , 전장 구도 복귀
/// </summary>
public sealed class BattleClashView : MonoBehaviour
{
    /// <summary>
    /// 플레이어 표시
    /// </summary>
    [Header("합 참여 유닛")]
    [SerializeField] private ClashActor m_player;

    /// <summary>
    /// 전장 배치 순서의 적 표시
    /// </summary>
    [SerializeField] private ClashActor[] m_enemies;

    /// <summary>
    /// 이번 행동에 참여하는 적
    /// </summary>
    private ClashActor m_enemy;

    /// <summary>
    /// 연출 중 멈출 필드 방향 전환
    /// </summary>
    [SerializeField] private FieldAnimationController m_facing;

    /// <summary>
    /// 플레이어와 지정한 적의 충돌 중심
    /// </summary>
    [SerializeField] private CinemachineTargetGroup m_pair;

    /// <summary>
    /// 플레이어 선택 구도
    /// </summary>
    [SerializeField] private CinemachineCamera m_focus;

    /// <summary>
    /// 유닛 정보 확인용 카메라
    /// </summary>
    [SerializeField] private CinemachineCamera m_inspect;

    /// <summary>
    /// 정보 창의 대상 , 닫으면 null
    /// </summary>
    private BattleUnitView m_subject;

    /// <summary>
    /// 화면에서 유닛 중심과 키가 차지할 비율
    /// </summary>
    private Vector3 m_frame;

    /// <summary>
    /// 정보 구도 전환 진행도
    /// </summary>
    private float m_inspectWeight;

    /// <summary>
    /// 전장과 선택 카메라의 기본 시야각
    /// </summary>
    private Vector2 m_baseFov;

    /// <summary>
    /// 마지막으로 적용한 화면 비율
    /// </summary>
    private float m_aspect;

    /// <summary>
    /// 선택 구도로 전환하는 시간(초)
    /// </summary>
    [SerializeField, Min(.01f)] private float m_focusTime = .36f;

    /// <summary>
    /// 선택 구도로 이동할지
    /// </summary>
    private bool m_selected;

    /// <summary>
    /// 현재 선택 구도 비율
    /// </summary>
    private float m_focusWeight;

    /// <summary>
    /// 전장과 합 구도의 혼합 카메라
    /// </summary>
    [Header("카메라")]
    [SerializeField] private CinemachineMixingCamera m_mixer;

    /// <summary>
    /// 평상시 전장 구도
    /// </summary>
    [SerializeField] private CinemachineCamera m_wide;

    /// <summary>
    /// 두 유닛을 따라가는 합 구도
    /// </summary>
    [SerializeField] private CinemachineCamera m_closeUp;

    /// <summary>
    /// 이동 시간 비율에 따른 합 구도 비중 , 복귀 시 역순
    /// </summary>
    [SerializeField] private AnimationCurve m_blend = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    /// <summary>
    /// 충돌 시 두 발밑 사이 거리(월드 단위)
    /// </summary>
    [Header("동작")]
    [SerializeField, Min(0f)] private float m_contactGap = 1.55f;

    /// <summary>
    /// 상대를 향한 기울기(도)
    /// </summary>
    [SerializeField, Range(0f, 30f)] private float m_lean = 9f;

    /// <summary>
    /// 잔상이 뒤따르는 시간(초)
    /// </summary>
    [SerializeField, Min(0f)] private float m_trailDelay = 0.035f;

    /// <summary>
    /// 돌진 시간(초)
    /// </summary>
    [SerializeField, Min(0.01f)] private float m_rushTime = 0.45f;

    /// <summary>
    /// 돌진 진행률 , 0은 원위치 , 1은 접촉
    /// </summary>
    [SerializeField] private AnimationCurve m_rush = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    /// <summary>
    /// 맞붙은 자세 유지 시간(초)
    /// </summary>
    [SerializeField, Min(0f)] private float m_holdTime = 0.1f;

    /// <summary>
    /// 반동과 복귀 시간(초)
    /// </summary>
    [SerializeField, Min(0.01f)] private float m_returnTime = 0.55f;

    /// <summary>
    /// 반동 진행률 , 1은 접촉 , 0은 원위치
    /// </summary>
    [SerializeField] private AnimationCurve m_recoil = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    /// <summary>
    /// 합 전용 카메라 충격
    /// </summary>
    [Header("충돌")]
    [SerializeField] private CinemachineImpulseSource m_impulse;

    /// <summary>
    /// 접촉 지점의 불꽃
    /// </summary>
    [SerializeField] private ParticleSystem m_sparks;

    /// <summary>
    /// 전장 영역의 섬광
    /// </summary>
    [SerializeField] private CanvasGroup m_flash;

    /// <summary>
    /// 충돌 후 경과 시간(초)에 따른 섬광 불투명도
    /// </summary>
    [SerializeField] private AnimationCurve m_flashOpacity;

    /// <summary>
    /// 연출 시작 후 경과 시간(초)
    /// </summary>
    private float m_elapsed;

    /// <summary>
    /// 연출 전 필드 방향 전환 활성 여부
    /// </summary>
    private bool m_wasFacing;

    /// <summary>
    /// 화면 위치 계산용 카메라
    /// </summary>
    [SerializeField] private Camera m_camera;

    /// <summary>
    /// 충돌 시 실제 피해량과 방어 결과
    /// </summary>
    [SerializeField] private TMP_Text m_hitText;

    /// <summary>
    /// 일반 행동의 왕복 시간(초)
    /// </summary>
    [SerializeField, Min(.1f)] private float m_actionTime = .65f;

    /// <summary>
    /// 같은 행동의 전체 피해량
    /// </summary>
    private int m_damage;

    /// <summary>
    /// 이번 행동의 첫 판정
    /// </summary>
    private BattleEffectResult m_effect;

    /// <summary>
    /// 플레이어가 행동 중인지
    /// </summary>
    private bool m_playerAction;

    /// <summary>
    /// 합 구도를 쓸지
    /// </summary>
    private bool IsClash => m_effect.IsResult == BattleActionResult.Clash;

    /// <summary>
    /// 행동 연출 재생 중인지
    /// </summary>
    public bool IsPlaying { get; private set; }

    /// <summary>
    /// 정보 창과 카메라가 공유하는 전환 비율
    /// </summary>
    public float IsInspectBlend => Mathf.SmoothStep(0f, 1f, m_inspectWeight);

    /// <summary>
    /// 연출에 필요한 유닛과 카메라 , 충돌 효과 연결 여부
    /// </summary>
    private bool IsConfigured => m_player != null && m_player.IsConfigured
        && m_enemy != null && m_enemy.IsConfigured && m_pair != null && m_focus != null
        && m_mixer != null && m_wide != null && m_closeUp != null
        && m_impulse != null && m_sparks != null && m_flash != null && m_flashOpacity != null;

    /// <summary>
    /// 플레이어의 시작 칸
    /// </summary>
    public Vector2Int IsPlayerCell => IsCell(m_player);

    /// <summary>
    /// 적의 시작 칸
    /// </summary>
    /// <param name="argIndex">배치 순서</param>
    /// <returns>전장 좌표</returns>
    public Vector2Int IsEnemyCell(int argIndex) => IsCell(m_enemies[argIndex]);

    /// <summary>
    /// 바닥의 발 위치를 전장 칸으로 변환
    /// </summary>
    /// <param name="argActor">전투 유닛</param>
    /// <returns>월드 X , Z 기준 칸 좌표</returns>
    private Vector2Int IsCell(ClashActor argActor)
    {
        // 돌진 전의 유닛 루트 위치
        Vector3 _position = argActor.IsView.transform.parent.position;
        return Vector2Int.RoundToInt(new Vector2(_position.x, _position.z));
    }

    /// <summary>
    /// 거리 조절 후 발 위치 변경
    /// </summary>
    /// <param name="argCell">이동한 칸</param>
    public void MovePlayer(Vector2Int argCell)
    {
        // 합 연출의 원점도 함께 이동
        Transform _root = m_player.IsView.transform.parent;
        _root.position = new Vector3(argCell.x, _root.position.y, argCell.y);
    }

    /// <summary>
    /// 기준 화면의 카메라 시야각 보관
    /// </summary>
    private void Awake()
    {
        m_baseFov = new Vector2(m_wide.Lens.FieldOfView, m_focus.Lens.FieldOfView);
        FitCamera();
    }

    /// <summary>
    /// 16대 9보다 좁은 화면의 시야각 보정
    /// </summary>
    private void FitCamera()
    {
        if (Mathf.Approximately(m_aspect, m_camera.aspect)) return;
        m_aspect = m_camera.aspect;
        // 가로 시야각을 유지하는 세로 시야각 보정
        float _ratio = Mathf.Max(1f, (16f / 9f) / Mathf.Max(.1f, m_aspect));
        m_wide.Lens.FieldOfView = 2f * Mathf.Atan(Mathf.Tan(m_baseFov.x * Mathf.Deg2Rad * .5f) * _ratio) * Mathf.Rad2Deg;
        m_focus.Lens.FieldOfView = 2f * Mathf.Atan(Mathf.Tan(m_baseFov.y * Mathf.Deg2Rad * .5f) * _ratio) * Mathf.Rad2Deg;
    }

    /// <summary>
    /// 전장과 선택 구도 전환
    /// </summary>
    /// <param name="argSelected">플레이어 선택 상태</param>
    public void Focus(bool argSelected)
    {
        m_subject = null;
        m_selected = argSelected;
    }

    /// <summary>
    /// 정보 창 위치에 맞춘 유닛 배치
    /// </summary>
    /// <param name="argUnit">카메라가 따라갈 대상</param>
    /// <param name="argPlayer">플레이어면 왼쪽 , 적이면 오른쪽</param>
    /// <param name="argBook">수첩이 열려 있는지</param>
    public void Inspect(BattleUnitView argUnit, bool argPlayer, bool argBook)
    {
        m_subject = argUnit;
        m_frame = new Vector3(argPlayer ? .32f : .68f, argBook ? .69f : .5f, argBook ? .31f : .44f);
    }

    /// <summary>
    /// 발 위치와 키 기준 카메라 위치 계산
    /// </summary>
    private void FrameUnit()
    {
        // 세로 시야각으로 화면에 들어올 월드 높이와 깊이 계산
        Transform _camera = m_inspect.transform;
        float _height = m_subject.IsHeight / m_frame.z;
        float _depth = _height * .5f / Mathf.Tan(m_inspect.Lens.FieldOfView * Mathf.Deg2Rad * .5f);
        Vector3 _center = m_subject.IsFoot + _camera.up * (m_subject.IsHeight * .5f);

        // 정보 창 반대쪽에 유닛 중심 배치
        Vector3 _position = _center - _camera.forward * _depth
            - _camera.right * ((m_frame.x - .5f) * _height * m_aspect)
            - _camera.up * ((m_frame.y - .5f) * _height);

        // 대상 변경 시 현재 카메라 위치부터 이동
        float _step = m_inspectWeight == 0f ? 1f : 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime / m_focusTime);
        _camera.position = Vector3.Lerp(_camera.position, _position, _step);
    }

    /// <summary>
    /// 행동 대상과 공격 연출 설정
    /// </summary>
    /// <param name="argAction">행동 정산 결과</param>
    /// <param name="argEnemyIndex">상대 배치 순서</param>
    /// <param name="argPlayer">플레이어 행동인지</param>
    public void Play(BattleActionResolvedEvent argAction, int argEnemyIndex, bool argPlayer)
    {
        if (!isActiveAndEnabled || IsPlaying || argAction.IsEffects.Count == 0) return;
        m_enemy = m_enemies[argEnemyIndex];
        m_effect = argAction.IsEffects[0];
        m_playerAction = argPlayer;
        m_damage = 0;

        // 다단 공격 피해량 합산 , 합 연출 우선
        foreach (BattleEffectResult _effect in argAction.IsEffects)
        {
            m_damage += _effect.IsDamage;
            if (_effect.IsResult == BattleActionResult.Clash) m_effect = _effect;
        }
        if (!IsConfigured)
        {
            Debug.LogWarning("합 연출의 유닛과 카메라, 효과 연결을 확인해 주세요.", this);
            return;
        }

        m_pair.Targets[1].Object = m_enemy.IsView.transform;
        // 일방공격은 공격자만 접근, 합은 양쪽이 중앙으로 이동
        Vector3 _delta = m_enemy.IsPosition - m_player.IsPosition;
        Vector3 _travel = _delta - Vector3.ClampMagnitude(_delta, m_contactGap);
        float _player = IsClash ? .5f : argPlayer ? 1f : 0f;
        float _enemy = IsClash ? .5f : argPlayer ? 0f : 1f;
        if (m_effect.IsResult == BattleActionResult.Guard) _player = .025f;
        m_player.Prepare(m_player.IsPosition + _travel * _player, _player > 0f ? -m_lean : 0f);
        m_enemy.Prepare(m_enemy.IsPosition - _travel * _enemy, _enemy > 0f ? m_lean : 0f);

        m_wasFacing = m_facing != null && m_facing.enabled;
        if (m_wasFacing) m_facing.enabled = false;
        Focus(false);
        m_elapsed = 0f;
        IsPlaying = true;
    }

    /// <summary>
    /// 돌진과 카메라 갱신 , 충돌 시 화면 흔들림
    /// </summary>
    private void Update()
    {
        FitCamera();
        // 정보 창을 닫으면 이전 구도로 복귀
        if (m_subject != null) FrameUnit();
        float _step = Time.unscaledDeltaTime / m_focusTime;
        m_inspectWeight = Mathf.MoveTowards(m_inspectWeight, m_subject != null ? 1f : 0f, _step);
        m_focusWeight = Mathf.MoveTowards(m_focusWeight, m_selected ? 1f : 0f, _step);
        if (!IsPlaying)
        {
            Blend(0f);
            return;
        }
        if (!IsConfigured)
        {
            Restore();
            return;
        }

        if (!IsClash)
        {
            DrawAction();
            return;
        }

        // 프레임이 길어도 접촉 자세를 최소 한 번 표시
        bool _rushing = m_elapsed < m_rushTime;
        m_elapsed += Time.deltaTime;
        if (m_elapsed < m_rushTime)
        {
            // 돌진 구간의 현재 시점과 잔상 시점
            float _time = m_elapsed / m_rushTime;
            float _trail = Mathf.Max(0f, m_elapsed - m_trailDelay) / m_rushTime;
            Draw(m_rush.Evaluate(_time), m_rush.Evaluate(_trail), _time);
            return;
        }

        if (_rushing)
        {
            m_elapsed = m_rushTime;
            Draw(1f, 1f, 1f);
            m_impulse.GenerateImpulse();
            m_sparks.Play();
        }

        // 충돌 후 경과 시간(초)
        float _sinceHit = m_elapsed - m_rushTime;
        m_flash.alpha = m_flashOpacity.Evaluate(_sinceHit);
        ShowHit(_sinceHit / (m_holdTime + m_returnTime));
        if (_sinceHit <= m_holdTime) return;

        // 정지 구간을 제외한 복귀 비율
        float _returnProgress = (_sinceHit - m_holdTime) / m_returnTime;
        if (_returnProgress >= 1f)
        {
            Restore();
            return;
        }

        // 반동 중에는 잔상 없이 두 유닛만 표시
        float _progress = m_recoil.Evaluate(_returnProgress);
        Draw(_progress, _progress, 1f - _returnProgress);
    }

    /// <summary>
    /// 두 유닛과 카메라의 현재 구도 적용
    /// </summary>
    /// <param name="argProgress">접촉 지점까지의 이동 비율</param>
    /// <param name="argTrail">잔상의 이동 비율</param>
    /// <param name="argTime">전장에서 합 구도까지의 시간 비율</param>
    private void Draw(float argProgress, float argTrail, float argTime)
    {
        m_player.Draw(argProgress, argTrail);
        m_enemy.Draw(argProgress, argTrail);

        Blend(Mathf.Clamp01(m_blend.Evaluate(argTime)));
    }

    /// <summary>
    /// 일방공격 돌진과 방어 자세 , 피격 표시
    /// </summary>
    private void DrawAction()
    {
        // 전반부는 접근, 후반부는 복귀
        m_elapsed += Time.deltaTime;
        float _time = Mathf.Clamp01(m_elapsed / m_actionTime);
        float _progress = Mathf.SmoothStep(0f, 1f, 1f - Mathf.Abs(_time * 2f - 1f));
        m_player.Draw(_progress, _progress);
        m_enemy.Draw(_progress, _progress);
        Blend(0f);
        if (_time >= .5f) ShowHit(_time * 2f - 1f);
        if (_time >= 1f) Restore();
    }

    /// <summary>
    /// 충돌 지점에서 위로 사라지는 판정 결과
    /// </summary>
    /// <param name="argProgress">피격부터 복귀까지의 비율</param>
    private void ShowHit(float argProgress)
    {
        // 합 패배 시 시전자에게 피해 표시
        bool _onPlayer = !m_playerAction || m_effect.IsResult == BattleActionResult.Guard
            || (IsClash && m_effect.IsCounterPower > m_effect.IsValue);
        Vector3 _point = _onPlayer ? m_player.IsPosition : m_enemy.IsPosition;
        if (!m_hitText.gameObject.activeSelf)
        {
            m_hitText.gameObject.SetActive(true);
            m_hitText.text = m_effect.IsResult switch
            {
                BattleActionResult.Guard => "방어",
                BattleActionResult.GuardedEnemyAttack => "막기",
                BattleActionResult.Clash => m_damage == 0 ? "합  무승부" : $"합  -{m_damage}",
                _ => $"-{m_damage}"
            };
        }
        m_hitText.rectTransform.position = m_camera.WorldToScreenPoint(
            _point + m_camera.transform.up * ((_onPlayer ? 3.5f : 2.1f) + argProgress * .66f));
        m_hitText.alpha = Mathf.Clamp01((1f - argProgress) * 3f);
    }

    /// <summary>
    /// 카메라 가중치 설정 , 전체 합은 1
    /// </summary>
    /// <param name="argClash">합 카메라 비중</param>
    private void Blend(float argClash)
    {
        // 합 연출 후 남은 비중을 조사와 기본 구도에 배분
        float _inspect = IsInspectBlend * (1f - argClash);
        float _rest = 1f - argClash - _inspect;
        float _focus = Mathf.SmoothStep(0f, 1f, m_focusWeight) * _rest;
        m_mixer.SetWeight(m_inspect, _inspect);
        m_mixer.SetWeight(m_focus, _focus);
        m_mixer.SetWeight(m_wide, _rest - _focus);
        m_mixer.SetWeight(m_closeUp, argClash);
    }

    /// <summary>
    /// 씬 전환이나 비활성화로 연출 중단
    /// </summary>
    private void OnDisable()
    {
        Focus(false);
        m_inspectWeight = 0f;
        m_focusWeight = 0f;
        if (IsPlaying) Restore();
        else if (m_mixer != null && m_inspect != null && m_focus != null && m_wide != null && m_closeUp != null) Blend(0f);
    }

    /// <summary>
    /// 전장 구도와 유닛 , 방향 전환의 원래 상태 복원
    /// </summary>
    private void Restore()
    {
        IsPlaying = false;
        m_player.Restore();
        m_enemy.Restore();
        if (m_mixer != null && m_wide != null && m_closeUp != null)
        {
            if (m_inspect != null) m_mixer.SetWeight(m_inspect, 0f);
            if (m_focus != null) m_mixer.SetWeight(m_focus, 0f);
            m_mixer.SetWeight(m_wide, 1f);
            m_mixer.SetWeight(m_closeUp, 0f);
        }

        if (m_sparks != null) m_sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (m_flash != null) m_flash.alpha = 0f;
        if (m_hitText != null) m_hitText.gameObject.SetActive(false);
        if (m_facing != null) m_facing.enabled = m_wasFacing;
    }
}
