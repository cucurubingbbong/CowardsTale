using UnityEngine;

/// <summary>
/// 카메라 기준 필드 이동과 플레이어의 수평 속도 제어
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class FieldMoveController : MonoBehaviour
{
    [Header("Movement Settings")]

    // 플레이어의 이동 속도
    [SerializeField, Min(0f)] private float m_moveSpeed = 5f;

    // 이동 방향의 기준이 되는 카메라
    [SerializeField] private Transform m_cameraTransform;

    // 플레이어의 Rigidbody 컴포넌트
    private Rigidbody m_rigidbody;

    /// <summary>
    /// 이동과 방향별 SD에 공통으로 쓰는 카메라
    /// </summary>
    public Transform IsCameraTransform => m_cameraTransform;

    /// <summary>
    /// 정지 중에도 유지하는 월드 XZ 방향, 처음에는 -Z
    /// </summary>
    public Vector3 IsFacingDirection { get; private set; } = Vector3.back;

    /// <summary>
    /// 이동에 필요한 컴포넌트를 초기화합니다.
    /// </summary>
    private void Awake()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// 물리 갱신마다 이동 속도 적용, 정지 중에는 마지막 방향 유지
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

        IsFacingDirection = CalculateMoveDirection(_input);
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
    /// 입력 벡터를 월드 공간의 이동 방향으로 변환합니다.
    /// 카메라가 존재하면 카메라 방향을 기준으로 계산합니다.
    /// </summary>
    /// <param name="argInput">사용자의 이동 입력 벡터</param>
    /// <returns>월드 공간에서의 이동 방향을 반환합니다.</returns>
    private Vector3 CalculateMoveDirection(Vector2 argInput)
    {
        if (m_cameraTransform == null) return new Vector3(argInput.x, 0f, argInput.y);

        // 카메라의 오른쪽 방향을 XZ 평면에 투영
        Vector3 _right = Vector3.ProjectOnPlane(m_cameraTransform.right,Vector3.up).normalized;

        // 수평 이동 평면에서의 카메라 전방 방향
        Vector3 _forward = Vector3.Cross(_right,Vector3.up).normalized;

        return _right * argInput.x + _forward * argInput.y;
    }

    /// <summary>
    /// 중력은 유지하고 수평 속도만 적용, 벽과의 접촉은 물리 엔진에서 처리
    /// </summary>
    /// <param name="argDirection">월드 XZ 이동 방향, 정지 시 영벡터</param>
    private void MovePlayer(Vector3 argDirection)
    {
        // 초당 이동 거리
        Vector3 _velocity = argDirection * m_moveSpeed;
        _velocity.y = m_rigidbody.linearVelocity.y;
        m_rigidbody.linearVelocity = _velocity;
    }
}
