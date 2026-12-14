using Unity.Cinemachine;
using UnityEngine;

/// <summary>합 돌진과 충돌, 전장 구도 복귀</summary>
public sealed class BattleClashView : MonoBehaviour
{
    /// <summary>플레이어 표시</summary>
    [Header("합 참여 유닛")]
    [SerializeField] private ClashActor m_player;

    /// <summary>적 표시</summary>
    [SerializeField] private ClashActor m_enemy;

    /// <summary>연출 중 멈출 필드 방향 전환</summary>
    [SerializeField] private FieldAnimationController m_facing;

    /// <summary>적의 원래 위치에 있는 발밑 게이지</summary>
    [SerializeField] private Canvas m_enemyGauge;

    /// <summary>전장과 합 구도의 혼합 카메라</summary>
    [Header("카메라")]
    [SerializeField] private CinemachineMixingCamera m_mixer;

    /// <summary>평상시 전장 구도</summary>
    [SerializeField] private CinemachineCamera m_wide;

    /// <summary>두 유닛을 따라가는 합 구도</summary>
    [SerializeField] private CinemachineCamera m_closeUp;

    /// <summary>이동 시간 비율에 따른 합 구도 비중, 복귀 시 역순</summary>
    [SerializeField] private AnimationCurve m_blend = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    /// <summary>충돌 시 두 발밑 사이 거리(월드 단위)</summary>
    [Header("동작")]
    [SerializeField, Min(0f)] private float m_contactGap = 1.55f;

    /// <summary>상대를 향한 기울기(도)</summary>
    [SerializeField, Range(0f, 30f)] private float m_lean = 9f;

    /// <summary>잔상이 뒤따르는 시간(초)</summary>
    [SerializeField, Min(0f)] private float m_trailDelay = 0.035f;

    /// <summary>돌진 시간(초)</summary>
    [SerializeField, Min(0.01f)] private float m_rushTime = 0.45f;

    /// <summary>돌진 진행률, 0은 원위치, 1은 접촉</summary>
    [SerializeField] private AnimationCurve m_rush = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    /// <summary>맞붙은 자세 유지 시간(초)</summary>
    [SerializeField, Min(0f)] private float m_holdTime = 0.1f;

    /// <summary>반동과 복귀 시간(초)</summary>
    [SerializeField, Min(0.01f)] private float m_returnTime = 0.55f;

    /// <summary>반동 진행률, 1은 접촉, 0은 원위치</summary>
    [SerializeField] private AnimationCurve m_recoil = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    /// <summary>합 전용 카메라 충격</summary>
    [Header("충돌")]
    [SerializeField] private CinemachineImpulseSource m_impulse;

    /// <summary>접촉 지점의 불꽃</summary>
    [SerializeField] private ParticleSystem m_sparks;

    /// <summary>전장 영역의 섬광</summary>
    [SerializeField] private CanvasGroup m_flash;

    /// <summary>충돌 후 경과 시간(초)에 따른 섬광 불투명도</summary>
    [SerializeField] private AnimationCurve m_flashOpacity;

    /// <summary>연출 시작 후 경과 시간(초)</summary>
    private float m_elapsed;

    /// <summary>연출 전 필드 방향 전환 활성 여부</summary>
    private bool m_wasFacing;

    /// <summary>연출 전 발밑 게이지 활성 여부</summary>
    private bool m_wasShowingGauge;

    /// <summary>합 연출 재생 중인지</summary>
    public bool IsPlaying { get; private set; }

    /// <summary>연출에 필요한 유닛과 카메라, 충돌 효과 연결 여부</summary>
    private bool IsConfigured => m_player != null && m_player.IsConfigured
        && m_enemy != null && m_enemy.IsConfigured && m_enemyGauge != null
        && m_mixer != null && m_wide != null && m_closeUp != null
        && m_impulse != null && m_sparks != null && m_flash != null && m_flashOpacity != null;

    /// <summary>행동의 개별 효과 중 첫 합만 재생</summary>
    /// <param name="argAction">정산이 끝난 플레이어 행동</param>
    public void Play(BattleActionResolvedEvent argAction)
    {
        if (!isActiveAndEnabled || IsPlaying) return;

        // 스킬은 개별 공격 효과에 합 판정 보관
        for (int _index = 0; _index < argAction.Effects.Count; _index++)
        {
            if (argAction.Effects[_index].Result != BattleActionResult.Clash) continue;

            BeginClash();
            return;
        }
    }

    /// <summary>두 유닛의 현재 위치를 기준으로 합 준비</summary>
    private void BeginClash()
    {
        if (!IsConfigured)
        {
            Debug.LogWarning("합 연출의 유닛과 카메라, 효과 연결을 확인해 주세요.", this);
            return;
        }

        // 양쪽이 이미 가까우면 서로를 지나치지 않는 간격
        Vector3 _delta = m_enemy.IsPosition - m_player.IsPosition;
        Vector3 _center = (m_player.IsPosition + m_enemy.IsPosition) * 0.5f;
        Vector3 _offset = Vector3.ClampMagnitude(_delta, m_contactGap) * 0.5f;
        m_player.Prepare(_center - _offset, -m_lean);
        m_enemy.Prepare(_center + _offset, m_lean);

        m_wasFacing = m_facing != null && m_facing.enabled;
        m_wasShowingGauge = m_enemyGauge.enabled;
        if (m_wasFacing) m_facing.enabled = false;
        m_enemyGauge.enabled = false;
        m_elapsed = 0f;
        IsPlaying = true;
    }

    /// <summary>한 시간축에서 동작과 구도 갱신, 접촉 순간에만 충격 발생</summary>
    private void Update()
    {
        if (!IsPlaying) return;
        if (!IsConfigured)
        {
            Restore();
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

    /// <summary>두 유닛과 카메라의 현재 구도 적용</summary>
    /// <param name="argProgress">접촉 지점까지의 이동 비율</param>
    /// <param name="argTrail">잔상의 이동 비율</param>
    /// <param name="argTime">전장에서 합 구도까지의 시간 비율</param>
    private void Draw(float argProgress, float argTrail, float argTime)
    {
        m_player.Draw(argProgress, argTrail);
        m_enemy.Draw(argProgress, argTrail);

        // 전장과 합 카메라의 가중치 합은 1
        float _weight = Mathf.Clamp01(m_blend.Evaluate(argTime));
        m_mixer.SetWeight(m_wide, 1f - _weight);
        m_mixer.SetWeight(m_closeUp, _weight);
    }

    /// <summary>씬 전환이나 비활성화로 연출 중단</summary>
    private void OnDisable()
    {
        if (IsPlaying) Restore();
    }

    /// <summary>전장 구도와 유닛, 방향 전환의 원래 상태 복원</summary>
    private void Restore()
    {
        IsPlaying = false;
        m_player.Restore();
        m_enemy.Restore();
        if (m_mixer != null && m_wide != null && m_closeUp != null)
        {
            m_mixer.SetWeight(m_wide, 1f);
            m_mixer.SetWeight(m_closeUp, 0f);
        }

        if (m_sparks != null) m_sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (m_flash != null) m_flash.alpha = 0f;
        if (m_enemyGauge != null) m_enemyGauge.enabled = m_wasShowingGauge;
        if (m_facing != null) m_facing.enabled = m_wasFacing;
    }
}
