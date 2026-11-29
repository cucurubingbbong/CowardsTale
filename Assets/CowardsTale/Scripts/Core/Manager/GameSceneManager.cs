using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 비동기 씬 로딩 및 씬 전환 연출을 관리합니다.
/// </summary>
public class GameSceneManager : Singleton<GameSceneManager>
{
    [Header("씬 전환 설정")]

    // 씬 전환 연출에 사용되는 이미지
    [SerializeField] private Image m_fadeOverlay;

    // 페이드아웃 지속 시간
    [SerializeField, Min(0f)] private float m_fadeOutDuration = 0.5f;

    // 페이드인 지속 시간
    [SerializeField, Min(0f)] private float m_fadeInDuration = 1f;

    // 씬 활성화 전 대기 시간
    [SerializeField, Min(0f)] private float m_loadingDelay = 0.3f;

    // 현재 씬 전환 진행 여부
    public bool IsLoading { get; private set; }

    // 현재 씬 로딩 진행률 (0 ~ 1)
    public float Progress { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        if (m_fadeOverlay != null)
        {
            m_fadeOverlay.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 지정된 씬으로 비동기 전환을 요청합니다.
    /// </summary>
    /// <param name="argSceneName">전환할 씬의 이름</param>
    public void LoadScene(string argSceneName)
    {
        if (IsLoading)
            return;

        if (!Application.CanStreamedLevelBeLoaded(argSceneName))
        {
            Debug.LogError($"씬을 찾을 수 없습니다: {argSceneName}");
            return;
        }

        IsLoading = true;
        Progress = 0f;

        StartCoroutine(LoadSceneRoutine(argSceneName));
    }

    /// <summary>
    /// 페이드아웃, 씬 로딩, 페이드인을 순차적으로 처리합니다.
    /// </summary>
    /// <param name="argSceneName">전환할 씬의 이름</param>
    /// <returns>씬 전환 코루틴</returns>
    private IEnumerator LoadSceneRoutine(string argSceneName)
    {
        m_fadeOverlay.gameObject.SetActive(true);

        // 씬 전환 중 UI 입력 차단
        SetRaycastTarget(true);

        // 현재 화면 페이드아웃
        yield return FadeOut();

        // 새로운 씬 비동기 로딩
        yield return LoadSceneAsync(argSceneName);

        // 새로운 씬의 초기화 대기
        yield return null;

        // 새로운 화면 페이드인
        yield return FadeIn();

        // UI 입력 차단 해제
        SetRaycastTarget(false);

        IsLoading = false;

        m_fadeOverlay.gameObject.SetActive(false);
        
        EventBus.Publish(new SceneLoadedEvent(argSceneName));
    }

    /// <summary>
    /// 지정된 씬을 비동기 방식으로 로딩하고 활성화합니다.
    /// </summary>
    /// <param name="argSceneName">로딩할 씬의 이름</param>
    /// <returns>비동기 씬 로딩 코루틴</returns>
    private IEnumerator LoadSceneAsync(string argSceneName)
    {
        // 비동기 씬 로딩 작업
        AsyncOperation _operation = SceneManager.LoadSceneAsync(
            argSceneName,
            LoadSceneMode.Single
        );

        // 로딩 완료 전 씬 활성화 방지
        _operation.allowSceneActivation = false;

        while (_operation.progress < 0.9f)
        {
            Progress = Mathf.Clamp01(_operation.progress / 0.9f);

            yield return null;
        }

        Progress = 1f;

        // 씬 활성화 전 대기
        yield return new WaitForSecondsRealtime(m_loadingDelay);

        // 새로운 씬 활성화
        _operation.allowSceneActivation = true;

        while (!_operation.isDone)
        {
            yield return null;
        }
    }

    /// <summary>
    /// 현재 화면을 점진적으로 어둡게 전환합니다.
    /// </summary>
    /// <returns>페이드아웃 코루틴</returns>
    private IEnumerator FadeOut()
    {
        yield return Fade(0f, 1f, m_fadeOutDuration);
    }

    /// <summary>
    /// 현재 화면을 점진적으로 밝게 전환합니다.
    /// </summary>
    /// <returns>페이드인 코루틴</returns>
    private IEnumerator FadeIn()
    {
        yield return Fade(1f, 0f, m_fadeInDuration);
    }

    /// <summary>
    /// 지정된 시간 동안 페이드 이미지의 알파값을 보간합니다.
    /// </summary>
    /// <param name="argStartAlpha">시작 알파값</param>
    /// <param name="argEndAlpha">종료 알파값</param>
    /// <param name="argDuration">페이드 지속 시간</param>
    /// <returns>페이드 연출 코루틴</returns>
    private IEnumerator Fade(float argStartAlpha, float argEndAlpha, float argDuration)
    {
        if (m_fadeOverlay == null) yield break;


        SetFadeAlpha(argStartAlpha);

        // 페이드 경과 시간
        float _elapsedTime = 0f;

        // 유효한 페이드 지속 시간
        float _duration = Mathf.Max(0f, argDuration);

        while (_elapsedTime < _duration)
        {
            _elapsedTime += Time.unscaledDeltaTime;

            float _progress = Mathf.Clamp01(_elapsedTime / _duration);

            // SmoothStep을 적용한 알파값
            float _alpha = Mathf.SmoothStep(
                argStartAlpha,
                argEndAlpha,
                _progress
            );

            SetFadeAlpha(_alpha);

            yield return null;
        }

        // 최종 알파값 보정
        SetFadeAlpha(argEndAlpha);
    }

    /// <summary>
    /// 페이드 이미지의 알파값을 설정합니다.
    /// </summary>
    /// <param name="argAlpha">설정할 알파값</param>
    private void SetFadeAlpha(float argAlpha)
    {
        if (m_fadeOverlay == null)
            return;

        // 페이드 이미지에 적용할 색상
        Color _color = Color.black;

        _color.a = Mathf.Clamp01(argAlpha);

        m_fadeOverlay.color = _color;
    }

    /// <summary>
    /// 페이드 이미지를 통한 UI 입력 차단 여부를 설정합니다.
    /// </summary>
    /// <param name="argEnabled">UI 입력 차단 여부</param>
    private void SetRaycastTarget(bool argEnabled)
    {
        if (m_fadeOverlay == null)
            return;

        m_fadeOverlay.raycastTarget = argEnabled;
    }
}

/// <summary>
/// 씬 전환이 완료되었을 때 전달되는 이벤트입니다.
/// </summary>
public readonly struct SceneLoadedEvent
{
    // 전환이 완료된 씬의 이름
    public readonly string SceneName;

    /// <summary>
    /// 씬 전환 완료 이벤트를 생성합니다.
    /// </summary>
    /// <param name="argSceneName">전환된 씬의 이름</param>
    public SceneLoadedEvent(string argSceneName)
    {
        SceneName = argSceneName;
    }
}