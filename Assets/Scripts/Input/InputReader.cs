using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputReader", menuName = "Modular Assets/InputReader")]
public class InputReader : ScriptableObject
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string gameplayMapName = "Player";
    [SerializeField] private string uiMapName = "UI";

    public event Action<Vector2> MoveEvent;
    public event Action DashEvent;
    public event Action AttackEvent;
    public event Action InteractEvent;
    public event Action StunEvent;
    public event Action PauseEvent;

    private InputAction moveAction;
    private InputAction dashAction;
    private InputAction attackAction;
    private InputAction interactAction;
    private InputAction stunAction;
    private InputAction pauseAction;

    // bind input actions on enable
    private void OnEnable()
    {
        if (inputActions == null) return;

        var map = inputActions.FindActionMap(gameplayMapName, throwIfNotFound: false);
        if (map == null) return;

        moveAction = map.FindAction("Move");
        dashAction = map.FindAction("Jump");
        attackAction = map.FindAction("Attack");
        interactAction = map.FindAction("Interact");
        stunAction = map.FindAction("Stun");
        pauseAction = map.FindAction("Pause");

        if (moveAction != null)
        {
            moveAction.performed += OnMove;
            moveAction.canceled += OnMove;
        }
        if (dashAction != null) dashAction.performed += OnDash;
        if (attackAction != null) attackAction.performed += OnAttack;
        if (interactAction != null) interactAction.performed += OnInteract;
        if (stunAction != null) stunAction.performed += OnStun;
        if (pauseAction != null) pauseAction.performed += OnPause;

        EnableGameplay();
    }

    // unbind input actions on disable
    private void OnDisable()
    {
        if (moveAction != null)
        {
            moveAction.performed -= OnMove;
            moveAction.canceled -= OnMove;
        }
        if (dashAction != null) dashAction.performed -= OnDash;
        if (attackAction != null) attackAction.performed -= OnAttack;
        if (interactAction != null) interactAction.performed -= OnInteract;
        if (stunAction != null) stunAction.performed -= OnStun;
        if (pauseAction != null) pauseAction.performed -= OnPause;

        inputActions?.FindActionMap(gameplayMapName, false)?.Disable();
        inputActions?.FindActionMap(uiMapName, false)?.Disable();
    }

    // switch to gameplay action map
    public void EnableGameplay()
    {
        inputActions?.FindActionMap(uiMapName, false)?.Disable();
        inputActions?.FindActionMap(gameplayMapName, false)?.Enable();
    }

    // switch to ui action map
    public void EnableUI()
    {
        inputActions?.FindActionMap(gameplayMapName, false)?.Disable();
        inputActions?.FindActionMap(uiMapName, false)?.Enable();
    }

    private void OnMove(InputAction.CallbackContext ctx) => MoveEvent?.Invoke(ctx.ReadValue<Vector2>());
    private void OnDash(InputAction.CallbackContext ctx) => DashEvent?.Invoke();
    private void OnAttack(InputAction.CallbackContext ctx) => AttackEvent?.Invoke();
    private void OnInteract(InputAction.CallbackContext ctx) => InteractEvent?.Invoke();
    private void OnStun(InputAction.CallbackContext ctx) => StunEvent?.Invoke();
    private void OnPause(InputAction.CallbackContext ctx) => PauseEvent?.Invoke();
}