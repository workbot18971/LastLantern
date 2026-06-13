using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class VoiceChatPhysicsHead : MonoBehaviour
{
    [Header("Talking Physics")]
    public float sensitivity = 100f;
    public float threshold = 0.01f;
    public float flapForce = 50f;

    private Rigidbody2D headRb;
    private float targetLoudness;

    void Start()
    {
        headRb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (MicManager.Instance == null) return;

        // Pull the global volume from the Manager
        float currentLoudness = MicManager.Instance.CurrentVolume * sensitivity;

        if (currentLoudness > threshold)
        {
            targetLoudness = currentLoudness;
        }
        else
        {
            targetLoudness = 0f;
        }
    }

    void FixedUpdate()
    {
        if (targetLoudness > 0)
        {
            headRb.AddTorque(targetLoudness * flapForce * Time.fixedDeltaTime, ForceMode2D.Impulse);
        }
    }
}