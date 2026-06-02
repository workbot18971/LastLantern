using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;

public class NetworkManagerBootstrap_Multi : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    private int spawnIndex = 0;

    private void Start()
    {
        Debug.Log("Bootstrap: Start() called");
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnServerStarted += OnServerStarted;
        Debug.Log("Bootstrap: subscribed to OnServerStarted");
    }

    private void OnServerStarted()
    {
        Debug.Log("Bootstrap: OnServerStarted fired");
        spawnIndex = 0;
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnSceneLoadCompleted;
        Debug.Log("Bootstrap: subscribed to OnLoadEventCompleted");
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

    private void OnSceneLoadCompleted(string sceneName, UnityEngine.SceneManagement.LoadSceneMode loadSceneMode, System.Collections.Generic.List<ulong> clientsCompleted, System.Collections.Generic.List<ulong> clientsTimedOut)
    {
        Debug.Log($"OnSceneLoadCompleted: scene={sceneName}, IsServer={NetworkManager.Singleton.IsServer}");

        if (!NetworkManager.Singleton.IsServer) return;

        Debug.Log($"OnSceneLoadCompleted: connected clients={NetworkManager.Singleton.ConnectedClientsIds.Count}");

        foreach (ulong clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            Debug.Log($"OnSceneLoadCompleted: spawning for clientId={clientId}");
            SpawnPlayer(clientId);
        }
    }

    private void OnClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Level1") return;

        SpawnPlayer(clientId);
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

        spawnIndex++;

        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);
    }
}