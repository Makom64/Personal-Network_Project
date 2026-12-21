using Unity.Netcode;
using UnityEngine;

public class PlayerHitEffect : NetworkBehaviour
{
    [SerializeField] private NetworkObject _hitEffectPrefab;

    private ParticleSystem _hitEffect;
    private NetworkObject _networkObject;

    private void Awake()
    {
        _hitEffect = _hitEffectPrefab.GetComponent<ParticleSystem>();
    }
    
    [Rpc(SendTo.ClientsAndHost)]
    public void PlayEffectRpc()
    {
        _networkObject = Instantiate(_hitEffectPrefab, transform.position, transform.rotation);
    }

    private void Update()
    {
        if (!_hitEffect.isPlaying)
        {
            Destroy(_networkObject);
        }
    }
}
