using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : NetworkBehaviour
{
    [SerializeField] private float _fireCooldown;
    [SerializeField] private NetworkObject _projectilePrefab;
    [SerializeField] private InputActionReference _fireInput;
    [SerializeField] private Transform _muzzlePoint;

    private float _nextFireTime;

    public override void OnNetworkSpawn()
    {
        
        InitOwnerAttack();
    }

    public override void OnNetworkDespawn()
    {
        ReleaseOwnerAttack();
    }

    private void InitOwnerAttack()
    {
        if (!IsOwner) return;
        EnableInputActions();
        BindInputActions();
    }

    private void ReleaseOwnerAttack()
    {
        if (!IsOwner) return;
        UnbindInputActions();
        DisableInputActions();
    }

    private void EnableInputActions()
    {
        _fireInput.action.Enable();
    }

    private void DisableInputActions()
    {
        _fireInput.action.Disable();
    }

    private void BindInputActions()
    {
        _fireInput.action.performed += HandleAttack;
    }

    private void UnbindInputActions()
    {
        _fireInput.action.performed -= HandleAttack;
    }

    private void HandleAttack(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;
        FireRpc(_muzzlePoint.position);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void FireRpc(Vector3 direction)
    {
        if (!TryUseCooldown()) return;
        SpawnProjectile(direction);
    }

    
    private void SpawnProjectile(Vector3 muzzlePoint)
    {
        NetworkObject projectile = Instantiate(_projectilePrefab, muzzlePoint, _muzzlePoint.rotation);
        projectile.Spawn();

        projectile.GetComponent<Projectiles>().InitId(OwnerClientId);
        
        // Debug.Log($"{_muzzlePoint.forward}");
    }

    private bool TryUseCooldown()
    {
        if (Time.time < _nextFireTime) return false;
        _nextFireTime = Time.time + _fireCooldown;
        return true;
    }
    
    public void TakeDamage(float damage)
    {
        
    }
}
