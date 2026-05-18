using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpeakerVisuals : MonoBehaviour
{
    [Header("Sprite Configuration")]
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite activeTalkingSprite;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Default to the idle sprite at the start
        if (idleSprite != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    void OnEnable()
    {
        // Subscribe to the broadcast system events
        MicSpeakerSystem.OnBroadcastStarted += ShowActiveSprite;
        MicSpeakerSystem.OnBroadcastStopped += ShowIdleSprite;
    }

    void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        MicSpeakerSystem.OnBroadcastStarted -= ShowActiveSprite;
        MicSpeakerSystem.OnBroadcastStopped -= ShowIdleSprite;
    }

    private void ShowActiveSprite()
    {
        if (activeTalkingSprite != null)
        {
            spriteRenderer.sprite = activeTalkingSprite;
        }
    }

    private void ShowIdleSprite()
    {
        if (idleSprite != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }
}