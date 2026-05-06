using UnityEngine;
using Unity.Netcode;

public class NetworkManagerBootstrap : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform spawnPoint;

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        Debug.Log("Bootstrap: subscribed to OnClientConnectedCallback");
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        Debug.Log($"Bootstrap: client connected — clientId={clientId}, IsServer={NetworkManager.Singleton.IsServer}");

        if (!NetworkManager.Singleton.IsServer) return;

        Debug.Log($"Bootstrap: playerPrefab={playerPrefab}, spawnPoint={spawnPoint}");

        Vector3 position = spawnPoint != null ? spawnPoint.position : Vector3.zero;
        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

        Debug.Log($"Bootstrap: spawned player for clientId={clientId} at {position}");
    }
}