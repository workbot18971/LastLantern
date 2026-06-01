using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using Unity.Cinemachine;   // Cinemachine 3.x

/// <summary>
/// A trigger zone with an ominous flickering light. On activation, all targeted Light2Ds
/// strobe dramatically then fade to pitch black. While dark, any player inside the trigger
/// is silently swapped for a replacement prefab. Then lights restore with sound.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class LightFlickerTrap : MonoBehaviour
{
    // -----------------------------------------------------------------------
    //  INSPECTOR
    // -----------------------------------------------------------------------

    [Header("Source Light - Flickers on Start")]
    [SerializeField] private Light2D sourceLight;
    [SerializeField] private float flickerMinInterval = 0.05f;
    [SerializeField] private float flickerMaxInterval = 0.25f;
    [SerializeField] private float flickerMinIntensity = 0f;
    [SerializeField] private float flickerMaxIntensity = 1f;

    [Header("Activation Sequence")]
    [SerializeField] private float dramaticFlickerDuration = 0.8f;
    [SerializeField] private float blackoutFadeDuration = 0.3f;

    [Header("Blackout Hold & Restore")]
    [SerializeField] private float blackoutHoldDuration = 3f;
    [SerializeField] private float restoreFadeDuration = 1.5f;
    [SerializeField] private bool flickerOnRestore = true;

    [Header("Blackout Scope")]
    [SerializeField] private bool blackoutEntireScene = true;

    [Header("Player Swap")]
    [SerializeField] private GameObject replacementPrefab;
    [SerializeField] private bool requirePlayerStillInside = false;

    [Tooltip("This GameObject is deactivated when the trap fires AND a player is caught inside it.")]
    [SerializeField] private GameObject deactivateOnCaught;

    [Tooltip("This GameObject is deactivated when the trap fires but NO player is caught inside it.")]
    [SerializeField] private GameObject deactivateOnMissed;

    [Header("Spawn Offset (Prevents Floor Clipping)")]
    [SerializeField] private Vector2 spawnOffset = new Vector2(0, 0.25f);

    [Header("Camera Targeting")]
    [Tooltip("Name of the child transform inside the replacement prefab that the camera should follow.")]
    [SerializeField] private string cameraTargetChildName = "CameraTarget";

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip lightsOutClip;
    [SerializeField] private AudioClip lightsOnClip;

    // -----------------------------------------------------------------------
    //  PRIVATE STATE
    // -----------------------------------------------------------------------

    private bool isTrapActive = false;
    private readonly List<Collider2D> playersInTrigger = new();
    private List<Collider2D> playersSnapshotAtActivation = new();

    private List<Light2D> cachedSceneLights;
    private Dictionary<Light2D, float> savedIntensities;
    private Coroutine flickerCoroutine;
    private BoxCollider2D boxCollider;

    // -----------------------------------------------------------------------
    //  UNITY LIFECYCLE
    // -----------------------------------------------------------------------

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = true;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            Debug.LogWarning($"[LightFlickerTrap] '{name}': No AudioSource found - sounds won't play.");
    }

    private void Start()
    {
        cachedSceneLights = new List<Light2D>(FindObjectsByType<Light2D>(FindObjectsInactive.Exclude));

        if (sourceLight != null)
            flickerCoroutine = StartCoroutine(FlickerRoutine());
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            CheckPlayerInteraction();
    }

    // -----------------------------------------------------------------------
    //  IDLE FLICKER
    // -----------------------------------------------------------------------

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            sourceLight.intensity = Random.Range(flickerMinIntensity, flickerMaxIntensity);
            yield return new WaitForSeconds(Random.Range(flickerMinInterval, flickerMaxInterval));
        }
    }

    // -----------------------------------------------------------------------
    //  ACTIVATION
    // -----------------------------------------------------------------------

    private void CheckPlayerInteraction()
    {
        if (!isTrapActive && playersInTrigger.Count > 0)
            ActivateTrap();
    }

    public void TriggerTrapRemotely()
    {
        if (!isTrapActive)
            ActivateTrap();
    }

    private void ActivateTrap()
    {
        isTrapActive = true;

        playersSnapshotAtActivation = new List<Collider2D>(playersInTrigger);

        if (flickerCoroutine != null)
            StopCoroutine(flickerCoroutine);

        StartCoroutine(FullSequence());
    }

    // -----------------------------------------------------------------------
    //  FULL SEQUENCE
    // -----------------------------------------------------------------------

    private IEnumerator FullSequence()
    {
        List<Light2D> targets = GetTargetLights();

        savedIntensities = new Dictionary<Light2D, float>(targets.Count);
        foreach (Light2D l in targets)
            if (l != null) savedIntensities[l] = l.intensity;

        PlaySound(lightsOutClip);
        yield return StartCoroutine(DramaticFlickerRoutine());

        yield return StartCoroutine(FadeLights(targets, true, blackoutFadeDuration));

        bool caught = SwapPlayers();

        // Deactivate the appropriate object depending on whether a player was caught.
        if (caught)
        {
            if (deactivateOnCaught != null) deactivateOnCaught.SetActive(false);
        }
        else
        {
            if (deactivateOnMissed != null) deactivateOnMissed.SetActive(false);
        }

        yield return new WaitForSeconds(blackoutHoldDuration);

        PlaySound(lightsOnClip);

        if (flickerOnRestore)
            yield return StartCoroutine(FlickerRestoreRoutine(targets));
        else
            yield return StartCoroutine(FadeLights(targets, false, restoreFadeDuration));

        // Trap is permanently spent after one use.
    }

    // -----------------------------------------------------------------------
    //  PLAYER SWAP
    // -----------------------------------------------------------------------

    // Returns true if at least one player was successfully swapped.
    private bool SwapPlayers()
    {
        if (replacementPrefab == null)
            return false;

        bool anyCaught = false;

        List<Collider2D> candidates = requirePlayerStillInside
            ? new List<Collider2D>(playersInTrigger)
            : playersSnapshotAtActivation;

        foreach (Collider2D col in candidates)
        {
            if (col == null) continue;

            Transform root = col.attachedRigidbody != null
                ? col.attachedRigidbody.transform
                : col.transform.root;

            // Disable the old PlayerInput BEFORE spawning the replacement.
            // The Input System pairs devices greedily — if the old PlayerInput still
            // holds the keyboard/gamepad when the new one spawns, it throws:
            // "Cannot find matching control scheme — all control schemes already paired."
            // Disabling it releases the device immediately so the new player can claim it.
            PlayerInput oldInput = root.GetComponentInChildren<PlayerInput>();
            if (oldInput != null)
                oldInput.enabled = false;

            // Spawn slightly above ground to prevent floor-clipping on arrival.
            Vector3 spawnPos = root.position + (Vector3)spawnOffset;
            GameObject spawned = Instantiate(replacementPrefab, spawnPos, root.rotation);

            // Resolve the camera follow target — prefer a named child if one exists.
            Transform newTarget = spawned.transform;
            Transform child = spawned.transform.Find(cameraTargetChildName);
            if (child != null)
                newTarget = child;

            // Retarget Cinemachine before destroying the old player so there
            // is never a frame where the camera's Follow reference is null.
            RetargetCinemachine(root, newTarget);

            Destroy(root.gameObject);
            anyCaught = true;
        }

        playersSnapshotAtActivation.Clear();
        return anyCaught;
    }

    // -----------------------------------------------------------------------
    //  CINEMACHINE RETARGETING (Cinemachine 3.x)
    // -----------------------------------------------------------------------

    private void RetargetCinemachine(Transform oldTarget, Transform newTarget)
    {
        CinemachineCamera[] cams = FindObjectsByType<CinemachineCamera>(FindObjectsInactive.Include);

        foreach (CinemachineCamera cam in cams)
        {
            if (cam.Follow == oldTarget) cam.Follow = newTarget;
            if (cam.LookAt == oldTarget) cam.LookAt = newTarget;
        }
    }

    // -----------------------------------------------------------------------
    //  COROUTINES
    // -----------------------------------------------------------------------

    private IEnumerator DramaticFlickerRoutine()
    {
        float elapsed = 0f;

        while (elapsed < dramaticFlickerDuration)
        {
            if (sourceLight != null)
                sourceLight.intensity = (Random.value > 0.4f) ? flickerMaxIntensity : 0f;

            float step = Random.Range(0.03f, 0.08f);
            elapsed += step;
            yield return new WaitForSeconds(step);
        }
    }

    private IEnumerator FadeLights(List<Light2D> targets, bool toBlack, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            foreach (Light2D l in targets)
                if (l != null && savedIntensities.TryGetValue(l, out float original))
                    l.intensity = Mathf.Lerp(toBlack ? original : 0f, toBlack ? 0f : original, t);

            yield return null;
        }

        foreach (Light2D l in targets)
            if (l != null && savedIntensities.TryGetValue(l, out float original))
                l.intensity = toBlack ? 0f : original;
    }

    private IEnumerator FlickerRestoreRoutine(List<Light2D> targets)
    {
        float elapsed = 0f;

        while (elapsed < restoreFadeDuration)
        {
            bool isOn = Random.value < (elapsed / restoreFadeDuration);

            foreach (Light2D l in targets)
                if (l != null && savedIntensities.TryGetValue(l, out float original))
                    l.intensity = isOn ? original * Random.Range(0.6f, 1f) : 0f;

            float step = Random.Range(0.03f, 0.1f);
            elapsed += step;
            yield return new WaitForSeconds(step);
        }

        foreach (Light2D l in targets)
            if (l != null && savedIntensities.TryGetValue(l, out float original))
                l.intensity = original;
    }

    // -----------------------------------------------------------------------
    //  HELPERS
    // -----------------------------------------------------------------------

    private List<Light2D> GetTargetLights()
    {
        if (blackoutEntireScene)
            return new List<Light2D>(cachedSceneLights);

        List<Light2D> result = new();
        Bounds bounds = boxCollider.bounds;

        foreach (Light2D l in cachedSceneLights)
            if (l != null && bounds.Contains(l.transform.position))
                result.Add(l);

        return result;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    // -----------------------------------------------------------------------
    //  TRIGGER ZONE
    // -----------------------------------------------------------------------

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !playersInTrigger.Contains(collision))
            playersInTrigger.Add(collision);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            playersInTrigger.Remove(collision);
    }
}