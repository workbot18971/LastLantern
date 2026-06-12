using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(CircleCollider2D))]
public class SpinningWheelTrapController : MonoBehaviour
{
    [Header("Wheel Settings")]
    [SerializeField] private Transform wheelTransform;
    [SerializeField] private float minSpinSpeed = 400f;
    [SerializeField] private float maxSpinSpeed = 800f;
    [SerializeField] private float friction = 150f;

    [Header("Alignment Settings")]
    [Tooltip("Adjust this to rotate the red slice lines so they match your sprite's visual segments.")]
    [SerializeField] private float wheelRotationOffset = 0f;
    [Tooltip("Adjust this to move the green win-pointer to the correct spot on your UI.")]
    [SerializeField] private float pointerOffsetAngle = 0f;

    [Header("Wheel Options")]
    [SerializeField] private string[] wheelOptions = new string[6] { "Option 1", "Option 2", "Option 3", "Option 4", "Option 5", "Option 6" };

    [Header("Gizmo Debug Visuals")]
    [SerializeField] private float gizmoRadius = 2.5f;

    private float currentSpeed = 0f;
    private bool isSpinning = false;
    private List<Collider2D> playersInTrigger = new List<Collider2D>();

    private void Awake()
    {
        GetComponent<CircleCollider2D>().isTrigger = true;
        if (wheelTransform == null) wheelTransform = transform;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            CheckPlayerInteraction();
        }

        if (isSpinning)
        {
            wheelTransform.Rotate(Vector3.forward * currentSpeed * Time.deltaTime);
            currentSpeed -= friction * Time.deltaTime;

            if (currentSpeed <= 0)
            {
                currentSpeed = 0;
                isSpinning = false;
                OnSpinComplete();
            }
        }
    }

    private void CheckPlayerInteraction()
    {
        if (playersInTrigger.Count > 0 && !isSpinning) StartSpin();
    }

    public void TriggerTrapRemotely()
    {
        if (!isSpinning) StartSpin();
    }

    private void StartSpin()
    {
        if (isSpinning) return;
        isSpinning = true;
        currentSpeed = Random.Range(minSpinSpeed, maxSpinSpeed);
    }

    private void OnSpinComplete()
    {
        float degreesPerSlice = 360f / wheelOptions.Length;
        float currentZ = wheelTransform.eulerAngles.z;

        // Same direction convention the gizmo uses for the pointer
        float pointerAngle = NormalizeAngle(-pointerOffsetAngle);

        int winningIndex = 0;
        float smallestDiff = float.MaxValue;

        for (int i = 0; i < wheelOptions.Length; i++)
        {
            // Same formula the gizmo uses to place slice i, plus however far the wheel has spun
            float sliceCenterAngle = -(i * degreesPerSlice) + wheelRotationOffset;
            float currentSliceAngle = NormalizeAngle(sliceCenterAngle + currentZ);

            float diff = Mathf.Abs(Mathf.DeltaAngle(currentSliceAngle, pointerAngle));
            if (diff < smallestDiff)
            {
                smallestDiff = diff;
                winningIndex = i;
            }
        }

        string winningOption = wheelOptions[winningIndex];
        Debug.Log($"[SpinningWheelTrapController] Landed on: {winningOption} (Index: {winningIndex})");
    }

    private static float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle < 0f) angle += 360f;
        return angle;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !playersInTrigger.Contains(collision)) playersInTrigger.Add(collision);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) playersInTrigger.Remove(collision);
    }

    private void OnDrawGizmosSelected()
    {
        Transform targetTransform = wheelTransform != null ? wheelTransform : transform;
        Gizmos.color = Color.green;
        Vector3 pointerDir = Quaternion.Euler(0, 0, -pointerOffsetAngle) * Vector3.up;
        Gizmos.DrawLine(targetTransform.position, targetTransform.position + pointerDir * (gizmoRadius * 1.2f));

#if UNITY_EDITOR
        Handles.color = Color.green;
        Handles.Label(targetTransform.position + pointerDir * (gizmoRadius * 1.3f), "WIN POINTER");
#endif

        if (wheelOptions == null || wheelOptions.Length == 0) return;
        float degreesPerSlice = 360f / wheelOptions.Length;

        for (int i = 0; i < wheelOptions.Length; i++)
        {
            float sliceCenterAngle = -(i * degreesPerSlice) + wheelRotationOffset;
            float sliceBorderAngle = sliceCenterAngle - (degreesPerSlice / 2f);

            Vector3 borderDir = Quaternion.Euler(0, 0, sliceBorderAngle) * Vector3.up;
            Vector3 centerDir = Quaternion.Euler(0, 0, sliceCenterAngle) * Vector3.up;

            Gizmos.color = Color.red;
            Gizmos.DrawLine(targetTransform.position, targetTransform.position + borderDir * gizmoRadius);

#if UNITY_EDITOR
            GUIStyle style = new GUIStyle { alignment = TextAnchor.MiddleCenter };
            style.normal.textColor = Color.white;
            Handles.Label(targetTransform.position + centerDir * (gizmoRadius * 0.8f), wheelOptions[i], style);
#endif
        }
    }
}