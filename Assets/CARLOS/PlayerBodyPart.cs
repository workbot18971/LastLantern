using UnityEngine;

public class PlayerBodyPart : MonoBehaviour
{
    [Tooltip("If checked, this part of the player can take damage from traps.")]
    [SerializeField] private bool isVulnerable = true;

    public bool IsVulnerable => isVulnerable;
}