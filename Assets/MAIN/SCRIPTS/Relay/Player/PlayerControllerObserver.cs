using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;
using UnityEngine.Rendering.Universal;

public class PlayerControllerObserver : NetworkBehaviour
{
    // Assigned at runtime by NetworkManagerBootstrap_Multi
    private CinemachineCamera overviewCamera;

    public override void OnNetworkSpawn()
    {
        Debug.Log($"Observer OnNetworkSpawn: IsOwner={IsOwner}");
        if (!IsOwner) return;

        Debug.Log("Observer: setting up player 4");

        // Disable normal player controls — observer doesn't move
        PlayerController pc = GetComponent<PlayerController>();
        if (pc != null) pc.enabled = false;

        // Disable rigidbody so they don't fall
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.bodyType = RigidbodyType2D.Static;

        // Disable collider so others pass through
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Disable footsteps
        AudioSource footsteps = GetComponent<AudioSource>();
        if (footsteps != null) footsteps.enabled = false;

        // Turn on full global light for this client only
        GameObject lightObj = GameObject.Find("Global Light 2D"); // replace with your exact name
        if (lightObj != null)
        {
            Light2D globalLight = lightObj.GetComponent<Light2D>();
            if (globalLight != null)
                globalLight.intensity = 1f;
        }

        // Set up overview camera
        SetupOverviewCamera();

        // Set up observer UI
        SetupObserverUI();
    }

    private void SetupOverviewCamera()
    {
        CinemachineCamera[] allCams = FindObjectsByType<CinemachineCamera>(FindObjectsInactive.Include); //adding more cameras could cause this to be an issue, but unlikely to add more
        foreach (CinemachineCamera cam in allCams)
        {
            if (cam.name == "OverviewCamera")
            {
                cam.gameObject.SetActive(true);
                overviewCamera = cam;
            }
            else
            {
                cam.gameObject.SetActive(false);
            }
        }
    }

    private void SetupObserverUI()
    {
        // Placeholder — we'll build the player position UI here next
        Debug.Log("Observer UI setup — coming soon");
    }
}