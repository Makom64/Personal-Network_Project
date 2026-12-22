using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class CoinSpawner : NetworkBehaviour
{
    [SerializeField] private float _spawnAreaSize;
    [SerializeField] private Vector3 _gizmoOffset;
    [SerializeField] private float _spawnDelay;
    [SerializeField] private NetworkObject _coinPrefab;
    
    private WaitForSeconds _spawnWait;
    private Coroutine _spawnCoroutine;

    private void Awake()
    {
        _spawnWait = new WaitForSeconds(_spawnDelay);
    }

    public override void OnNetworkSpawn() => StartSpawning();

    public override void OnNetworkDespawn() => StopSpawning(false);

    private void StartSpawning()
    {
        if (!IsServer) return;
        if (_spawnCoroutine != null) return;
        _spawnCoroutine = StartCoroutine(SpawnCoinRoutine());
    }

    private void StopSpawning(bool wasHost)
    {
        StopCoroutine(_spawnCoroutine);
    }

    private IEnumerator SpawnCoinRoutine()
    {
        while (true)
        {
            yield return _spawnWait;
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        float half = _spawnAreaSize / 2;
        float x = Random.Range(-half, half);
        float z = Random.Range(-half, half);
        Vector3 position = new Vector3(x, 0, z);

        _coinPrefab.InstantiateAndSpawn(
            NetworkManager.Singleton,
            NetworkManager.ServerClientId,
            true,
            false,
            false,
            position,
            Quaternion.identity);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.chocolate;
        Vector3 center = transform.position + _gizmoOffset;
        Gizmos.DrawWireCube(center, new Vector3(_spawnAreaSize, 0.1f, _spawnAreaSize));
    }
}
