using System.Collections;
using UnityEngine;
using TMPro;
using Unity.Netcode;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class RoundTimer : NetworkBehaviour
{
    [SerializeField] private string _resultSceneName = "SCN-02_Result";
    [SerializeField] private string _gameSceneName = "SCN-01_Game";
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private int _roundSeconds;
    private float _countdownDelay = 1.0f;

    private NetworkVariable<int> _remainingSeconds = new(0);
    private Coroutine _countDownRoutine;
    private WaitForSeconds _countDownRoutineWait;

    private void Awake()
    {
        _countDownRoutineWait = new WaitForSeconds(_countdownDelay);
    }

    public override void OnNetworkSpawn()
    {
        BindValueEvents();
        InitServerTimer();
        InitDisplay();
    }

    public override void OnNetworkDespawn()
    {
        StopCountDown();
        UnbindValueEvents();
        UnbindSceneEvents();
    }

    private void BindValueEvents()
    {
        _remainingSeconds.OnValueChanged += HandleRemainingSecondsChanged;
    }

    private void UnbindValueEvents()
    {
        _remainingSeconds.OnValueChanged -= HandleRemainingSecondsChanged;
    }

    private void BindSceneEvents()
    {
        NetworkManager.SceneManager.OnLoadEventCompleted += HandleLoadEventCompleted;
    }

    private void UnbindSceneEvents()
    {
        if (!IsServer) return;
        if (NetworkManager.SceneManager == null) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= HandleLoadEventCompleted;
    }

    private void HandleLoadEventCompleted(string sceneName, LoadSceneMode mode, List<ulong> clientsCompleted, List<ulong> clientsTimeOut)
    {
        if (sceneName != _gameSceneName) return;
        StartCountDown();
    }

    private void InitServerTimer()
    {
        if (!IsServer) return;
        _remainingSeconds.Value = _roundSeconds;
        BindSceneEvents();
    }

    private void HandleRemainingSecondsChanged(int previous, int current)
    {
        ShowRemainingSeconds(current);
    }

    private void ShowRemainingSeconds(int seconds)
    {
        _timerText.text = $"Time : {seconds}";
    }

    private void InitDisplay()
    {
        ShowRemainingSeconds(_remainingSeconds.Value);
    }

    private void StartCountDown()
    {
        if (_countDownRoutine != null) return;
        _countDownRoutine = StartCoroutine(CountDownRoutine());
    }

    private void StopCountDown()
    {
        if (_countDownRoutine == null) return;
        StopCoroutine(_countDownRoutine);
        _countDownRoutine = null;
    }

    private IEnumerator CountDownRoutine()
    {
        while (_remainingSeconds.Value > 0)
        {
            yield return _countDownRoutineWait;
            _remainingSeconds.Value--;
        }
        
        _countDownRoutine = null;
        LoacNetworkResultScene();
    }

    private void LoacNetworkResultScene()
    {  
        SceneEventProgressStatus status = 
        NetworkManager.SceneManager.LoadScene(_resultSceneName, LoadSceneMode.Single);

        if (status == SceneEventProgressStatus.Started) return;
        Debug.LogWarning($"RoundTimer : 결과 씬 로드 실패 - {status}");
    }
}
