
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TitleParallax : MonoBehaviour
{
    [Header("움직일 배경 이미지")]
    [SerializeField] private RectTransform background;

    [Header("마우스 이동 강도")]
    [SerializeField] private float mouseMoveX = 32f;
    [SerializeField] private float mouseMoveY = 20f;

    [Header("부드러운 움직임")]
    [SerializeField] private float smoothSpeed = 10f;

    [Header("자동 배경 움직임")]
    [SerializeField] private float idleDelay = 1.8f;
    [SerializeField] private float ambientX = 40f;
    [SerializeField] private float ambientY = 24f;

    private Vector2 originalPosition;
    private Vector2 previousMouse;
    private float lastMouseMoveTime;
    private bool hasPreviousMouse;

    private void Awake()
    {
        if (background == null)
        {
            Debug.LogError("Background가 연결되지 않았습니다.");
            enabled = false;
            return;
        }

        originalPosition = background.anchoredPosition;
    }

    private void OnEnable()
    {
        lastMouseMoveTime = Time.unscaledTime;
        hasPreviousMouse = false;
    }

    private void Update()
    {
        float time = Time.unscaledTime;
        Vector2 targetPosition;

        bool mouseInside = TryGetMouse(out Vector2 mouse)
            && mouse.x >= 0
            && mouse.x <= Screen.width
            && mouse.y >= 0
            && mouse.y <= Screen.height;

        if (mouseInside)
        {
            if (!hasPreviousMouse ||
                (mouse - previousMouse).sqrMagnitude > 1f)
            {
                lastMouseMoveTime = time;
            }

            previousMouse = mouse;
            hasPreviousMouse = true;
        }
        else
        {
            hasPreviousMouse = false;
        }

        if (mouseInside && time - lastMouseMoveTime < idleDelay)
        {
            float nx = mouse.x / Screen.width - 0.5f;
            float ny = mouse.y / Screen.height - 0.5f;

            targetPosition = originalPosition + new Vector2(
                nx * mouseMoveX * 2f,
                ny * mouseMoveY * 2f
            );
        }
        else
        {
            targetPosition = originalPosition + new Vector2(
                Mathf.Sin(time * 0.35f) * ambientX,
                Mathf.Cos(time * 0.28f) * ambientY
            );
        }

        float smooth = 1f -
            Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime);

        background.anchoredPosition = Vector2.Lerp(
            background.anchoredPosition,
            targetPosition,
            smooth
        );
    }

    private bool TryGetMouse(out Vector2 position)
    {
        position = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null)
            return false;

        position = Mouse.current.position.ReadValue();
        return true;

#elif ENABLE_LEGACY_INPUT_MANAGER
        position = Input.mousePosition;
        return true;
#else
        return false;
#endif
    }
}
