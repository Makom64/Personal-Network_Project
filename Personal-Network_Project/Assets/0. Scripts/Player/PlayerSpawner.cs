using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PlayerSpawner : NetworkBehaviour
{
    [SerializeField] private string _gameSceneName = "SCN-01_Game";
    [SerializeField] private NetworkObject _playerPrefab;
    [SerializeField] private Transform[] _spawnPoints;

    private Dictionary<ulong, int> _slotByClient = new();

    public override void OnNetworkSpawn()
    {
        BindNetworkEvents();
    }

    public override void OnNetworkDespawn()
    {
        UnbindNetworkEvents();
    }

    private void BindNetworkEvents()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted += HandleLoadEventCompleted;
        NetworkManager.OnConnectionEvent += HandleConnectionEvent;
    }

    private void UnbindNetworkEvents()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= HandleLoadEventCompleted;
        NetworkManager.OnConnectionEvent -= HandleConnectionEvent;
    }

    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        if (eventData.EventType == ConnectionEvent.ClientConnected)
        {
            SpawnPlayer(eventData.ClientId);
        }
        else if (eventData.EventType == ConnectionEvent.ClientDisconnected)
        {
            ReleaseSlot(eventData.ClientId);
        }
    }

    private void HandleLoadEventCompleted(
        string sceneName,
        LoadSceneMode mode,
        List<ulong> clientsCompleted,
        List<ulong> clientsTimeOut)
    {
        if (sceneName != _gameSceneName) return;

        foreach (ulong clientId in clientsCompleted)
        {
            SpawnPlayer(clientId);
        }
    }

    private void SpawnPlayer(ulong clientId)
    {
        if (_slotByClient.ContainsKey(clientId)) return;
        int slot = FindEmptySlot();
        if (slot == -1)
        {
            Debug.LogWarning($"PlayerSpawner : 빈 스폰지점 없음 - {clientId}");
            return;
        }
        
        _slotByClient.Add(clientId, slot);
        Transform point = _spawnPoints[slot];
        NetworkObject player = Instantiate(_playerPrefab, point.position, point.rotation);
        player.SpawnAsPlayerObject(clientId, false);
        player.GetComponent<PlayerRespawn>().SetSpawnPosition(point.position);
    }

    private int FindEmptySlot()
    {
        for (int a = 0; a < _spawnPoints.Length; a++)
        {
            if (!_slotByClient.ContainsValue(a)) return a;
        }

        return -1;
    }
    
    private void ReleaseSlot(ulong clientId)
    {
        _slotByClient.Remove(clientId);
    }
}
