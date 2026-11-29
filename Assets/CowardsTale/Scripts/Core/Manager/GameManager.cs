using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    [Header("게임 상태")]
    [SerializeField] private GameState _currentState;
    public GameState CurrentState => _currentState;

    public event Action<GameState> OnStateChanged;

    // 게임 상태 변경 및 이벤트 발행
    public void SetState(GameState newState)
    {
        if (_currentState == newState) return;

        _currentState = newState;

        switch (_currentState)
        {
            case GameState.Title:
                break;
            case GameState.Main:
                GameSceneManager.Instance.LoadScene(SceneName.Main);
                break;
            case GameState.Prologue:
                GameSceneManager.Instance.LoadScene(SceneName.Prologue);
                break;
            case GameState.Game:
                GameSceneManager.Instance.LoadScene(SceneName.Game);
                break;
        }

        OnStateChanged?.Invoke(_currentState);
    }

    // 게임 종료
    public void QuitGame()
    {
        Application.Quit();
    }
}