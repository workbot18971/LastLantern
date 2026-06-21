using UnityEngine;

public class PlayerScaleFlipper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputBroker inputBroker;

    private void Update()
    {
        if (inputBroker == null) return;

        // 1. Read the horizontal input (X axis)
        float horizontalInput = inputBroker.MoveInput.x;

        // 2. Get the current scale to preserve the active size (shrunk or normal)
        Vector3 currentScale = transform.localScale;
        float absoluteXScale = Mathf.Abs(currentScale.x);

        // 3. Flip the X scale sign without changing the scale magnitude
        if (horizontalInput > 0f)
        {
            // Facing Right: Ensure X scale is positive
            transform.localScale = new Vector3(absoluteXScale, currentScale.y, currentScale.z);
        }
        else if (horizontalInput < 0f)
        {
            // Facing Left: Ensure X scale is negative
            transform.localScale = new Vector3(-absoluteXScale, currentScale.y, currentScale.z);
        }
    }
}