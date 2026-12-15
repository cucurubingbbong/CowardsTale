using TMPro;
using UnityEngine;
using Image = UnityEngine.UI.Image;

/// <summary>
/// 적 한 명의 공격 슬롯
/// </summary>
public sealed class BattleSlotView : MonoBehaviour
{
    /// <summary>
    /// 슬롯 이름
    /// </summary>
    [SerializeField] private TMP_Text m_name;

    /// <summary>
    /// 이 슬롯이 다음에 사용할 기술
    /// </summary>
    [SerializeField] private TMP_Text m_skill;

    /// <summary>
    /// 현재 ATB
    /// </summary>
    [SerializeField] private TMP_Text m_value;

    /// <summary>
    /// 지정한 슬롯의 밑줄
    /// </summary>
    [SerializeField] private Image m_fill;

    /// <summary>
    /// 슬롯 표시명
    /// </summary>
    public string IsName => m_name.text;

    /// <summary>
    /// 연결선 끝 위치
    /// </summary>
    public Vector3 IsPosition => transform.TransformPoint(Vector3.up * (((RectTransform)transform).rect.yMax + 4f));

    /// <summary>
    /// 슬롯에 마우스가 올라왔는지
    /// </summary>
    public bool IsPointed => gameObject.activeInHierarchy &&
        RectTransformUtility.RectangleContainsScreenPoint((RectTransform)transform, Input.mousePosition);

    /// <summary>
    /// 슬롯 선택과 충전량 표시
    /// </summary>
    /// <param name="argSlot">대상 슬롯</param>
    /// <param name="argSelected">현재 선택된 슬롯인지</param>
    public void Repaint(BattleSlot argSlot, bool argSelected)
    {
        m_fill.enabled = argSelected;
        m_skill.text = argSlot.IsOwner.IsAlive ? argSlot.IsName : "행동 취소";
        m_value.SetText("{0}", Mathf.FloorToInt(argSlot.IsAtb));
    }
}
