using System;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using TMPro;
using UnityEngine;

public class RecordSaver : MonoBehaviour
{
    [SerializeField] private string _userPath = "users";
    [SerializeField] private TextMeshProUGUI _recordText;

    public async void Save(MatchResult result)
    {
        FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;
        
        try
        {
            PlayerRecord record = await LoadRecordAsync(user.UserId);
            record.AddResult(user.DisplayName, result);
            await SaveRecordAsync(user.UserId, record);
            ShowRecord(record);
            
            Debug.Log($"RecordSaver : 전적 저장 - {record.Wins} Wins / {record.Losses} Losses");
        }
        catch (DatabaseException e)
        {
            Debug.LogError($"RecordSaver : 전적 저장 실패 - {e.InnerException?.Message ?? e.Message}");
        }
        catch (FirebaseException e)
        {
            Debug.LogError($"'RecordSaver : 전적 저장 실패 - {e.Message}");
        }
    }

    private async Task<PlayerRecord> LoadRecordAsync(string userId)
    {
        DataSnapshot snapShot = await GetUserReference(userId).GetValueAsync();
        if(!snapShot.Exists) return new PlayerRecord();
        return JsonUtility.FromJson<PlayerRecord>(snapShot.GetRawJsonValue());
    }

    private async Task SaveRecordAsync(string userId, PlayerRecord record)
    {
        // Json으로 변환
        string json = JsonUtility.ToJson(record);
        // 레퍼런스에 접근 > json 기준으로 저장
        await GetUserReference(userId).SetRawJsonValueAsync(json);
    }

    private void ShowRecord(PlayerRecord record)
    {
        _recordText.text = $"{record.Wins} Wins / {record.Losses} Losses)";
    }

    private DatabaseReference GetUserReference(string userId)
    {
        return FirebaseDatabase.DefaultInstance
            .GetReference(_userPath)
            .Child(userId);
    }
}
