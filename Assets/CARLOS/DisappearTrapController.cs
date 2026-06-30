using UnityEngine;

public class DisappearTrapController : MonoBehaviour
{
    [Header("Disappear Settings")]
    [Tooltip("The GameObject that will disappear when this trap is activated.")]
    [SerializeField] private GameObject targetObject;

    [Tooltip("If checked, the target object is completely destroyed. If unchecked, it is deactivated (SetActive(false)).")]
    [SerializeField] private bool destroyInsteadOfDeactivate = false;

    private bool isTrapActive = false;

    private void Awake()
    {
        if (targetObject == null)
        {
            Debug.LogWarning($"[DisappearTrapController] on '{gameObject.name}': Target Object is missing. Please assign it in the inspector.");
        }
    }

    /// <summary>
    /// Call this method from an external script (such as a TV system, pressure plate, or trigger zone) 
    /// to activate the trap.
    /// </summary>
    public void TriggerTrapRemotely()
    {
        if (!isTrapActive)
        {
            DisappearTarget();
        }
    }

    private void DisappearTarget()
    {
        if (targetObject == null) return;

        isTrapActive = true;

        if (destroyInsteadOfDeactivate)
        {
            Destroy(targetObject);
        }
        else
        {
            targetObject.SetActive(false);
        }
    }
}