using UnityEngine;
using Unity.Netcode;

public class LobbyPlayerCounter : NetworkBehaviour
{
    public static LobbyPlayerCounter Instance { get; private set; }

    private NetworkVariable<int> playerCount = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        playerCount.OnValueChanged += OnPlayerCountChanged;
    }

    public override void OnNetworkDespawn()
    {
        playerCount.OnValueChanged -= OnPlayerCountChanged;
    }

    private void OnPlayerCountChanged(int previous, int next)
    {
        Debug.Log($"LobbyPlayerCounter: count changed from {previous} to {next}");
        LobbyUI lobbyUI = FindAnyObjectByType<LobbyUI>();
        if (lobbyUI != null)
            lobbyUI.OnPlayerCountUpdated(next);
        else
            Debug.LogWarning("LobbyPlayerCounter: LobbyUI not found");
    }

    public void SetCount(int count)
    {
        if (IsServer)
            playerCount.Value = count;
    }

    public int GetCount() => playerCount.Value;
}