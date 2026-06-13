using UnityEngine;

public class DoorInteract : MonoBehaviour
{
    public enum DoorType
    {
        LocalTeleport,
        LevelExit
    }

    [Header("Door Configuration")]
    public DoorType doorType = DoorType.LocalTeleport;

    [Header("Local Teleport Settings")]
    public Transform destination;

    [Header("Level Exit Settings")]
    public string nextSceneName;
}