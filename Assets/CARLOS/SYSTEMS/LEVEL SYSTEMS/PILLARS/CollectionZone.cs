using UnityEngine;

public class CollectionZone : MonoBehaviour
{
    private enum PlayerDeathBehavior
    {
        TeleportToRespawnPoint,
        DisappearAndSpectate
    }

    [Header("Player Death Settings")]
    [Tooltip("Choose what happens to the player when they fall into the zone.")]
    [SerializeField] private PlayerDeathBehavior playerBehavior = PlayerDeathBehavior.TeleportToRespawnPoint;

    [Tooltip("Assign an empty GameObject placed at your starting point/safe zone.")]
    [SerializeField] private Transform playerRespawnPoint;

    private void OnTriggerStay2D(Collider2D other)
    {
        ItemData item = other.GetComponent<ItemData>();
        if (item != null)
        {
            if (other.transform.parent == null)
            {
                Collect(item);
            }
        }
    }

    private void Collect(ItemData item)
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(item.pointValue);
        }
        else
        {
            Debug.LogWarning("[CollectionZone] ScoreManager instance not found in the scene.");
        }

        Debug.Log($"[CollectionZone] Successfully deposited: {item.gameObject.name} (+{item.pointValue} pts)");

        if (item.CompareTag("Player"))
        {
            HandlePlayerCollision(item.gameObject);
        }
        else
        {
            Destroy(item.gameObject);
        }
    }

    private void HandlePlayerCollision(GameObject player)
    {
        if (playerBehavior == PlayerDeathBehavior.TeleportToRespawnPoint)
        {
            RespawnPlayer(player);
        }
        else if (playerBehavior == PlayerDeathBehavior.DisappearAndSpectate)
        {
            KillPlayer(player);
        }
    }

    private void RespawnPlayer(GameObject player)
    {
        Debug.Log("[CollectionZone] Player collected. Restoring state and respawning.");

        // 1. Re-enable all colliders and convert them back from triggers to solid
        Collider2D[] colliders = player.GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.isTrigger = false;
            col.enabled = true;
        }

        // 2. Reset physics state
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        // 3. Re-enable inputs
        PlayerInputBroker inputBroker = player.GetComponent<PlayerInputBroker>();
        if (inputBroker != null)
        {
            inputBroker.enabled = true;
        }

        // 4. Teleport
        if (playerRespawnPoint != null)
        {
            player.transform.position = playerRespawnPoint.position;
        }
        else
        {
            player.transform.position = Vector3.zero;
            Debug.LogWarning("[CollectionZone] No Player Respawn Point assigned! Teleported to Vector3.zero.");
        }
    }

    private void KillPlayer(GameObject player)
    {
        Debug.Log("[CollectionZone] Player collected. Initiating spectator/death state.");

        // 1. Switch camera to alternate targets first
        if (CameraTargetManager.Instance != null)
        {
            CameraTargetManager.Instance.StartFollowingAlternate();
        }

        // 2. Disable the player object so they disappear
        player.SetActive(false);
    }
}