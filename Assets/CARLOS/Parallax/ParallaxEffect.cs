using UnityEngine;
using System.Collections.Generic;

public class ParallaxEffect : MonoBehaviour
{
    [System.Serializable]
    public class ParallaxLayer
    {
        public Transform layerTransform;
        public float multiplier;
        // This stores the position so we can reference it later
        [HideInInspector] public Vector3 startPosition;
    }

    [SerializeField] private List<ParallaxLayer> layers;
    private Transform cameraTransform;
    private Vector3 cameraStartPosition;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        cameraStartPosition = cameraTransform.position;

        // Store the starting position of each layer inside our class
        foreach (var layer in layers)
        {
            if (layer.layerTransform != null)
            {
                layer.startPosition = layer.layerTransform.position;
            }
        }
    }

    void LateUpdate()
    {
        // Calculate the distance the camera has traveled from its start
        Vector3 deltaMovement = cameraTransform.position - cameraStartPosition;

        foreach (var layer in layers)
        {
            if (layer.layerTransform != null)
            {
                // We keep the startPosition exactly where it was in the editor
                // and just add the parallax offset to that base position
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