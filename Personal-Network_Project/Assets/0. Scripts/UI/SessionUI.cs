using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;

public class SessionUI : MonoBehaviour
{
    [SerializeField] private int _maxPlayerCount;
    [SerializeField] private int _listSize;
    
    [SerializeField] private TMP_InputField _roomNameInput;
    [SerializeField] private TMP_InputField _joinCodeInput;
    
    [SerializeField] private Button _createRoomButton;
    [SerializeField] private Button _refreshRoomButton;
    [SerializeField] private Button _joinButton;

    [SerializeField] private Button[] _sessionButtons;
    [SerializeField] private TextMeshProUGUI[] _sessionButtonTexts;
    
    [SerializeField] private Image _sessionPanelImage;
    [SerializeField] private TextMeshProUGUI _roomCodeText;

    private ISession _session;
    
    // 이벤트 함수 -----------------------------------------------------------------
    private void Awake()
    {
        CacheComponents();
    }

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
    
    // 버튼 이벤트 구독/해제 ----------------------------------------------------------------------------------
    
    private void BindButtonEvents()
    {
        _createRoomButton.onClick.AddListener(OnCreateRoomButtonClicked);
        _refreshRoomButton.onClick.AddListener(OnRefreshRoomButtonClicked);
        _joinButton.onClick.AddListener(OnJoinButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _createRoomButton.onClick.RemoveListener(OnCreateRoomButtonClicked);
        _refreshRoomButton.onClick.RemoveListener(OnRefreshRoomButtonClicked);
        _joinButton.onClick.RemoveListener(OnJoinButtonClicked);
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnetionEvent;
    }
    
    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleConnetionEvent;
    }

    private async void OnCreateRoomButtonClicked()
    {
        if (!TryReadRoomName(out string roomName)) return;
        
        SetButtonsInteractable(false);

        try
        {
            await SignInAsync();
            _session = await CreateSessionAsync(roomName);
            HideSessionPanel();
            ShowRoomCode();
        }
        catch (ServicesInitializationException e) // 유니티 서비스
        {
            Debug.LogError($"SessionUI: 서비스 초기화 실패 - {e.Message}");
            SetButtonsInteractable(true);
        }
        catch (SessionException e) // 세션
        {
            Debug.LogError($"SessionUI: 방 만들기 실패 {e.Error} - {e.Message}");
            SetButtonsInteractable(true);
        }
        catch (RequestFailedException e) // 응답
        {
            Debug.LogError($"SessionUI: 로그인 실패 - {e.Message}");
            SetButtonsInteractable(true);
        }
    }
    
    private void OnRefreshRoomButtonClicked()
    {
        
    }

    private async void OnJoinButtonClicked()
    {
        if (!TryReadRoomCode(out string roomCode)) return;
        
        SetButtonsInteractable(false);

        try
        {
            await SignInAsync();
            _session = await MultiplayerService.Instance.JoinSessionByCodeAsync(roomCode);
            ShowRoomCode();
            HideSessionPanel();
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogError($"SessionUI: 서비스 초기화 실패 - {e.Message}");
            SetButtonsInteractable(true);
        }
        catch (SessionException e)
        {
            Debug.LogError($"SessionUI: 방 참여 실패 {e.Error} - {e.Message}");
            SetButtonsInteractable(true);
        }
        catch (RequestFailedException e)
        {
            Debug.LogError($"SessionUI: 로그인 실패 - {e.Message}");
            SetButtonsInteractable(true);
        }
    }
    
    // 메서드 --------------------------------------------------------------------------------------------------------------------------------

    private void HandleConnetionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"SessionUI : {eventData.EventType}. 클라이언트 {eventData.ClientId}");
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
            Debug.Log($"SessionUI : 로그인 완료, PlayerId : {AuthenticationService.Instance.PlayerId}");
        }
    }

    private void SetButtonsInteractable(bool isInteractable)
    {
        _createRoomButton.interactable = isInteractable;
        _refreshRoomButton.interactable = isInteractable;
        _joinButton.interactable = isInteractable;

        for (int a = 0; a < _sessionButtons.Length; a++)
        {
            _sessionButtons[a].interactable = isInteractable;
        }
    }

    private bool TryReadRoomName(out string roomName)
    {
        roomName = _roomNameInput.text.Trim();

        if (!string.IsNullOrEmpty(roomName)) return true;
        
        Debug.Log($"SessionUI : 방 이름을 입력하세요.");
        return false;
    }

    private bool TryReadRoomCode(out string roomCode)
    {
        roomCode = _joinCodeInput.text.Trim();
        if (!string.IsNullOrEmpty(roomCode)) return true;
        
        Debug.Log($"SessionUI : 방 코드를 입력하세요.");
        return false;
    }

    private async Task<ISession> CreateSessionAsync(string roomName)
    {
        SessionOptions options = new SessionOptions();
        options.Name = roomName;
        options.MaxPlayers =  _maxPlayerCount;
        
        IHostSession session = await MultiplayerService.Instance.CreateSessionAsync(options);
        return session;
    }

    private void CacheComponents()
    {
        _sessionButtonTexts = new TextMeshProUGUI[_sessionButtons.Length];

        for (int a = 0; a < _sessionButtons.Length; a++)
        {
            _sessionButtonTexts[a] = _sessionButtons[a].GetComponentInChildren<TextMeshProUGUI>();
        }
    }

    private void HideSessionPanel()
    {
        _sessionPanelImage.gameObject.SetActive(false);
    }

    private void ShowRoomCode()
    {
        _roomCodeText.text = $"Room Code : {_session.Code}";
    }
}
