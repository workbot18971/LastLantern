using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;

public class NetworkManagerBootstrap_Multi : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;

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
    }

    private void OnClientConnected(ulong clientId)
    {
        // Only handle late joiners after the scene is already loaded
        if (!NetworkManager.Singleton.IsServer) return;
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Level1") return;

        SpawnPlayer(clientId);
    }

    private void SpawnPlayer(ulong clientId)
    {
        GameObject spawnPointObj = GameObject.Find("SpawnPoint");
        Debug.Log($"SpawnPlayer: clientId={clientId}, SpawnPoint found={spawnPointObj != null}");

        Vector3 position = spawnPointObj != null ? spawnPointObj.transform.position : Vector3.zero;
        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

        if (NetworkManager.Singleton.LocalClientId == clientId)
        {
            CinemachineCamera cam = FindAnyObjectByType<CinemachineCamera>();
            Debug.Log($"SpawnPlayer: camera found={cam != null}");
            if (cam != null)
            {
                cam.Follow = player.transform;
                cam.LookAt = player.transform;
            }
        }
    }
}