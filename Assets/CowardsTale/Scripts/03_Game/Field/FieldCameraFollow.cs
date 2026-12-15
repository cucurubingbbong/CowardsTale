using UnityEngine;

/// <summary>
/// 필드의 XZ 이동을 따라가는 고정 각도 카메라
/// </summary>
[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(-50)]
public sealed class FieldCameraFollow : MonoBehaviour
{
    /// <summary>
    /// 시선의 기준이 되는 플레이어 루트
    /// </summary>
    [Header("필드 연결")]
    [SerializeField] private Transform m_target;

    /// <summary>
    /// 이동 범위와 중심을 제공하는 바닥 충돌체
    /// </summary>
    [SerializeField] private BoxCollider m_field;

    /// <summary>
    /// 카메라가 움직이지 않는 중심 반경, 월드 XZ 거리
    /// </summary>
    [Header("추적 범위")]
    [SerializeField] private Vector2 m_deadZone = new Vector2(0.18f, 0.12f);

    /// <summary>
    /// 필드 가장자리에서 추적을 멈출 여백, 월드 XZ 거리
    /// </summary>
    [SerializeField] private Vector2 m_edgePadding = new Vector2(2.5f, 2.5f);

    /// <summary>
    /// 목표 위치까지의 감속 시간(초)
    /// </summary>
    [SerializeField, Min(0.01f)] private float m_smoothTime = 0.23f;

    /// <summary>
    /// 씬에서 지정한 바닥 중심과 카메라 사이의 간격
    /// </summary>
    private Vector3 m_offset;

    /// <summary>
    /// 작은 움직임을 제외한 추적 목표
    /// </summary>
    private Vector2 m_focus;

    /// <summary>
    /// 위치 보간 중 유지하는 월드 속도
    /// </summary>
    private Vector2 m_velocity;

    /// <summary>
    /// 카메라의 초기 구도 저장
    /// </summary>
    private void Awake()
    {
        if (m_target == null || m_field == null)
        {
            Debug.LogError("필드 카메라의 플레이어와 바닥을 연결해 주세요.", this);
            enabled = false;
            return;
        }

        m_offset = transform.position - m_field.bounds.center;
    }

    /// <summary>
    /// 추적 시작 위치와 이전 속도 초기화
    /// </summary>
    private void OnEnable()
    {
        m_velocity = Vector2.zero;
        m_focus = IsClampedFocus(new Vector2(m_target.position.x, m_target.position.z));
        MoveCamera(m_focus);
    }

    /// <summary>
    /// 물리 보간 이후 추적하고 방향 표시와 상호작용 UI보다 먼저 갱신
    /// </summary>
    private void LateUpdate()
    {
        if (m_target == null || m_field == null) return;

        // 흔들림을 막기 위해 여유 범위를 넘은 거리만 반영
        Vector2 _target = new Vector2(m_target.position.x, m_target.position.z);
        Vector2 _margin = Vector2.Max(m_deadZone, Vector2.zero);
        m_focus = IsClampedFocus(Vector2.Max(_target - _margin, Vector2.Min(_target + _margin, m_focus)));

        // 프레임마다 직전 속도를 이어서 감속
        Vector3 _center = transform.position - m_offset;
        Vector2 _current = new Vector2(_center.x, _center.z);
        MoveCamera(Vector2.SmoothDamp(_current, m_focus, ref m_velocity, m_smoothTime));
    }

    /// <summary>
    /// 바닥 경계 안으로 제한한 추적점
    /// </summary>
    /// <param name="argFocus">월드 XZ 목표 위치</param>
    /// <returns>양쪽 여백이 겹치는 축은 바닥 중심에 고정한 위치</returns>
    private Vector2 IsClampedFocus(Vector2 argFocus)
    {
        // 바닥의 실제 월드 범위
        Bounds _bounds = m_field.bounds;
        Vector2 _center = new Vector2(_bounds.center.x, _bounds.center.z);
        Vector2 _extent = new Vector2(_bounds.extents.x, _bounds.extents.z);
        Vector2 _limit = Vector2.Max(Vector2.zero, _extent - Vector2.Max(m_edgePadding, Vector2.zero));
        return Vector2.Max(_center - _limit, Vector2.Min(_center + _limit, argFocus));
    }

    /// <summary>
    /// 높이와 회전은 고정하고 XZ 위치만 이동
    /// </summary>
    /// <param name="argFocus">보간한 월드 XZ 추적점</param>
    private void MoveCamera(Vector2 argFocus)
    {
        transform.position = new Vector3(argFocus.x + m_offset.x, transform.position.y, argFocus.y + m_offset.z);
    }
}
