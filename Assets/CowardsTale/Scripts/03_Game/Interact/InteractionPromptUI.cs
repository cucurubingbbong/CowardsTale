using TMPro;
using UnityEngine;

public class InteractionPromptUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject promptRoot;  
    [SerializeField] private TextMeshProUGUI promptText; 

    [Header("설정")]
    [SerializeField] private Vector2 screenOffset = new Vector2(0f, 30f); 

    private Transform targetAnchor;
    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;
        Hide();
    }

    public void Show(Transform anchor, string actionText)
    {
        if (anchor == null)
        {
            Hide();
            return;
        }

        targetAnchor = anchor;
        promptText.text = $"[E] {actionText}";
        
        UpdatePosition();
    }

    public void Hide()
    {
        targetAnchor = null;
        if (promptRoot != null) promptRoot.SetActive(false);
    }

    private void LateUpdate()
    {
        if (targetAnchor == null) return;

        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (mainCam == null)
            mainCam = Camera.main;

        
        Vector3 screenPos = mainCam.WorldToScreenPoint(targetAnchor.position);

        // 대상이 카메라 뒤쪽에 있으면 숨김
        if (screenPos.z < 0f)
        {
            if (promptRoot.activeSelf) promptRoot.SetActive(false);
            return;
        }

        if (!promptRoot.activeSelf) promptRoot.SetActive(true);

        promptRoot.transform.position = new Vector3(screenPos.x + screenOffset.x,screenPos.y + screenOffset.y, 0f);
    }
}