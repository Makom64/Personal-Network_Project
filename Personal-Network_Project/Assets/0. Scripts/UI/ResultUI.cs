using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;
using UnityEngine.SceneManagement;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private RecordSaver _recordSaver;
    [SerializeField] private Button _confirmButton;
    [SerializeField] private TextMeshProUGUI _comfirmText;
    [SerializeField] private string _lobbySceneName;

    private void OnEnable()
    {
        BindButtonEvents();
    } 
    
    private void Start()
    {
        InitResult();
    }

    private void OnDisable()
    {
        UnbindButtonEvents();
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

    private void ReturnToRoom()
    {
        SceneEventProgressStatus status = 
            NetworkManager.Singleton.SceneManager.LoadScene(_lobbySceneName, LoadSceneMode.Single);

        if (status != SceneEventProgressStatus.Started)
        {
            Debug.LogWarning($"ResultUI : 방 복귀 실패 - {status}");
            return;
        }
        
        DespawnPlayers();
    }

    private void OnConfirmButtonClicked()
    {
        // 서버면 ReturnToRoom 한다
        if (NetworkManager.Singleton.IsServer)
        {
            ReturnToRoom();
            return;
        }
        // 방장이 연결 끊겼으면 혼자 로비로 간다
        if (!NetworkManager.Singleton.IsListening)
        {
            SceneManager.LoadScene(_lobbySceneName);
            return;
        }

        _comfirmText.text = "Wating for host...";
    }

    private void DespawnPlayers()
    {
        foreach (NetworkClient client in
                 NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.PlayerObject == null) continue;
            client.PlayerObject.Despawn();
        }
    }

    private void BindButtonEvents()
    {
        _confirmButton.onClick.AddListener(OnConfirmButtonClicked);   
    }
    
    private void UnbindButtonEvents()
    {
        _confirmButton.onClick.RemoveListener(OnConfirmButtonClicked);
    }
}
