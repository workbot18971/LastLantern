using UnityEngine;

public class LethalBall : MonoBehaviour
{
    [SerializeField] private int damageValue = 100;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the object we hit has the PlayerHealth component
        PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage(damageValue);
        }
    }
}