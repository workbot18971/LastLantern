using System.Collections;
using UnityEngine;

public class WheelSlotRollOff : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private SpinningWheelTrapController wheelController;
    [SerializeField] private Transform wheelTransform;

    [Tooltip("The DamageOnCollide script attached to the wheel. This will be forced OFF on startup and only turned ON when the wheel falls.")]
    [SerializeField] private DamageOnCollide damageOnCollideScript;

    [Tooltip("List of slot indices (0 to 7) that cause the wheel to fall off.")]
    [SerializeField] private int[] targetSlotIndices = new int[] { 1 };

    [Header("Fall Settings")]
    [Tooltip("Probability of falling (0.9 = 90% chance)")]
    [Range(0f, 1f)]
    [SerializeField] private float fallProbability = 0.9f;
    [SerializeField] private float delayBeforeFall = 1.0f;

    [Header("Physics Forces")]
    [Tooltip("X is horizontal push right, Y is upward bounce.")]
    [SerializeField] private Vector2 pushForce = new Vector2(8f, 3f);
    [Tooltip("Negative values make it roll forward to the right.")]
    [SerializeField] private float rollTorque = -15f;
    [Tooltip("The mass the wheel will have when it becomes a dynamic Rigidbody.")]
    [SerializeField] private float customWheelMass = 10f; // New custom mass field

    private bool hasFallen = false;

    private void Start()
    {
        // SAFEGUARD: Automatically disable the damage script on startup 
        // so it cannot accidentally hurt the player while spinning.
        if (damageOnCollideScript != null)
        {
            damageOnCollideScript.enabled = false;
        }
    }

    private void OnEnable()
    {
        if (wheelController != null) wheelController.OnSpinFinished += CheckResult;
    }

    private void OnDisable()
    {
        if (wheelController != null) wheelController.OnSpinFinished -= CheckResult;
    }

    private void CheckResult(int landedIndex, string optionName)
    {
        if (hasFallen) return;

        // If the landed index is matched in our array...
        if (IsTargetIndex(landedIndex))
        {
            // ...roll the dice to see if it falls
            if (Random.value <= fallProbability)
            {
                StartCoroutine(FallSequence());
            }
        }
    }

    private bool IsTargetIndex(int index)
    {
        if (targetSlotIndices == null) return false;

        for (int i = 0; i < targetSlotIndices.Length; i++)
        {
            if (targetSlotIndices[i] == index) return true;
        }
        return false;
    }

    private IEnumerator FallSequence()
    {
        hasFallen = true;

        // Wait a brief moment before falling
        yield return new WaitForSeconds(delayBeforeFall);

        if (wheelTransform == null) yield break;

        // 1. Detach from the stand
        wheelTransform.SetParent(null);

        // 2. Ensure it has a Rigidbody2D to fall
        Rigidbody2D rb = wheelTransform.gameObject.GetComponent<Rigidbody2D>();
        if (rb == null) rb = wheelTransform.gameObject.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f; // Ensure gravity is active for falling

        // Apply custom mass (defaults to 10f if customWheelMass is 0 or less)
        rb.mass = customWheelMass > 0 ? customWheelMass : 10f;

        // 3. Ensure it has a Collider2D to hit the ground
        CircleCollider2D col = wheelTransform.gameObject.GetComponent<CircleCollider2D>();
        if (col == null) col = wheelTransform.gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = false;

        // 4. Enable the referenced DamageOnCollide component
        if (damageOnCollideScript != null)
        {
            damageOnCollideScript.enabled = true;
        }
        else
        {
            Debug.LogWarning($"[WheelSlotRollOff] No 'DamageOnCollide' component is assigned to the slot on {gameObject.name}.");
        }

        // 5. Clear any existing velocity before applying new forces
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        // 6. Push it off
        rb.AddForce(pushForce, ForceMode2D.Impulse);
        rb.AddTorque(rollTorque, ForceMode2D.Impulse);
    }
}