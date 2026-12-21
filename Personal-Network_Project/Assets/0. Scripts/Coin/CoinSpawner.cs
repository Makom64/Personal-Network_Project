using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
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

    private void Start()
    {
        BindNetworkEvents();
    }

    private void OnDestroy()
    {
        UnbindNetworkEvents();
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnServerStarted += HandleServerStarted;
        NetworkManager.Singleton.OnServerStopped += HandleServerStopped;
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnServerStarted -= HandleServerStarted;
        NetworkManager.Singleton.OnServerStopped -= HandleServerStopped;
    }

    private void HandleServerStarted()
    {
        if (_spawnCoroutine != null) return;
        _spawnCoroutine = StartCoroutine(SpawnCoinRoutine());
    }

    private void HandleServerStopped(bool wasHost)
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
        
        NetworkObject coin = Instantiate(_coinPrefab, position, Quaternion.identity);
        coin.Spawn();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.chocolate;
        Vector3 center = transform.position + _gizmoOffset;
        Gizmos.DrawWireCube(center, new Vector3(_spawnAreaSize, 0.1f, _spawnAreaSize));
    }
}
