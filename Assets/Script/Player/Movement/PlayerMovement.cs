using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private PlayerInputReader _playerInputReader;


    [Header("Movement Setting")]

    [SerializeField] private float _moveSpeed;

    [SerializeField] private float _jumpForce;

    [Header("Ground Check")]

    [SerializeField] private Transform startPos;

    [SerializeField] private float _distance;

    [SerializeField] private LayerMask _groundLayer;

    #region Event Binding

    private EventBinding<MoveEvent> _moveEventBinding;

    private EventBinding<JumpEvent> _jumpEventBinding;


    #endregion

    private Rigidbody _rb;

    private Vector2 _moveInput;

    private bool _isGrounded;

    #region Movement handle

    private void HandleMove(MoveEvent moveEvent)
    {
        _moveInput = moveEvent.Direction;
    }

    private void HandleJump(JumpEvent jumpEvent)
    {
        if (!_isGrounded)
        {
            
        }
    }
    #endregion
    #region Init

    public void OnInit()
    {
        _moveInput = Vector2.zero;
        _isGrounded = false;
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _moveEventBinding = new EventBinding<MoveEvent>(HandleMove);
        _jumpEventBinding = new EventBinding<JumpEvent>(HandleJump);

        
    }
    #endregion




}
