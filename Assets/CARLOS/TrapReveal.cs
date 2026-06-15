using UnityEngine;

public class TrapReveal : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float resetTimer = 0.2f;
    private float lastSeenTime;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void SetHighlighted(bool highlighted)
    {
        if (spriteRenderer == null) return;

        if (highlighted)
        {
            spriteRenderer.color = Color.red; // Turns the trap red
            lastSeenTime = Time.time;
        }
    }

    private void Update()
    {
        // If the scout is no longer nearby or light returns, change trap color back
        if (Time.time - lastSeenTime > resetTimer)
        {
            if (spriteRenderer != null && spriteRenderer.color != originalColor)
            {
                spriteRenderer.color = originalColor;
            }
        }
    }
}