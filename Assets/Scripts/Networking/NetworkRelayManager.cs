using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public sealed class NetworkRelayManager : MonoBehaviour
{
    [SerializeField]
    private int _maxConnections = 4;

    private Allocation _allocation;
    private string _joinCode = "";

    private UnityTransport _unityTransport;

    public string JoinCode
    {
        get => _joinCode;
        set => _joinCode = value;
    }

    private string _defaultAddress;
    private ushort _defaultPort;

    private void Start()
    {
        _unityTransport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        _defaultAddress = _unityTransport.ConnectionData.Address;
        _defaultPort = _unityTransport.ConnectionData.Port;
    }

    public async Task<bool> CreateAllocationAsync()
    {
        try
        {
            _allocation = await RelayService.Instance.CreateAllocationAsync(_maxConnections);
            _joinCode = await RelayService.Instance.GetJoinCodeAsync(_allocation.AllocationId);

            // Dima: write to clipboard
            GUIUtility.systemCopyBuffer = _joinCode;

            var relayServerData = new RelayServerData(_allocation, "dtls");
            _unityTransport.SetRelayServerData(relayServerData);

            return true;
        }
        catch (RelayServiceException e)
        {
            Debug.LogError(e);

            return false;
        }
    }

    public async Task<bool> JoinAllocationAsync()
    {
        try
        {
            var joinAllocation = await RelayService.Instance.JoinAllocationAsync(_joinCode);

            var relayServerData = new RelayServerData(joinAllocation, "dtls");
            _unityTransport.SetRelayServerData(relayServerData);

            return true;
        }
        catch (RelayServiceException e)
        {
            Debug.LogError(e);

            return false;
        }
    }

    public void SetOfflineConnectionData()
    {
        _unityTransport.SetConnectionData("127.0.0.1", 7777);
    }
}
