using UnityEngine;
using UnityEngine.InputSystem;

public class TrapSpotter : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRadius = 5f;
    [SerializeField] private LayerMask trapLayer;

    // Input System Hook
    private void OnAbility(InputValue value)
    {
        if (value.isPressed) ScanForTraps();
    }

    void Update()
    {
        // Fallback for direct keyboard Q press
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
        {
            ScanForTraps();
        }
    }

    private void ScanForTraps()
    {
        // Draw an invisible circle around this specific player when Q is pressed
        Collider2D[] hiddenTraps = Physics2D.OverlapCircleAll(transform.position, detectionRadius, trapLayer);

        foreach (Collider2D trap in hiddenTraps)
        {
            SpriteRenderer trapSprite = trap.GetComponent<SpriteRenderer>();
            if (trapSprite != null && !trapSprite.enabled)
            {
                trapSprite.enabled = true;
                trapSprite.color = new Color(1f, 0.5f, 0.5f, 1f);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}