using Unity.Netcode;
using UnityEngine;

public class PlayerHitEffect : MonoBehaviour
{
    [Rpc(SendTo.ClientsAndHost)]
    public void PlayEffectRpc()
    {
        
    }
}
