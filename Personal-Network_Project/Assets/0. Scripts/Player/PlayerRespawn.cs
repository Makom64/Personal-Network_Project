using Unity.Netcode;
using UnityEngine;
using Unity.Netcode.Components;

public class PlayerRespawn : NetworkBehaviour
{
    private PlayerStats _stats;
    private NetworkTransform _networkTransform;
    private Vector3 _spawnPosition;

    public void SetSpawnPosition(Vector3 spawnPosition)
    {
        _spawnPosition = spawnPosition;
    }

    private void Awake()
    {
        CacheComponents();
    }

    public override void OnNetworkSpawn()
    {
        BindStatEvents();
    }

    public override void OnNetworkDespawn()
    {
        UnbindStatEvents();
    }

    private void BindStatEvents()
    {
        if (!IsServer) return;
        _stats.OnDied += HandleDied;
    }

    private void UnbindStatEvents()
    {
        if (!IsServer) return;
        _stats.OnDied -= HandleDied;
    }

    private void HandleDied()
    {
        Respawn();
    }

    private void Respawn()
    {
        _stats.ResetHealth();
        MoveToSpawnPositionRpc(_spawnPosition);
    }

    [Rpc(SendTo.Owner)]
    private void MoveToSpawnPositionRpc(Vector3 pos)
    {
        _networkTransform.Teleport(pos, Quaternion.identity, transform.localScale);
        //transform.position = pos;
    }
    
    private void CacheComponents()
    {
        _stats = GetComponent<PlayerStats>();
        _networkTransform = GetComponent<NetworkTransform>();
    }
}
