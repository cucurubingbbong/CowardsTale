using System;
using UnityEngine;

/// <summary>
/// 합에 참여하는 유닛의 표시 위치와 잔상
/// </summary>
[Serializable]
public sealed class ClashActor
{
    /// <summary>
    /// 유닛 루트 아래의 캐릭터 표시
    /// </summary>
    [SerializeField] private SpriteRenderer m_view;

    /// <summary>
    /// 상대를 바라보는 모습
    /// </summary>
    [SerializeField] private Sprite m_facingSprite;

    /// <summary>
    /// 같은 부모 아래의 돌진 잔상
    /// </summary>
    [SerializeField] private SpriteRenderer m_afterimage;

    /// <summary>
    /// 연출 전 모습
    /// </summary>
    private Sprite m_originalSprite;

    /// <summary>
    /// 유닛 기준 원래 자세
    /// </summary>
    private Pose m_origin;

    /// <summary>
    /// 유닛 기준 맞부딪히는 자세
    /// </summary>
    private Pose m_contact;

    /// <summary>
    /// 표시와 잔상의 좌표계가 같은지
    /// </summary>
    public bool IsConfigured => m_view != null && m_facingSprite != null && m_afterimage != null
        && m_view != m_afterimage && m_view.transform.parent != null
        && m_view.transform.parent == m_afterimage.transform.parent;

    /// <summary>
    /// 카메라의 추적 대상
    /// </summary>
    public SpriteRenderer IsView => m_view;

    /// <summary>
    /// 발밑의 월드 좌표
    /// </summary>
    public Vector3 IsPosition => m_view.transform.position;

    /// <summary>
    /// 원래 자세 저장과 합 위치 지정
    /// </summary>
    /// <param name="argContact">맞부딪힐 때의 발밑 월드 좌표</param>
    /// <param name="argLean">캐릭터의 로컬 Z축 기울기(도)</param>
    public void Prepare(Vector3 argContact, float argLean)
    {
        // 표시 오브젝트의 로컬 좌표계
        Transform _view = m_view.transform;
        m_origin = new Pose(_view.localPosition, _view.localRotation);
        m_contact = new Pose(_view.parent.InverseTransformPoint(argContact),
            _view.localRotation * Quaternion.AngleAxis(argLean, Vector3.forward));
        m_originalSprite = m_view.sprite;
        m_view.sprite = m_facingSprite;
        m_afterimage.sprite = m_facingSprite;
    }

    /// <summary>
    /// 현재 자세와 한 박자 늦은 잔상 표시
    /// </summary>
    /// <param name="argProgress">0은 원위치, 1은 접촉, 음수는 준비 동작</param>
    /// <param name="argTrail">잔상의 이동 비율, 현재 자세와 같으면 숨김</param>
    public void Draw(float argProgress, float argTrail)
    {
        ApplyPose(m_view.transform, argProgress);
        m_afterimage.enabled = !Mathf.Approximately(argProgress, argTrail);
        if (m_afterimage.enabled) ApplyPose(m_afterimage.transform, argTrail);
    }

    /// <summary>
    /// 이동 곡선에 맞춘 로컬 자세 적용
    /// </summary>
    /// <param name="argView">캐릭터 또는 잔상</param>
    /// <param name="argProgress">원위치에서 접촉 지점까지의 비율</param>
    private void ApplyPose(Transform argView, float argProgress)
    {
        argView.SetLocalPositionAndRotation(
            Vector3.LerpUnclamped(m_origin.position, m_contact.position, argProgress),
            Quaternion.SlerpUnclamped(m_origin.rotation, m_contact.rotation, argProgress));
    }

    /// <summary>
    /// 원래 자세 복원과 잔상 해제
    /// </summary>
    public void Restore()
    {
        if (m_afterimage != null) m_afterimage.enabled = false;
        if (m_view == null) return;

        m_view.transform.SetLocalPositionAndRotation(m_origin.position, m_origin.rotation);
        m_view.sprite = m_originalSprite;
    }
}
