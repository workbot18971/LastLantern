using UnityEngine;

public class LevelSpawnPoint : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";

    private void Start()
    {
        // Find the player that survived the scene transition
        GameObject player = GameObject.FindWithTag(playerTag);

        if (player != null)
        {
            // Move the player to this spawn point's exact position
            player.transform.position = transform.position;

            // Reset any physics velocity to prevent the player from drifting or falling immediately
            if (player.TryGetComponent<Rigidbody2D>(out var rb))
            {
                rb.linearVelocity = Vector2.zero;
            }

            Debug.Log($"[SpawnPoint] Positioned {player.name} at the start of the level.");
        }
        else
        {
            Debug.LogWarning("[SpawnPoint] No player found in the scene to position.");
        }
    }
}