using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;

public class RelayManager : MonoBehaviour
{
    public static RelayManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Called once at app start before anything else
    public async Task InitializeUGS()
    {
        if (UnityServices.State == ServicesInitializationState.Initialized) return;

        await UnityServices.InitializeAsync();
        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        Debug.Log($"Signed in as: {AuthenticationService.Instance.PlayerId}");
    }

    // Host calls this — creates a relay allocation and returns the join code
    public async Task<string> CreateRelay(int maxPlayers = 4)
    {
        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers);
        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

        RelayServerData relayData = AllocationUtils.ToRelayServerData(allocation, "dtls");
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayData);
        NetworkManager.Singleton.StartHost();

        // Spawn the LobbyPlayerCounter after host starts
        LobbyPlayerCounter counter = LobbyPlayerCounter.Instance;
        if (counter != null)
        {
            counter.GetComponent<NetworkObject>().Spawn();
            Debug.Log("RelayManager: LobbyPlayerCounter spawned");
        }
        else
        {
            Debug.LogWarning("RelayManager: LobbyPlayerCounter instance is null");
        }

        Debug.Log($"Relay created — join code: {joinCode}");
        return joinCode;
    }

    // Client calls this with the code the host shared
    public async Task JoinRelay(string joinCode)
    {
        JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

        RelayServerData relayData = AllocationUtils.ToRelayServerData(allocation, "dtls");
        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayData);
        NetworkManager.Singleton.StartClient();

        //Debug.Log($"Joined relay with code: {joinCode}");
    }
}