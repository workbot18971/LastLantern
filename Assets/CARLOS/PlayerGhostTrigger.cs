using UnityEngine;
using System.Collections;

public class PlayerGhostTrigger : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("How long the player stays non-collidable.")]
    public float ghostDuration = 2.0f;

    [Header("Manual Control (Inspector)")]
    [Tooltip("Drag your Player object here to use the manual toggle below.")]
    public GameObject playerObject;

    [Tooltip("Check this during Play Mode to ghost the assigned playerObject.")]
    public bool activateDeactivation = false;

    private void Update()
    {
        // Manual Inspector Toggle Logic
        if (activateDeactivation)
        {
            if (playerObject != null)
            {
                Collider2D col = playerObject.GetComponent<Collider2D>();
                if (col != null) StartCoroutine(DisableCollisionsRoutine(col));
            }
            else
            {
                Debug.LogWarning("Assign a Player Object in the inspector to use the manual toggle!");
            }
            activateDeactivation = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Automated Trigger Logic (When the player walks into the box)
        if (other.CompareTag("Player"))
        {
            StartCoroutine(DisableCollisionsRoutine(other));
        }
    }

    private IEnumerator DisableCollisionsRoutine(Collider2D targetCol)
    {
        // Disable the collider
        targetCol.enabled = false;
        Debug.Log($"{targetCol.name} is now a ghost.");

        // Wait
        yield return new WaitForSeconds(ghostDuration);

        // Re-enable
        if (targetCol != null)
        {
            targetCol.enabled = true;
            Debug.Log($"{targetCol.name} is solid again.");
        }
    }
}