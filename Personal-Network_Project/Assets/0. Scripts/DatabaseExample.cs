using System;
using Firebase.Auth;
using Firebase.Database;
using UnityEngine;

// 루트
//      - 유저
//          - UID
//              - 승리 수
public class DatabaseExample : MonoBehaviour
{
    [ContextMenu("DatabaseTest/Save")]
    private async void Save()
    {
        try
        {
            await GetWindsReference().SetValueAsync(3);
            Debug.Log("DatabaseExample : 저장 완료");
        }
        catch (Exception e)
        {
            Debug.LogError($"DatabaseExample : 저장 실패 - {e.InnerException?.Message}");
        }
    }

    [ContextMenu("DatabaseTest/Load")]
    private async void Load()
    {
        try
        {
            DataSnapshot snapshot = await GetWindsReference().GetValueAsync();

            if (!snapshot.Exists)
            {
                Debug.Log("DatabaseExample : 저장된 값 없음");
                return;
            }

            int wins = (int)(long)snapshot.Value;
            //int wins = Convert.ToInt32(snapshot.Value);
            Debug.Log($"DatabaseExample : 데이터 불러옴 - Wins : {wins}");
        }
        catch (Exception e)
        {
            Debug.LogError($"DatabaseExample : 로드 실패 - {e.InnerException?.Message}");
        }
    }

    private DatabaseReference GetWindsReference()
    {
        string userId = FirebaseAuth.DefaultInstance.CurrentUser.UserId;
        DatabaseReference dataRef = FirebaseDatabase.DefaultInstance
            .GetReference("users")
            .Child(userId)
            .Child("_wins");
        return dataRef;
    }
}
