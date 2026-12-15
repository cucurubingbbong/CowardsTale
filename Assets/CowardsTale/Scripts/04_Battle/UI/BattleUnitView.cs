using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

/// <summary>
/// 발밑 상태, 머리 위 선택 영역과 빌보드 외곽선
/// </summary>
public sealed class BattleUnitView : MonoBehaviour
{
    /// <summary>
    /// 실제 발 위치와 원본 그림
    /// </summary>
    [SerializeField] private SpriteRenderer m_actor;

    /// <summary>
    /// 투명한 여백을 제외한 그림의 월드 크기
    /// </summary>
    [SerializeField] private Vector2 m_size;

    /// <summary>
    /// 전장 또는 수첩에 적힌 유닛 이름
    /// </summary>
    [SerializeField] private TMP_Text m_name;

    /// <summary>
    /// 발밑 게이지 묶음
    /// </summary>
    [SerializeField] private GameObject m_foot;

    /// <summary>
    /// 화면에 투영한 캐릭터 영역
    /// </summary>
    [SerializeField] private RectTransform m_body;

    /// <summary>
    /// 머리 위 준비 표식 또는 공격 슬롯
    /// </summary>
    [SerializeField] private RectTransform m_head;

    /// <summary>
    /// 현재 체력
    /// </summary>
    [SerializeField] private TMP_Text m_label;

    /// <summary>
    /// 남은 체력
    /// </summary>
    [SerializeField] private Image m_hp;

    /// <summary>
    /// 플레이어 또는 가장 먼저 찰 적 슬롯의 ATB
    /// </summary>
    [SerializeField] private Image m_atb;

    /// <summary>
    /// 발밑 진영 표시
    /// </summary>
    [SerializeField] private SpriteRenderer m_tile;

    /// <summary>
    /// 상대까지의 거리, 플레이어는 생략
    /// </summary>
    [SerializeField] private TMP_Text m_distance;

    /// <summary>
    /// 선택된 적 표시
    /// </summary>
    [SerializeField] private GameObject m_pointer;

    /// <summary>
    /// 선택 테두리 두께
    /// </summary>
    private static readonly int m_outline = Shader.PropertyToID("_OutlineWidth");

    /// <summary>
    /// 공용 머티리얼을 유지할 렌더러별 값
    /// </summary>
    private MaterialPropertyBlock m_properties;

    /// <summary>
    /// 현재 외곽선 표시 상태
    /// </summary>
    private bool m_hover;

    /// <summary>
    /// 마지막으로 그린 체력
    /// </summary>
    private int m_lastHp = -1;

    /// <summary>
    /// 정보 창 뒤의 유닛을 숨기기 전 캐릭터와 발판의 투명도
    /// </summary>
    private Vector2 m_opacity;

    /// <summary>
    /// 캐릭터와 발판을 함께 표시할 비율
    /// </summary>
    private float m_visibility = 1f;

    /// <summary>
    /// 지도와 상세 정보에 공통으로 쓰는 이름
    /// </summary>
    public string IsName => m_name.text;

    /// <summary>
    /// 카메라 구도 기준인 월드 발 위치
    /// </summary>
    public Vector3 IsFoot => m_actor.transform.position;

    /// <summary>
    /// 머리까지의 높이(월드 단위)
    /// </summary>
    public float IsHeight => m_size.y;

    /// <summary>
    /// 정보 창과 겹치는 이름표와 게이지 표시 전환
    /// </summary>
    /// <param name="argSubject">정보 창에서 살펴보는 유닛, 비어 있으면 전체 복원</param>
    public void ShowStatus(BattleUnitView argSubject)
    {
        m_head.gameObject.SetActive(argSubject == null);
        m_foot.SetActive(argSubject == null);
        m_body.gameObject.SetActive(argSubject == null || argSubject == this);
    }

    /// <summary>
    /// 살펴보는 유닛만 남기고 나머지는 서서히 숨김
    /// </summary>
    private void Update()
    {
        // 그림이 숨겨지면 같은 영역의 클릭도 차단
        float _target = m_body.gameObject.activeSelf ? 1f : 0f;
        if (m_visibility == _target) return;
        Fade(Mathf.MoveTowards(m_visibility, _target, Time.unscaledDeltaTime / .18f));
    }

    /// <summary>
    /// 캐릭터와 발판의 원래 색을 유지한 채 투명도 조절
    /// </summary>
    /// <param name="argRatio">0이면 숨김, 1이면 복원</param>
    private void Fade(float argRatio)
    {
        // 발판마다 원래 투명도가 다름
        Color _actor = m_actor.color;
        Color _tile = m_tile.color;
        if (m_visibility == 1f) m_opacity = new Vector2(_actor.a, _tile.a);
        m_visibility = argRatio;
        _actor.a = m_opacity.x * argRatio;
        _tile.a = m_opacity.y * argRatio;
        m_actor.color = _actor;
        m_tile.color = _tile;
    }

    /// <summary>
    /// 공격 연결선 시작 위치
    /// </summary>
    public Vector3 IsCenter => m_body.TransformPoint(m_body.rect.center);

    /// <summary>
    /// 카메라 이동에 맞춘 유닛과 상태 표시
    /// </summary>
    /// <param name="argCamera">전장 카메라</param>
    /// <param name="argUnit">체력 소유자</param>
    /// <param name="argAtb">발밑 ATB</param>
    /// <param name="argPlaying">공격 연출 중이면 사망 처리 보류</param>
    /// <param name="argPointed">머리 위 슬롯을 가리키는지</param>
    public void Repaint(Camera argCamera, BattleUnit argUnit, float argAtb, bool argPlaying, bool argPointed)
    {
        if (!argUnit.IsAlive && !argPlaying)
        {
            m_actor.enabled = false;
            m_tile.enabled = false;
            gameObject.SetActive(false);
            return;
        }

        m_tile.enabled = !argPlaying;
        gameObject.SetActive(!argPlaying);
        if (argPlaying) return;

        // 셰이더와 같은 카메라의 위쪽 축으로 발에서 머리까지 투영
        Vector3 _foot = argCamera.WorldToScreenPoint(m_actor.transform.position);
        Vector3 _top = argCamera.WorldToScreenPoint(m_actor.transform.position + argCamera.transform.up * m_size.y);
        transform.position = _foot;
        float _height = transform.InverseTransformPoint(_top).y;
        m_body.sizeDelta = new Vector2(_height * m_size.x / m_size.y, _height);
        m_head.anchoredPosition = Vector2.up * _height;
        Highlight(m_body.gameObject.activeSelf && (argPointed ||
            RectTransformUtility.RectangleContainsScreenPoint(m_body, Input.mousePosition)));

        if (m_lastHp != argUnit.IsHp)
        {
            m_lastHp = argUnit.IsHp;
            m_label.SetText("HP  {0} / {1}", m_lastHp, argUnit.IsMaxHp);
            m_hp.fillAmount = (float)m_lastHp / argUnit.IsMaxHp;
        }
        m_atb.fillAmount = argAtb / BattleTurn.MaxAtb;
    }

    /// <summary>
    /// 대상 거리와 선택 표시
    /// </summary>
    /// <param name="argDistance">현재 플레이어와의 거리(칸)</param>
    /// <param name="argSelected">지정된 상대인지</param>
    public void Mark(int argDistance, bool argSelected)
    {
        m_distance.SetText("{0}칸", argDistance);
        m_pointer.SetActive(argSelected);
    }

    /// <summary>
    /// 커서가 가리키는 그림에만 노란색 외곽선 적용
    /// </summary>
    /// <param name="argActive">커서가 몸이나 슬롯 위에 있는지</param>
    private void Highlight(bool argActive)
    {
        if (m_hover == argActive || m_actor == null) return;
        m_hover = argActive;
        m_properties ??= new MaterialPropertyBlock();
        m_actor.GetPropertyBlock(m_properties);
        m_properties.SetFloat(m_outline, m_hover ? Mathf.Max(2f, Screen.height / 245f) : 0f);
        m_actor.SetPropertyBlock(m_properties);
    }

    /// <summary>
    /// 연출이나 씬 전환 전 투명도 복구와 외곽선 해제
    /// </summary>
    private void OnDisable()
    {
        if (m_visibility < 1f && m_actor != null && m_tile != null) Fade(1f);
        Highlight(false);
    }
}
