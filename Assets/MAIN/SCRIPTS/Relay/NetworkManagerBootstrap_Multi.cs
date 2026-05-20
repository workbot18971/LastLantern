using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;

public class NetworkManagerBootstrap_Multi : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;

    private int spawnIndex = 0;

    private void Start()
    {
        //Debug.Log("Bootstrap: subscribing to OnClientConnectedCallback");
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;

        // Subscribe to scene events after host starts
        NetworkManager.Singleton.OnServerStarted += OnServerStarted;
    }

    private void OnServerStarted()
    {
        //Debug.Log("Bootstrap: server started, subscribing to OnLoadEventCompleted");
        spawnIndex = 0;
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnSceneLoadCompleted;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnServerStarted -= OnServerStarted;
            if (NetworkManager.Singleton.SceneManager != null)
                NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnSceneLoadCompleted;
        }
    }

    // Fires on all clients once the scene is fully loaded
    private void OnSceneLoadCompleted(string sceneName, UnityEngine.SceneManagement.LoadSceneMode loadSceneMode, System.Collections.Generic.List<ulong> clientsCompleted, System.Collections.Generic.List<ulong> clientsTimedOut)
    {
        Debug.Log($"OnSceneLoadCompleted: scene={sceneName}, IsServer={NetworkManager.Singleton.IsServer}");

        if (!NetworkManager.Singleton.IsServer) return;

        Debug.Log($"OnSceneLoadCompleted: connected clients count={NetworkManager.Singleton.ConnectedClientsIds.Count}");

        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            Debug.Log($"OnSceneLoadCompleted: spawning for clientId={clientId}");
            SpawnPlayer(clientId);
        }

        if (LobbyPlayerCounter.Instance != null)
        {
            LobbyPlayerCounter.Instance.SetCount(NetworkManager.Singleton.ConnectedClientsIds.Count);
            Debug.Log($"LobbyPlayerCounter: set count to {NetworkManager.Singleton.ConnectedClientsIds.Count}");
        }
        else
        {
            Debug.LogWarning("LobbyPlayerCounter: Instance is null!");
        }
    }

    private void OnClientConnected(ulong clientId)
    {
        // Only handle late joiners after the scene is already loaded
        if (!NetworkManager.Singleton.IsServer) return;
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Level1") return;

        SpawnPlayer(clientId);

        if (LobbyPlayerCounter.Instance != null)
            LobbyPlayerCounter.Instance.SetCount(NetworkManager.Singleton.ConnectedClientsIds.Count);
    }

    private void SpawnPlayer(ulong clientId)
    {
        string[] spawnNames = { "SpawnPoint1", "SpawnPoint2", "SpawnPoint3", "SpawnPoint4" };

        Vector3 position = Vector3.zero;
        if (spawnIndex < spawnNames.Length)
        {
            GameObject spawnPointObj = GameObject.Find(spawnNames[spawnIndex]);
            if (spawnPointObj != null)
                position = spawnPointObj.transform.position;
        }

        bool isPlayerFour = spawnIndex == 3;
        spawnIndex++;

        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);

        // Add observer component before spawning so it's ready on all clients
        if (isPlayerFour)
            player.AddComponent<PlayerControllerObserver>();

        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);
    }
}