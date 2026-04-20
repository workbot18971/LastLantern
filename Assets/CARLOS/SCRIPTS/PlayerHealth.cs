using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement; // Added for reloading the level

public class PlayerHealth : MonoBehaviour
{
    [Header("Settings")]
    public int maxHealth = 100;
    [SerializeField] private float reloadDelay = 20.0f;

    private int currentHealth;
    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer; // Reference to hide the player
    private bool isDead = false;
    private CinemachineImpulseSource impulseSource;

    private void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (LevelManager.instance != null)
        {
            LevelManager.instance.OnPlayerDeath();
        }

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX("DEATH");
        }

        // 1. Shake the screen
        if (impulseSource != null) impulseSource.GenerateImpulse();

        // 2. Play death animation
        anim.SetTrigger("Die");

        // 3. Freeze Physics
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        // 4. Disable logic and collision
        GetComponent<PlayerController>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        // 5. Use an "Invoke" to hide the player and reload the scene
        Invoke("FinishDeath", 1.0f); // Hide player after 1 second (animation time)
        Invoke("RestartLevel", reloadDelay); // Restart level after total delay
    }

    private void FinishDeath()
    {
        // This makes the player disappear without "Destroying" the object yet
        spriteRenderer.enabled = false;
    }

    private void RestartLevel()
    {
        // Reloads the current scene so you can try again!
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}