using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem; // Added back to reference the InputAction directly

public class MicSpeakerSystem : MonoBehaviour, IInteractable
{
    public static event Action OnBroadcastStarted;
    public static event Action OnBroadcastStopped;

    [Header("Speaker Setup")]
    [SerializeField] private AudioSource[] broadcastSpeakers;

    [Header("Broadcast Settings")]
    [Tooltip("A tiny delay before speakers start playing to prevent audio stuttering.")]
    [SerializeField] private float playbackDelay = 0.15f;

    [Header("Input Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string interactActionName = "Interact"; // Name of your interact action

    [Header("Debug")]
    [SerializeField] private bool playerIsInside = false;
    [SerializeField] private bool isBroadcasting = false;

    private InputAction interactAction;
    private Coroutine releaseDetectionCoroutine;

    public void Interact()
    {
        // Only start broadcasting if the player is inside and we aren't already broadcasting
        if (!playerIsInside || MicManager.Instance == null || isBroadcasting) return;

        StartBroadcasting();

        // Start monitoring for when the player releases the key
        if (releaseDetectionCoroutine != null) StopCoroutine(releaseDetectionCoroutine);
        releaseDetectionCoroutine = StartCoroutine(WaitForRelease());
    }

    private IEnumerator WaitForRelease()
    {
        // Wait as long as the interact button is held down
        while (interactAction != null && interactAction.IsPressed())
        {
            yield return null;
        }

        StopBroadcasting();
        releaseDetectionCoroutine = null;
    }

    private void StartBroadcasting()
    {
        isBroadcasting = true;
        Debug.Log("Broadcasting LIVE.");
        OnBroadcastStarted?.Invoke();

        AudioClip liveClip = MicManager.Instance.GlobalMicClip;

        foreach (AudioSource speaker in broadcastSpeakers)
        {
            if (speaker != null)
            {
                speaker.clip = liveClip;
                speaker.loop = true;
            }
        }

        StartCoroutine(DelayedPlayback());
    }

    private IEnumerator DelayedPlayback()
    {
        yield return new WaitForSeconds(playbackDelay);
        if (!isBroadcasting) yield break;

        foreach (AudioSource speaker in broadcastSpeakers)
        {
            if (speaker != null && !speaker.isPlaying)
            {
                speaker.Play();
            }
        }
    }

    private void StopBroadcasting()
    {
        isBroadcasting = false;
        Debug.Log("Broadcast Stopped.");
        OnBroadcastStopped?.Invoke();

        foreach (AudioSource speaker in broadcastSpeakers)
        {
            if (speaker != null)
            {
                speaker.Stop();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerIsInside = true;

            // Find the player's interact action so we can monitor its state
            PlayerInput playerInput = collision.GetComponent<PlayerInput>() ?? collision.GetComponentInParent<PlayerInput>();
            if (playerInput != null)
            {
                interactAction = playerInput.actions.FindAction(interactActionName);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            if (isBroadcasting) StopBroadcasting();

            if (releaseDetectionCoroutine != null)
            {
                StopCoroutine(releaseDetectionCoroutine);
                releaseDetectionCoroutine = null;
            }

            playerIsInside = false;
            interactAction = null;
        }
    }
}