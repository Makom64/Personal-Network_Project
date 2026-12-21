using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

public class PlayerStats : NetworkBehaviour
{
    public NetworkVariable<int> Score = new(0);
    public NetworkVariable<int> Health = new(200);
    
    private PlayerScoreBoard _scoreboard;

    private void Awake()
    {
        CacheComponents();
    }

    public override void OnNetworkSpawn()
    {
        BindScoreChanged();
    }

    public override void OnNetworkDespawn()
    {
        UnbindScoreChanged();
    }

    private void BindScoreChanged()
    {
        Score.OnValueChanged += HandleScoreChanged;
    }

    private void UnbindScoreChanged()
    {
        Score.OnValueChanged -= HandleScoreChanged;
    }

    private void HandleScoreChanged(int previous, int current)
    {
        
    }
    
    public void AddScore(int score)
    {
        if (!IsServer) return;
        Score.Value += score;
    }

    public void TakeDamage(int damage)
    {
        if (!IsServer) return;
        Health.Value -= damage;
        Debug.Log($"체력 감소되어 {Health.Value}");
    }

    private void CacheComponents()
    {
        _scoreboard = GetComponentInChildren<PlayerScoreBoard>();
    }
}