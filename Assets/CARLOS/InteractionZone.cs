using UnityEngine;
using System.Collections.Generic;

public class InteractionZone : MonoBehaviour
{
    [SerializeField] private LayerMask targetLayer;
    private List<Rigidbody2D> targetsInRange = new List<Rigidbody2D>();

    // Finds and returns the closest target currently inside the trigger box
    public Rigidbody2D GetNearestTarget()
    {
        // Clean up any null references (e.g., if a player/box was destroyed while inside)
        targetsInRange.RemoveAll(t => t == null);

        if (targetsInRange.Count == 0) return null;

        Rigidbody2D closest = null;
        float minDistance = float.MaxValue;

        foreach (var target in targetsInRange)
        {
            float dist = Vector2.Distance(transform.position, target.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                closest = target;
            }
        }
        return closest;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the overlapping object is on our targeted layer
        if (((1 << other.gameObject.layer) & targetLayer) != 0)
        {
            if (other.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
            {
                // Ensure we don't accidentally add our parent player's Rigidbody
                if (transform.parent != null && other.gameObject != transform.parent.gameObject)
                {
                    if (!targetsInRange.Contains(rb))
                    {
                        targetsInRange.Add(rb);
                    }
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            targetsInRange.Remove(rb);
        }
    }
}