using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;

public class NetworkStartUI : MonoBehaviour
{
    private const int MAX_CONNECTIONS = 3;
    private const string CONNETCION_TYPE = "dtls";
        
    [SerializeField] private Button _hostButton;
    [SerializeField] private Button _clientButton;
    [SerializeField] private TMP_InputField _joinCodeInput;
    [SerializeField] private TextMeshProUGUI _joinCodeText;
    
    private UnityTransport _transport;
    
    private void OnEnable()
    {
        BindeButtonEvents();
    }
        
    private void Start()
    {
        CacheComponents();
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
        
    private void BindeButtonEvents()
    {
        _hostButton.onClick.AddListener(OnHostButtonClicked);
        _clientButton.onClick.AddListener(OnClientButtonClicked);
    }
        
    private void UnbindButtonEvents()
    {
        _hostButton.onClick.RemoveListener(OnHostButtonClicked);
        _clientButton.onClick.RemoveListener(OnClientButtonClicked);
    }

    private async Task<string> StartHostWithRelayAsync()
    {
        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(MAX_CONNECTIONS);
        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        
        _transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, CONNETCION_TYPE));
        NetworkManager.Singleton.StartHost();
        return joinCode;
    }

    private async Task StartClientWithRelayAsync(string joinCode)
    {
        JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
        
        _transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, CONNETCION_TYPE));
        NetworkManager.Singleton.StartClient();
    }

    private void SetButtonInteractable(bool isInteractable)
    {
        _hostButton.interactable = isInteractable;
        _clientButton.interactable = isInteractable;
    }

    private async Task SignInAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"NetworkStartUI : 로그인 완료 - [PlayerId : {AuthenticationService.Instance.PlayerId}]");
            /// 익명 로그인이 아니라, 구글 로그인이나 애플 로그인인 경우
            /// 내 고유 데이터가 존재해야되기 때문에 익명으로 접속해버리면 몇 번 접속했는지 등이 검사할 수 없다.
            /// 따라서 내 정보 등을 담은 토큰을 넘겨주면서 로그인 해야되는데! 이거 도전하지마라 지금은 ㅋㅋㅋㅋ
        }
    }

    private void CacheComponents()
    {
        _transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
    }

    private void HideStartButton()
    {
        _hostButton.gameObject.SetActive(false);
        _clientButton.gameObject.SetActive(false);
    }
    
    private async void OnHostButtonClicked()
    {
        SetButtonInteractable(false);

        try
        {
            await SignInAsync();
            string joinCode = await StartHostWithRelayAsync();
            _joinCodeInput.text = $"join Code : {joinCode}";
            HideStartButton();
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogError($"NetworkStartUI : 서비스 초기화 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
        catch (RequestFailedException e)
        {
            Debug.LogError($"NetworkStartUI : 호스트 시작 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
    }

    private async void OnClientButtonClicked()
    {
        string joinCode = _joinCodeInput.text.Trim();
        if (string.IsNullOrEmpty(joinCode))
        {
            Debug.LogWarning("참가 코드를 입력해야 함.");
            return;
        }
        
        SetButtonInteractable(false);

        try
        {
            await SignInAsync();
            await StartClientWithRelayAsync(joinCode);
            _joinCodeInput.text = $"join Code : {joinCode}";
            HideStartButton();
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogError($"서비스 초기화 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"클라이언트가 참가 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
        catch (RequestFailedException e)
        {
            Debug.LogError($"네트워크 클라이언트 시작 실패 - {e.Message}");
            SetButtonInteractable(true);
        }
    }
        
    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnectionEvent;
    }
        
    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleConnectionEvent;
    }

    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"NetworkStartUI : 접속 - {eventData.EventType}, 클라이언트 {eventData.ClientId}");
    }
}
