using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;

public class NetworkManagerBootstrap_OneTimer : MonoBehaviour //this script might be hard coded to force a host spawn - Beast Boi
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform spawnPoint;

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.StartHost();
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;

        Vector3 position = spawnPoint != null ? spawnPoint.position : Vector3.zero;
        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

        // Only assign the camera for the local player, not remote clients
        if (NetworkManager.Singleton.LocalClientId == clientId)
        {
            CinemachineCamera cam = FindAnyObjectByType<CinemachineCamera>();
            if (cam != null)
            {
                cam.Follow = player.transform;
                cam.LookAt = player.transform;
            }
            else
            {
                Debug.LogWarning("Bootstrap: no CinemachineCamera found in scene");
            }
        }
    }
}