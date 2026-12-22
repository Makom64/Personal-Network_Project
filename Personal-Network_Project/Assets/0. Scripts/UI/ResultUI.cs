using UnityEngine;
using TMPro;
using Unity.Netcode;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _resultText;
    

    private void Start() => ShowMyScore();

    private void ShowMyScore()
    {
        NetworkObject player = NetworkManager.Singleton.LocalClient.PlayerObject;
        PlayerStats playerStats = player.GetComponent<PlayerStats>();
        _resultText.text = $"'My Score : {playerStats.Score.Value}";
    }
}
