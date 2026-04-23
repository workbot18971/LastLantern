using UnityEngine;

public class TrapTrigger : MonoBehaviour
{
    private TimedTrap parentTrap;

    void Start()
    {
        parentTrap = GetComponentInParent<TimedTrap>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            parentTrap.PlayerEnteredPlatform();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            parentTrap.PlayerLeftPlatform();
        }
    }
}