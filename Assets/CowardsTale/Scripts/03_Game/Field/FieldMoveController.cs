using UnityEngine;

/// <summary>
/// 필드에서 플레이어의 이동을 처리합니다.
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
    /// 이동에 필요한 컴포넌트를 초기화합니다.
    /// </summary>
    private void Awake()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (InputManager.Instance == null)
            return;

        // 현재 이동 입력
        Vector2 _input = InputManager.Instance.MoveInput;

        if (_input.sqrMagnitude <= 0.01f)
            return;

        // 최종 이동 방향
        Vector3 _direction = CalculateMoveDirection(_input);

        MovePlayer(_direction);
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
    /// 지정된 방향으로 플레이어를 이동시킵니다.
    /// </summary>
    /// <param name="argDirection">플레이어의 이동 방향</param>
    private void MovePlayer(Vector3 argDirection)
    {
        // 물리 갱신 주기당 이동량
        Vector3 _movement = argDirection * m_moveSpeed * Time.fixedDeltaTime;

        m_rigidbody.MovePosition(m_rigidbody.position + _movement);
    }
}