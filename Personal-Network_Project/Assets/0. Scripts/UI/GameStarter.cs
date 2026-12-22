using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameStarter : MonoBehaviour
{
    [SerializeField] private string _gameSceneName = "SCN-01_Game";
    [SerializeField] private Button _startButton;

    // 이벤트 함수 ---------------------------------------------------------
    private void OnEnable()
    {
        BindButtonEvents();
    }

    private void Start()
    {
        BindNetworkEvents();
    }

    private void OnDisable()
    {
        UnbindButtonEvents();
    }

    private void OnDestroy()
    {
        UnbindNetworkEvents();
    }
    
    // 구독/해제 묶음 ---------------------------------------------------------------

    private void BindButtonEvents()
    {
        _startButton.onClick.AddListener(OnStartGameButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _startButton.onClick.RemoveListener(OnStartGameButtonClicked);
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnServerStarted += ShowStartButton;
    }

    private void UnbindNetworkEvents()
    {
        NetworkManager.Singleton.OnServerStarted -= ShowStartButton;
    }
    
    // 메서드 -----------------------------------------------------------------------------

    private void OnStartGameButtonClicked()
    {
        LoadNetworkGameScene();
    }

    public void ShowStartButton()
    {
        _startButton.gameObject.SetActive(true);
    }

    private void LoadNetworkGameScene()
    {
        SceneEventProgressStatus status = 
        NetworkManager.Singleton.SceneManager.LoadScene(_gameSceneName, LoadSceneMode.Single);

        if (status == SceneEventProgressStatus.Started) return;
        
        Debug.LogWarning($"GameStarter : 게임 씬 로드 실패 - {status}");
    }
}
