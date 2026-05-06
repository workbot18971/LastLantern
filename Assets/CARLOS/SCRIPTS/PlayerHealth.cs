using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using Unity.Cinemachine;

[RequireComponent(typeof(NetworkObject))]
public class PlayerHealth : NetworkBehaviour
{
    [Header("Settings")]
    public int maxHealth = 100;
    [SerializeField] private float reloadDelay = 20.0f;

    // NetworkVariable syncs health to all clients automatically.
    // Only the server can write to it (default permission).
    private NetworkVariable<int> currentHealth = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private CinemachineImpulseSource impulseSource;
    private bool isDead = false;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            // Only the server sets the initial health value
            currentHealth.Value = maxHealth;
        }

        // All clients (including host) subscribe to health changes for UI updates
        currentHealth.OnValueChanged += OnHealthChanged;
    }

    public override void OnNetworkDespawn()
    {
        currentHealth.OnValueChanged -= OnHealthChanged;
    }

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    // Hook for UI — called on every client when health changes.
    // Wire up your health bar here.
    private void OnHealthChanged(int previous, int next)
    {
        Debug.Log($"Health changed: {previous} -> {next}");
        // e.g. healthBarUI.SetValue(next, maxHealth);
    }

    // ServerRpc: any client can call this, but it runs on the server.
    // RequireOwnership = false lets enemies or traps deal damage too.
    [Rpc(SendTo.Server)]
    public void TakeDamageRpc(int damage)
    {
        if (isDead) return;

        currentHealth.Value -= damage;

        if (currentHealth.Value <= 0)
        {
            DieClientRpc(); // Tell all clients to run death effects
        }
    }

    // Kept as a public wrapper so existing code (e.g. enemy scripts) can call it
    // without needing to know about RPCs directly.
    public void TakeDamage(int damage)
    {
        TakeDamageRpc(damage);
    }

    // ClientRpc: runs on every client simultaneously.
    // Used to trigger visual/audio effects that everyone should see.
    [ClientRpc]
    private void DieClientRpc()
    {
        if (isDead) return;
        isDead = true;

        if (LevelManager.instance != null)
            LevelManager.instance.OnPlayerDeath();

        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX("DEATH");

        if (impulseSource != null)
            impulseSource.GenerateImpulse();

        anim.SetTrigger("Die");

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;

        GetComponent<PlayerController>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        Invoke(nameof(FinishDeath), 1.0f);

        // Only the server/host actually reloads the scene for everyone
        if (IsServer)
            Invoke(nameof(RestartLevel), reloadDelay);
    }

    private void FinishDeath()
    {
        spriteRenderer.enabled = false;
    }

    private void RestartLevel()
    {
        // NGO's NetworkManager handles propagating the scene load to all clients
        NetworkManager.Singleton.SceneManager.LoadScene(
            SceneManager.GetActiveScene().name,
            LoadSceneMode.Single
        );
    }
}