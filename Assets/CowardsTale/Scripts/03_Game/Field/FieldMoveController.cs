using UnityEngine;

/// <summary>
/// 카메라 방향 기준 필드 이동
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class FieldMoveController : MonoBehaviour
{
    /// <summary>
    /// 플레이어 이동 속도
    /// </summary>
    [Header("필드 이동")]
    [SerializeField, Min(0f)] private float m_moveSpeed = 5f;

    /// <summary>
    /// 이동 기준 카메라
    /// </summary>
    [SerializeField] private Transform m_cameraTransform;

    /// <summary>
    /// 플레이어 리지드바디
    /// </summary>
    private Rigidbody m_rigidbody;

    /// <summary>
    /// 이동과 방향별 SD에 공통으로 쓰는 카메라
    /// </summary>
    public Transform IsCameraTransform => m_cameraTransform;

    /// <summary>
    /// 정지 중에도 유지하는 월드 XZ 방향 , 처음에는 -Z
    /// </summary>
    public Vector3 IsFacingDirection { get; private set; } = Vector3.back;

    /// <summary>
    /// 리지드바디 초기화
    /// </summary>
    private void Awake()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// 이동 속도 갱신 , 정지 시 이전 방향 유지
    /// </summary>
    private void FixedUpdate()
    {
        // 대화나 메뉴가 열리면 이동 중단
        InputManager _manager = InputManager.Instance;
        Vector2 _input = _manager != null && _manager.CurrentState == InputState.Game
            ? _manager.MoveInput : Vector2.zero;

        if (_input.sqrMagnitude <= 0.01f)
        {
            MovePlayer(Vector3.zero);
            return;
        }

        IsFacingDirection = IsMoveDirection(_input);
        MovePlayer(IsFacingDirection);
    }

    /// <summary>
    /// 이동 제어 해제 시 남은 수평 속도 제거
    /// </summary>
    private void OnDisable()
    {
        if (m_rigidbody != null && !m_rigidbody.isKinematic)
            MovePlayer(Vector3.zero);
    }

    /// <summary>
    /// 카메라 기준 이동 방향 계산
    /// </summary>
    /// <param name="argInput">이동 입력</param>
    /// <returns>월드 XZ 이동 방향 , 카메라가 없으면 입력 방향</returns>
    private Vector3 IsMoveDirection(Vector2 argInput)
    {
        if (m_cameraTransform == null) return new Vector3(argInput.x, 0f, argInput.y);

        // 카메라의 오른쪽 방향을 XZ 평면에 투영
        Vector3 _right = Vector3.ProjectOnPlane(m_cameraTransform.right, Vector3.up).normalized;

        // 수평 이동 평면에서의 카메라 전방 방향
        Vector3 _forward = Vector3.Cross(_right, Vector3.up).normalized;

        return _right * argInput.x + _forward * argInput.y;
    }

    /// <summary>
    /// 수평 이동 속도 적용 , 수직 속도 유지
    /// </summary>
    /// <param name="argDirection">월드 XZ 이동 방향 , 정지 시 영벡터</param>
    private void MovePlayer(Vector3 argDirection)
    {
        // 초당 이동 거리
        Vector3 _velocity = argDirection * m_moveSpeed;
        _velocity.y = m_rigidbody.linearVelocity.y;
        m_rigidbody.linearVelocity = _velocity;
    }
}
