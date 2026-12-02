using System;
using UnityEngine;

/// <summary>
/// 현재 입력 처리 상태입니다.
/// </summary>
public enum InputState
{
    UI = 0,
    Game = 1
}

/// <summary>
/// 방향 입력의 종류입니다.
/// </summary>
public enum InputDirection
{
    Up,
    Down,
    Left,
    Right
}

/// <summary>
/// 사용자의 키 입력을 수집하고 입력 상태를 관리합니다.
/// </summary>
public class InputManager : Singleton<InputManager>
{
    [Header("키 입력 - 주 키 (WASD)")]

    // 위쪽 이동 키
    [SerializeField] private KeyCode m_primaryUpKey = KeyCode.W;

    // 아래쪽 이동 키
    [SerializeField] private KeyCode m_primaryDownKey = KeyCode.S;

    // 왼쪽 이동 키
    [SerializeField] private KeyCode m_primaryLeftKey = KeyCode.A;

    // 오른쪽 이동 키
    [SerializeField] private KeyCode m_primaryRightKey = KeyCode.D;

    [Header("키 입력 - 보조 키 (방향키)")]

    // 위쪽 보조 이동 키
    [SerializeField] private KeyCode m_secondaryUpKey = KeyCode.UpArrow;

    // 아래쪽 보조 이동 키
    [SerializeField] private KeyCode m_secondaryDownKey = KeyCode.DownArrow;

    // 왼쪽 보조 이동 키
    [SerializeField] private KeyCode m_secondaryLeftKey = KeyCode.LeftArrow;

    // 오른쪽 보조 이동 키
    [SerializeField] private KeyCode m_secondaryRightKey = KeyCode.RightArrow;

    [Header("키 입력 - 상호작용 키")]
    [SerializeField] private KeyCode m_interactKey = KeyCode.E;

    // 현재 입력 상태
    private InputState m_currentState = InputState.Game;

    // 현재 이동 입력 벡터
    public Vector2 MoveInput { get; private set; }

    // 방향 키를 처음 눌렀을 때 발생하는 이벤트
    public event Action<InputDirection> OnDirectInput;

    // 입력 상태가 변경되었을 때 발생하는 이벤트
    public event Action<InputState> OnStateChanged;

    public event Action OnInterectInput;

    public event Action OnDialogueInput;

    /// <summary>
    /// 현재 입력 상태를 가져오거나 변경합니다.
    /// </summary>
    public InputState CurrentState
    {
        get => m_currentState;
        set
        {
            if (m_currentState == value)
                return;

            m_currentState = value;
            MoveInput = Vector2.zero;

            OnStateChanged?.Invoke(m_currentState);
        }
    }

    /// <summary>
    /// 매 프레임 사용자의 입력을 확인합니다
    /// </summary>
    private void Update()
    {
        if(m_currentState == InputState.UI)
        {
            if(Input.GetMouseButtonDown(0)) OnDialogueInput?.Invoke();
        }
        if (m_currentState != InputState.Game)
            return;
        UpdateInterectInput();
        UpdateMoveInput();
        UpdateDirectionInput();
    }

    /// <summary>
    /// 현재 눌려 있는 키를 기준으로 이동 벡터를 계산
    /// </summary>
    private void UpdateMoveInput()
    {
        // 수평 및 수직 입력값
        float _x = 0f;
        float _y = 0f;

        if (IsKeyHeld(m_primaryUpKey, m_secondaryUpKey)) _y += 1f;

        if (IsKeyHeld(m_primaryDownKey, m_secondaryDownKey)) _y -= 1f;

        if (IsKeyHeld(m_primaryRightKey, m_secondaryRightKey)) _x += 1f;

        if (IsKeyHeld(m_primaryLeftKey, m_secondaryLeftKey))  _x -= 1f;

        MoveInput = new Vector2(_x, _y).normalized;
    }

    /// <summary>
    /// 방향 키를 처음 누른 경우 방향 입력 이벤트를 발생시킵니다.
    /// </summary>
    private void UpdateDirectionInput()
    {
        if (IsKeyPressed(m_primaryUpKey, m_secondaryUpKey))
            OnDirectInput?.Invoke(InputDirection.Up);

        if (IsKeyPressed(m_primaryDownKey, m_secondaryDownKey))
            OnDirectInput?.Invoke(InputDirection.Down);

        if (IsKeyPressed(m_primaryLeftKey, m_secondaryLeftKey))
            OnDirectInput?.Invoke(InputDirection.Left);

        if (IsKeyPressed(m_primaryRightKey, m_secondaryRightKey))
            OnDirectInput?.Invoke(InputDirection.Right);
    }

    private void UpdateInterectInput()
    {
        if(IsKeyPressed(m_interactKey , m_interactKey)) OnInterectInput?.Invoke();
    }

    /// <summary>
    /// 지정된 두 키 중 하나 이상이 눌려 있는지 확인합니다.
    /// </summary>
    /// <param name="argPrimaryKey">주 입력 키</param>
    /// <param name="argSecondaryKey">보조 입력 키</param>
    /// <returns>키가 눌려 있다면 true를 반환합니다.</returns>
    private bool IsKeyHeld(KeyCode argPrimaryKey,KeyCode argSecondaryKey)
    {
        return Input.GetKey(argPrimaryKey)  || Input.GetKey(argSecondaryKey);
    }

    /// <summary>
    /// 지정된 두 키 중 하나 이상이 이번 프레임에 눌렸는지 확인합니다.
    /// </summary>
    /// <param name="argPrimaryKey">주 입력 키</param>
    /// <param name="argSecondaryKey">보조 입력 키</param>
    /// <returns>이번 프레임에 키를 눌렀다면 true를 반환합니다.</returns>
    private bool IsKeyPressed(KeyCode argPrimaryKey,KeyCode argSecondaryKey)
    {
        return Input.GetKeyDown(argPrimaryKey) || Input.GetKeyDown(argSecondaryKey);
    }
}