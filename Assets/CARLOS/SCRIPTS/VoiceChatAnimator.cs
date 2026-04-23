using UnityEngine;

public class VoiceChatAnimator : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string micName;
    [SerializeField] private float sensitivity = 100f;
    [SerializeField] private float threshold = 0.1f;
    [SerializeField] private string animatorParameter = "isTalking";

    [Header("Smoothness")]
    [Tooltip("How many seconds to keep talking after the sound stops.")]
    [SerializeField] private float talkingHangTime = 0.5f;

    [Header("Debug")]
    public float currentLoudness;
    private float hangTimeCounter;

    private AudioClip micClip;
    private Animator anim;
    private int sampleWindow = 128;

    void Start()
    {
        anim = GetComponent<Animator>();

        if (Microphone.devices.Length > 0)
        {
            if (string.IsNullOrEmpty(micName)) micName = Microphone.devices[0];
            micClip = Microphone.Start(micName, true, 20, AudioSettings.outputSampleRate);
        }
    }

    void Update()
    {
        currentLoudness = GetLoudnessFromMicrophone() * sensitivity;

        if (currentLoudness > threshold)
        {
            // If we are loud enough, reset the timer to the full hang time
            hangTimeCounter = talkingHangTime;
        }
        else
        {
            // If we are quiet, count down the timer
            hangTimeCounter -= Time.deltaTime;
        }

        if (anim != null)
        {
            // Play animation if the timer is still above zero
            anim.SetBool(animatorParameter, hangTimeCounter > 0);
        }
    }

    private float GetLoudnessFromMicrophone()
    {
        float[] waveData = new float[sampleWindow];
        int micPosition = Microphone.GetPosition(micName) - (sampleWindow + 1);

        if (micPosition < 0) return 0;

        micClip.GetData(waveData, micPosition);

        float totalLoudness = 0;
        for (int i = 0; i < sampleWindow; i++)
        {
            totalLoudness += Mathf.Abs(waveData[i]);
        }

        return totalLoudness / sampleWindow;
    }
}