using UnityEngine;

public class PitfallTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore the collision if the incoming collider is a trigger itself
        if (other.isTrigger) return;

        // Find the main Rigidbody2D associated with the entering solid collider
        Rigidbody2D rb = other.attachedRigidbody;

        // Safety Check: Only affect objects with a Rigidbody, 
        // and ignore static environment colliders (like floors/walls)
        if (rb != null && rb.bodyType != RigidbodyType2D.Static)
        {
            ApplyFallState(rb.gameObject, rb);
        }
    }

    private void ApplyFallState(GameObject target, Rigidbody2D rb)
    {
        // 1. Change all colliders to TRIGGERS instead of disabling them.
        // This lets the object pass through solid walls/floors, but still register with the CollectionZone.
        Collider2D[] colliders = target.GetComponentsInChildren<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            col.isTrigger = true;
        }

        // 2. Adjust physics to lock horizontal movement
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        // Freeze the X-axis and rotation so the object falls straight down
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

        // 3. Check if the object has a PlayerInputBroker and disable it
        PlayerInputBroker inputBroker = target.GetComponent<PlayerInputBroker>();
        if (inputBroker != null)
        {
            inputBroker.enabled = false;
        }

        Debug.Log($"[Pitfall] {target.name} colliders converted to triggers. Horizontal movement locked.");
    }
}