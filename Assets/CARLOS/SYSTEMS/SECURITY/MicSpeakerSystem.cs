using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MicSpeakerSystem : MonoBehaviour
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
    [SerializeField] private string micActionName = "BroadcastMic";

    [Header("Debug")]
    [SerializeField] private bool playerIsInside = false;
    [SerializeField] private bool isBroadcasting = false;

    private InputAction micAction;

    void Update()
    {
        if (!playerIsInside || MicManager.Instance == null) return;

        bool inputPressed = false;
        bool inputReleased = false;

        if (micAction != null)
        {
            inputPressed = micAction.WasPressedThisFrame();
            inputReleased = micAction.WasReleasedThisFrame();
        }
        else if (Keyboard.current != null)
        {
            inputPressed = Keyboard.current.oKey.wasPressedThisFrame;
            inputReleased = Keyboard.current.oKey.wasReleasedThisFrame;
        }

        if (inputPressed && !isBroadcasting)
        {
            StartBroadcasting();
        }
        else if (inputReleased && isBroadcasting)
        {
            StopBroadcasting();
        }
    }

    void StartBroadcasting()
    {
        isBroadcasting = true;
        Debug.Log("Broadcasting LIVE.");
        OnBroadcastStarted?.Invoke();

        // Assign the Global Clip from the Manager to the speakers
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

    IEnumerator DelayedPlayback()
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

    void StopBroadcasting()
    {
        isBroadcasting = false;
        Debug.Log("Broadcast Stopped.");
        OnBroadcastStopped?.Invoke();

        // Just stop the speakers, DO NOT stop the global mic!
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
            PlayerInput playerInput = collision.GetComponent<PlayerInput>() ?? collision.GetComponentInParent<PlayerInput>();
            if (playerInput != null) micAction = playerInput.actions.FindAction(micActionName);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            if (isBroadcasting) StopBroadcasting();
            playerIsInside = false;
            micAction = null;
        }
    }
}