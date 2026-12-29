using UnityEngine;
using TMPro;
using Unity.Netcode;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private RecordSaver _recordSaver;

    private void Start()
    {
        InitResult();
    }
    
    private MatchResult ResolveResult()
    {
        int myScore = ResolveMyScore();
        MatchResult result = MatchResult.Win;

        foreach (NetworkObject player in NetworkManager.Singleton.SpawnManager.PlayerObjects)
        {
            if (player.IsOwner) continue;
            
            int score = player.GetComponent<PlayerStats>().Score.Value;
            if (score > myScore) return MatchResult.Lose;
            if (score == myScore) result = MatchResult.Draw;
        }
        return result;
    }

    private int ResolveMyScore()
    {
        NetworkObject player = NetworkManager.Singleton.LocalClient.PlayerObject;
        return player.GetComponent<PlayerStats>().Score.Value;
    }

    private void ShowResult(MatchResult result)
    {
        _resultText.text = $"{result} - My Score : {ResolveMyScore()}";
    }

    private void InitResult()
    {
        MatchResult result = ResolveResult();
        ShowResult(result);
        _recordSaver.Save(result);
    }
}
