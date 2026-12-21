using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private Color _color;
    [SerializeField] private Renderer _renderer;

    private Rigidbody _rigidbody;
    private Vector3 _moveDirection;

    public override void OnNetworkSpawn()
    {
        InitOwnerPlayer();
    }

    private void Awake()
    {
        CacheComponents();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    public override void OnNetworkDespawn()
    {
        ReleaseOwnerPlayer();
    }

    private void InitOwnerPlayer()
    {
        if (!IsOwner) return;
        ApplyOwnerColor();
        EnableInputActions();
        BindInputActions();
    }

    private void ReleaseOwnerPlayer()
    {
        if (!IsOwner) return;
        UnbindInputActions();
        DisableInputActions();
    }

    private void ApplyOwnerColor()
    {
        _renderer.material.color = _color;
    }

    private void EnableInputActions()
    {
        _moveAction.action.Enable();
    }

    private void DisableInputActions()
    {
        _moveAction.action.Disable();
    }
    
    private void BindInputActions()
    {
        _moveAction.action.performed += OnMove;
        _moveAction.action.canceled += OnStopMove;
    }

    private void UnbindInputActions()
    {
        _moveAction.action.performed -= OnMove;
        _moveAction.action.canceled -= OnStopMove;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        _moveDirection = new Vector3(ctx.ReadValue<Vector2>().x,
            0.0f,
            ctx.ReadValue<Vector2>().y);
        transform.forward = _moveDirection;
    }

    private void OnStopMove(InputAction.CallbackContext ctx)
    {
        _moveDirection = Vector3.zero;
    }

    private void MovePlayer()
    {
        if (!IsOwner) return;
        _rigidbody.linearVelocity = _moveDirection * _moveSpeed;
    }
    
    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
