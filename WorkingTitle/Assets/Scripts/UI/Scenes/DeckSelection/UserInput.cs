using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class UserInput : MonoBehaviour
{
    public static PlayerInput PlayerInput;

    public static Vector2 MoveInput;
    public static Vector2 MousePos;

    public static bool WasJumpPressed;
    public static bool IsJumpBeingPressed;
    public static bool WasJumpReleased;
    public static bool WasAttackPressed;
    public static bool WasDashPressed;
    public static bool WasInteractPressed;

    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _attackAction;
    private InputAction _dashAction;
    private InputAction _interactAction;
    private InputAction _mouseAction;

    private Vector2 _lastMousePos;

    public delegate void MouseMovedAction();
    public static event MouseMovedAction OnMouseMovedAction;


    private void Awake()
    {
        PlayerInput = GetComponent<PlayerInput>();

        _moveAction = PlayerInput.actions["Movement"];
        _jumpAction = PlayerInput.actions["Jump"];
        _attackAction = PlayerInput.actions["Attack"];
        _dashAction = PlayerInput.actions["Dash"];
        _interactAction = PlayerInput.actions["Interact"];
        _mouseAction = PlayerInput.actions["MousePosition"];
    }

    private void Update()
    {
        MoveInput = _moveAction.ReadValue<Vector2>();
        MousePos = _mouseAction.ReadValue<Vector2>();

        if (MousePos != _lastMousePos)
        {
            MouseMovedEvent();
        }

        WasJumpPressed = _jumpAction.WasPressedThisFrame();
        IsJumpBeingPressed = _jumpAction.IsPressed();
        WasJumpReleased = _jumpAction.WasReleasedThisFrame();
        WasAttackPressed = _attackAction.WasPressedThisFrame();
        WasDashPressed = _dashAction.WasPressedThisFrame();
        WasInteractPressed = _interactAction.WasPressedThisFrame();

        _lastMousePos = MousePos;

    }

    public void MouseMovedEvent()
    {
        OnMouseMovedAction?.Invoke();
    }


}
