using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;

public class NetworkManagerBootstrap_Multi : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        // Finds the SpawnPoint in whatever scene is currently loaded
        GameObject spawnPointObj = GameObject.Find("SpawnPoint");
        Vector3 position = spawnPointObj != null ? spawnPointObj.transform.position : Vector3.zero;

        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

        // Assign camera only for the local player
        if (NetworkManager.Singleton.LocalClientId == clientId)
        {
            CinemachineCamera cam = FindAnyObjectByType<CinemachineCamera>();
            if (cam != null)
            {
                cam.Follow = player.transform;
                cam.LookAt = player.transform;
            }
        }
    }
}