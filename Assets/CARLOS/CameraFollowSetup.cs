using UnityEngine;
using Unity.Cinemachine; // Updated namespace for newer Unity versions

public class CameraFollowSetup : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void Start()
    {
        // In Cinemachine v3, the component is renamed to CinemachineCamera
        CinemachineCamera vcam = GetComponent<CinemachineCamera>();
        GameObject player = GameObject.FindWithTag(playerTag);

        if (vcam != null && player != null)
        {
            vcam.Follow = player.transform;
            vcam.LookAt = player.transform;
        }
    }
}