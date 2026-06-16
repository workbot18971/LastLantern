using UnityEngine;

public class PlayerScaleFlipper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputBroker inputBroker;

    private Vector3 originalScale; // Stores the starting scale of your character

    private void Awake()
    {
        // 1. Record the original scale when the game starts.
        // This ensures any custom scale values set in the Inspector are preserved.
        originalScale = transform.localScale;
    }

    private void Update()
    {
        if (inputBroker == null) return;

        // 2. Read only the horizontal input (X axis)
        float horizontalInput = inputBroker.MoveInput.x;

        // 3. Flip the scale depending on which direction the player is trying to move
        if (horizontalInput > 0f)
        {
            // Facing Right: Restore the original starting scale
            transform.localScale = originalScale;
        }
        else if (horizontalInput < 0f)
        {
            // Facing Left: Multiply the X scale by -1 to mirror the entire GameObject
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
        }
    }
}