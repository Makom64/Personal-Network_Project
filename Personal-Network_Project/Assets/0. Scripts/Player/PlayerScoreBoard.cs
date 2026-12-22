using TMPro;
using Unity.Netcode;
using Unity.Services.Matchmaker.Models;
using UnityEngine;
using UnityEngine.UI;

public class PlayerScoreBoard : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _healthText;

    private PlayerStats _stats;

    private void Awake()
    {
        _stats = GetComponentInParent<PlayerStats>();
    }
    
    public override void OnNetworkSpawn()
    {
        InitDisplay();
        _stats.Score.OnValueChanged += RefreshScoreText;
        _stats.Health.OnValueChanged += RefreshHealthText;
    }

    public override void OnNetworkDespawn()
    {
        
    }
    
    public void RefreshScoreText(int previousScore, int currentScore)
    {
        _scoreText.text = $"Score : {currentScore}";
    }

    public void RefreshHealthText(int previousHealth, int currentHealth)
    {
        _healthText.text = $"Health : {currentHealth}";
    }
    
    private void InitDisplay()
    {
        RefreshScoreText(_stats.Score.Value, _stats.Score.Value);
        RefreshHealthText(_stats.Health.Value, _stats.Health.Value);
    }
}
