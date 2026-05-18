using System; // Added for Action
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MicSpeakerSystem : MonoBehaviour
{
    // --- ACTIONS FOR VISUALS ---
    public static event Action OnBroadcastStarted;
    public static event Action OnBroadcastStopped;

    [Header("Speaker Setup")]
    [Tooltip("Drag all the AudioSource speakers placed across your map here.")]
    [SerializeField] private AudioSource[] broadcastSpeakers;

    [Header("Microphone Settings")]
    [Tooltip("Leave empty to use the system's default microphone.")]
    [SerializeField] private string specificMicName = null;
    [SerializeField] private int sampleRate = 44100;
    [SerializeField] private int maxRecordingTimeSeconds = 60;
    [Tooltip("A tiny delay (in seconds) before speakers start playing. Prevents audio crackling/stuttering.")]
    [SerializeField] private float playbackDelay = 0.15f;

    [Header("Input Settings")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string micActionName = "BroadcastMic";

    [Header("Live Diagnostics (Debug Only)")]
    [SerializeField] private bool playerIsInside = false;
    [SerializeField] private bool isBroadcasting = false;

    private InputAction micAction;
    private AudioClip micClip;

    void Start()
    {
        if (broadcastSpeakers.Length == 0)
        {
            Debug.LogWarning("MicSpeakerSystem: No speakers assigned in the inspector!", this);
        }
    }

    void Update()
    {
        if (!playerIsInside) return;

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
        Debug.Log("MicSpeakerSystem: Mic is LIVE. Broadcasting to speakers...");

        // Trigger visual swap event
        OnBroadcastStarted?.Invoke();

        micClip = Microphone.Start(specificMicName, true, maxRecordingTimeSeconds, sampleRate);

        foreach (AudioSource speaker in broadcastSpeakers)
        {
            if (speaker != null)
            {
                speaker.clip = micClip;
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
        Debug.Log("MicSpeakerSystem: Mic cut. Stopping broadcast.");

        // Trigger visual swap event back to idle
        OnBroadcastStopped?.Invoke();

        Microphone.End(specificMicName);

        foreach (AudioSource speaker in broadcastSpeakers)
        {
            if (speaker != null)
            {
                speaker.Stop();
                speaker.clip = null;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerIsInside = true;
            PlayerInput playerInput = collision.GetComponent<PlayerInput>() ?? collision.GetComponentInParent<PlayerInput>();

            if (playerInput != null)
            {
                micAction = playerInput.actions.FindAction(micActionName);
                if (micAction == null)
                {
                    Debug.LogWarning($"MicSpeakerSystem: Couldn't find action '{micActionName}'. Defaulting to hardcoded 'O' key.");
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            if (isBroadcasting)
            {
                StopBroadcasting();
            }
            playerIsInside = false;
            micAction = null;
        }
    }
}