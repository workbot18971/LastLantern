using UnityEngine;

public class TrapSpotter : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private LayerMask trapLayer;

    void Update()
    {
        // Draw an invisible circle around this specific player
        Collider2D[] hiddenTraps = Physics2D.OverlapCircleAll(transform.position, detectionRadius, trapLayer);

        foreach (Collider2D trap in hiddenTraps)
        {
            // If we find a trap, make it visible!
            SpriteRenderer trapSprite = trap.GetComponent<SpriteRenderer>();
            if (trapSprite != null && !trapSprite.enabled)
            {
                trapSprite.enabled = true;

                // Optional: Make it glow slightly red so the player knows it's a trap
                trapSprite.color = new Color(1f, 0.5f, 0.5f, 1f);
            }
        }
    }

    // This just draws a circle in the Unity Editor so you can see the radius
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}