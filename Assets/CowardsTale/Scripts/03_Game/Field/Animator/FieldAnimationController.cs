using UnityEngine;

/// <summary>
/// 카메라에서 본 플레이어의 방향별 SD 표시
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class FieldAnimationController : MonoBehaviour
{
    /// <summary>
    /// 마지막 이동 방향과 이동 기준 카메라
    /// </summary>
    [SerializeField] private FieldMoveController m_movement;

    /// <summary>
    /// 정면부터 오른쪽 옆모습 방향으로 등분한 스프라이트
    /// </summary>
    [Header("방향별 SD 스프라이트")]
    [Tooltip("4방향은 정면, 오른쪽, 뒷면, 왼쪽 순서. 빈 칸은 반대편 그림을 좌우 반전")]
    [SerializeField] private Sprite[] m_directionSprites;

    /// <summary>
    /// 경계에서 방향 변경을 늦출 여유 각도(도)
    /// </summary>
    [SerializeField, Range(0f, 10f)] private float m_angleMargin = 3f;

    /// <summary>
    /// 플레이어 표시
    /// </summary>
    [SerializeField] private SpriteRenderer m_spriteRenderer;

    /// <summary>
    /// 원근과 직교 투영의 관찰 방향 구분
    /// </summary>
    private Camera m_camera;

    /// <summary>
    /// 현재 방향 번호, -1은 표시 전
    /// </summary>
    private int m_directionIndex = -1;

    /// <summary>
    /// 이동 기준 카메라와 방향별 이미지 연결 확인
    /// </summary>
    private void Awake()
    {
        if (m_spriteRenderer == null) m_spriteRenderer = GetComponent<SpriteRenderer>();

        if (m_movement == null || m_movement.IsCameraTransform == null ||
            !m_movement.IsCameraTransform.TryGetComponent(out m_camera) ||
            m_directionSprites == null || m_directionSprites.Length == 0)
        {
            Debug.LogError("필드 이동, 카메라와 방향별 SD 연결을 확인해 주세요.", this);
            enabled = false;
        }
    }

    /// <summary>
    /// 재활성화 후 첫 프레임에 방향 갱신
    /// </summary>
    private void OnEnable()
    {
        m_directionIndex = -1;
    }

    /// <summary>
    /// 정지 중에도 카메라 위치에 맞춰 보이는 면 갱신
    /// </summary>
    private void LateUpdate()
    {
        if (m_camera == null || m_movement == null) return;

        // 원근 카메라는 발에서 렌즈까지, 직교 카메라는 시선의 역방향
        Transform _camera = m_camera.transform;
        Vector3 _toCamera = m_camera.orthographic ? -_camera.forward : _camera.position - transform.position;
        _toCamera.y = 0f;

        // 수직으로 내려다볼 때 화면 아래쪽을 정면으로 사용
        if (_toCamera.sqrMagnitude < 0.0001f)
            _toCamera = Vector3.Cross(Vector3.up, _camera.right);

        // 정면 0도, 오른쪽 90도, 뒷면 180도
        float _angle = Vector3.SignedAngle(m_movement.IsFacingDirection, _toCamera, Vector3.up);
        UpdateDirectionSprite(_angle);
    }

    /// <summary>
    /// 현재 구간을 벗어난 경우에만 그림 교체와 좌우 반전
    /// </summary>
    /// <param name="argAngle">캐릭터 정면에서 카메라까지의 수평각(도)</param>
    private void UpdateDirectionSprite(float argAngle)
    {
        // 한 그림이 담당하는 각도와 경계 여유
        int _count = m_directionSprites.Length;
        float _step = 360f / _count;
        float _margin = Mathf.Min(m_angleMargin, _step * 0.25f);
        if (m_directionIndex >= 0 &&
            Mathf.Abs(Mathf.DeltaAngle(m_directionIndex * _step, argAngle)) <= _step * 0.5f + _margin) return;

        // 첫 구간과 마지막 구간 사이도 같은 기준으로 처리
        int _index = Mathf.FloorToInt(Mathf.Repeat(argAngle + _step * 0.5f, 360f) / _step) % _count;
        bool _mirror = m_directionSprites[_index] == null;
        Sprite _sprite = m_directionSprites[_mirror ? (_count - _index) % _count : _index];
        if (_sprite == null) return;

        m_directionIndex = _index;
        m_spriteRenderer.sprite = _sprite;
        m_spriteRenderer.flipX = _mirror;
    }
}
