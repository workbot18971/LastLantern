using UnityEngine;
using UnityEngine.InputSystem; // Required for the New Input System

[RequireComponent(typeof(ItemData))]
public class ItemPickup : MonoBehaviour
{
    [Header("Primary Input (Action Map)")]
    [Tooltip("Assign your Interact Action from your Input Actions Asset here.")]
    public InputActionReference pickupAction;

    [Header("Failsafe Input (Direct Keyboard)")]
    [Tooltip("If the Action Map above isn't assigned or enabled, this physical key will be used instead.")]
    public Key fallbackKey = Key.E;

    [Header("Pickup Settings")]
    [Tooltip("Trigger radius added automatically if no Trigger Collider exists.")]
    public float pickupRadius = 1.5f;

    private ItemData itemData;
    private bool playerInRange = false;

    void Awake()
    {
        itemData = GetComponent<ItemData>();
        EnsureTriggerExists();
    }

    void OnEnable()
    {
        // FIX: This forces the Action Map asset to turn on. 
        // Without this, InputActionReferences often won't register any inputs!
        if (pickupAction != null && pickupAction.action != null)
        {
            pickupAction.action.Enable();
        }
    }

    private void EnsureTriggerExists()
    {
        Collider2D[] colliders = GetComponents<Collider2D>();
        foreach (Collider2D col in colliders)
        {
            if (col.isTrigger) return;
        }

        CircleCollider2D trigger = gameObject.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = pickupRadius;
    }

    void Update()
    {
        if (!playerInRange) return;

        bool inputDetected = false;

        // 1. Try the Action Map first
        if (pickupAction != null && pickupAction.action != null)
        {
            inputDetected = pickupAction.action.WasPressedThisFrame();
        }

        // 2. FAILSAFE: If the action map didn't fire, check the keyboard directly
        if (!inputDetected && Keyboard.current != null)
        {
            inputDetected = Keyboard.current[fallbackKey].wasPressedThisFrame;
        }

        // If either system registered the press, bag the loot
        if (inputDetected)
        {
            Collect();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            // Smart UI text: figures out if it should print the Action Map binding or the fallback key
            string buttonName = (pickupAction != null && pickupAction.action != null)
                ? pickupAction.action.GetBindingDisplayString()
                : fallbackKey.ToString();

            Debug.Log($"[Pickup] Press [{buttonName}] to collect {gameObject.name} ({itemData.pointValue} pts)");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    private void Collect()
    {
        if (ScoreManager.Instance == null)
        {
            Debug.LogWarning("[Pickup] ScoreManager not found in scene!");
            return;
        }

        Debug.Log($"[Pickup] Collected: {gameObject.name}");
        ScoreManager.Instance.AddScore(itemData.pointValue);

        Destroy(gameObject);
    }
}