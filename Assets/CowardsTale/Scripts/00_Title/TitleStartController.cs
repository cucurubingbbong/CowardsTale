using System.Collections;
using UnityEngine;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TitleStartController : MonoBehaviour
{
    [Header("시작 화면 페이드인")]
    [SerializeField] private Image fadeOverlay;
    [SerializeField] private float fadeDuration = 2f;

    private float fadeTimer = 0f;
    private bool fadeReady = false;
    private bool fadeFinished = false;
    private bool hasStarted = false;

    void Awake()
    {
        // 첫 화면은 완전히 검은 상태로 시작합니다.
        if (fadeOverlay != null)
        {
            fadeOverlay.color = Color.black;
        }
        else
        {
            fadeFinished = true;
        }
    }
IEnumerator Start()
{
    // 첫 화면이 렌더링될 때까지 기다립니다.
    yield return new WaitForEndOfFrame();

    // 검은 화면을 0.5초 더 유지합니다.
    yield return new WaitForSecondsRealtime(0.5f);

    // 그다음 페이드인을 시작합니다.
    fadeTimer = 0f;
    fadeReady = true;
}
    void Update()
    {
        // 화면이 밝아지는 동안에는 시작 입력을 받지 않습니다.
        if (!fadeFinished)
        {
             if (!fadeReady) return;
            fadeTimer += Mathf.Min(Time.unscaledDeltaTime, 0.05f);

            float duration = Mathf.Max(0.01f, fadeDuration);
            float progress = Mathf.Clamp01(fadeTimer / duration);

            // 처음과 끝이 부드러운 페이드 효과
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            Color color = Color.black;
            color.a = 1f - smoothProgress;
            fadeOverlay.color = color;

            if (progress >= 1f)
            {
                fadeFinished = true;
            }

            return;
        }

        if (hasStarted) return;

        bool pressZ = false;
        bool mouseClick = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
            pressZ = Keyboard.current.zKey.wasPressedThisFrame;

        if (Mouse.current != null)
            mouseClick = Mouse.current.leftButton.wasPressedThisFrame;

#elif ENABLE_LEGACY_INPUT_MANAGER
        pressZ = Input.GetKeyDown(KeyCode.Z);
        mouseClick = Input.GetMouseButtonDown(0);
#endif

        if (pressZ || mouseClick)
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        if (hasStarted || !fadeFinished) return;

        if (!Application.CanStreamedLevelBeLoaded(SceneName.Main))
        {
            Debug.LogWarning("씬을 찾을 수 없습니다: " + SceneName.Main);
            return;
        }

        hasStarted = true;
        GameSceneManager.Instance.LoadScene(SceneName.Main);
    }
}
