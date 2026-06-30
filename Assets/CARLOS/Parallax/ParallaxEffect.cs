using UnityEngine;
using System.Collections.Generic;

public class ParallaxEffect : MonoBehaviour
{
    [System.Serializable]
    public class ParallaxLayer
    {
        public Transform layerTransform;
        public float multiplier;
        [HideInInspector] public Vector3 startPosition;
    }

    [SerializeField] private List<ParallaxLayer> layers;

    // You can also assign the camera manually in the inspector if Camera.main is unreliable
    [SerializeField] private Transform cameraTransform;
    private Vector3 cameraStartPosition;

    void Start()
    {
        // If not assigned in the inspector, try to find the Main Camera
        if (cameraTransform == null)
        {
            if (Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
            else
            {
                Debug.LogError("ParallaxEffect: No Camera found! Please tag your main camera as 'MainCamera' or assign it in the inspector.", this);
                enabled = false; // Disable script to prevent further errors
                return;
            }
        }

        cameraStartPosition = cameraTransform.position;

        if (layers == null) return;

        // Store the starting position of each layer inside our class
        foreach (var layer in layers)
        {
            if (layer != null && layer.layerTransform != null)
            {
                layer.startPosition = layer.layerTransform.position;
            }
        }
    }

    void LateUpdate()
    {
        if (cameraTransform == null || layers == null) return;

        // Calculate the distance the camera has traveled from its start
        Vector3 deltaMovement = cameraTransform.position - cameraStartPosition;

        foreach (var layer in layers)
        {
            // Added "layer != null" check to prevent errors from empty elements in the list
            if (layer != null && layer.layerTransform != null)
            {
                Vector3 parallaxOffset = new Vector3(
                    deltaMovement.x * layer.multiplier,
                    deltaMovement.y * layer.multiplier,
                    0
                );

                layer.layerTransform.position = layer.startPosition + parallaxOffset;
            }
        }
    }
}