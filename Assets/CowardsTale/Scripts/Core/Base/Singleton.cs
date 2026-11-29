using UnityEngine;

/// <summary>
/// 싱글톤 패턴을 구현한 클래스
/// </summary>
/// <typeparam name="T">싱글톤으로 구현할 클래스의 타입</typeparam>
public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    /// <summary>
    /// 싱글톤 인스턴스에 접근하기 위한 정적 프로퍼티
    /// </summary>
    public static T Instance { get; private set; }

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this as T;
    }
}
