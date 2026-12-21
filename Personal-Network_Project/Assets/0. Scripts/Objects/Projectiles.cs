using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Projectiles : NetworkBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _lifeTime;
    [SerializeField] private int _damage;
    [SerializeField] private LayerMask _playerMask;

    private ulong _shooterClientId;
    private WaitForSeconds _lifeTimeWait;
    private Coroutine _lifeTimeRoutine;

    private void Awake()
    {
        _lifeTimeWait = new WaitForSeconds(_lifeTime);
    }
    
    public override void OnNetworkSpawn()
    {
        StartLifeTime();
    }

    private void Update()
    {
        if (!IsServer) return;
        transform.Translate(transform.forward * _moveSpeed * Time.deltaTime, Space.World);
    }

    public override void OnNetworkDespawn()
    {
        Debug.Log($"투사체 Despawn 이벤트함수");
    }

    private void OnTriggerEnter(Collider col)
    {
        TryHit(col);
    }

    public void InitId(ulong shooterId)
    {
        _shooterClientId = shooterId;
    }

    private void StartLifeTime()
    {
        if (!IsServer) return;
        _lifeTimeRoutine = StartCoroutine(DespawnRoutine());
    }

    private IEnumerator DespawnRoutine()
    {
        yield return _lifeTimeWait;
        if (!IsSpawned) yield break;
        NetworkObject.Despawn();
    }

    private void TryHit(Collider col)
    {
        if (!IsServer || !IsSpawned) return;
        if (col.isTrigger) return;

        if (col.TryGetComponent(out PlayerStats stats))
        {
            if (stats.OwnerClientId == _shooterClientId) return;
            stats.TakeDamage(_damage);
            col.GetComponent<PlayerHitEffect>().PlayEffectRpc();
        }
    }
}
