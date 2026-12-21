using TMPro;
using Unity.Netcode;
using Unity.Services.Matchmaker.Models;
using UnityEngine;
using UnityEngine.UI;

public class PlayerScoreBoard : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;

    private PlayerStats _stats;

    private void Awake()
    {
        _stats = GetComponentInParent<PlayerStats>();
    }
    
    public override void OnNetworkSpawn()
    {
        InitDisplay();
        _stats.Score.OnValueChanged += RefreshScoreText;
    }

    public override void OnNetworkDespawn()
    {
        
    }
    
    public void RefreshScoreText(int previousScore, int currentScore)
    {
        _scoreText.text = $"Score : {currentScore}";
    }
    
    private void InitDisplay()
    {
        RefreshScoreText(_stats.Score.Value, _stats.Score.Value);
    }
}
