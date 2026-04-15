
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour, PlayerInputActions.IPlayerActions
{
    private PlayerInputActions _actions;

    

    private void Awake()
    {
        _actions = new PlayerInputActions();
        
        _actions.Player.SetCallbacks(this);
    }

    public void OnEnable()
    {
        _actions.Player.Enable();
        
    }

    public void OnDisable()
    {
        _actions.Player.Disable();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        MoveEvent moveEvent = new MoveEvent(context.ReadValue<Vector2>());
        EventBus<MoveEvent>.Raise(moveEvent);
        
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        JumpEvent jumpEvent = new JumpEvent();
        EventBus<JumpEvent>.Raise(jumpEvent);
        
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        LookEvent lookEvent = new LookEvent(context.ReadValue<Vector2>());

        EventBus<LookEvent>.Raise(lookEvent);
    }
}


public struct MoveEvent: IEvent
{
    public Vector2 Direction { get; }

    public MoveEvent(Vector2 direction)
    {
        Direction = direction;
    }
}

public struct LookEvent: IEvent
{
    public Vector2 Direction { get; }

    public LookEvent(Vector2 direction)
    {
        Direction = direction;
    }
}

public struct JumpEvent : IEvent
{
    
}