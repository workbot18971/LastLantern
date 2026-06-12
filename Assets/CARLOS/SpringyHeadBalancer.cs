using UnityEngine;

public class SpringyHeadBalancer : MonoBehaviour
{
    [Header("Setup")]
    [Tooltip("Drag the HeadAnchor object here.")]
    public Rigidbody2D headAnchor;
    [Tooltip("Drag the BalanceCube prefab here.")]
    public GameObject cubePrefab;

    [Header("Tower Settings")]
    public int totalCubes = 4;
    public float cubeSpacing = 1.0f;

    [Header("Spring Mechanics")]
    [Tooltip("How hard each cube tries to stand straight relative to the cube below it.")]
    public float springForce = 200f;
    [Tooltip("Crucial: Slows down the wobble so the tower doesn't vibrate out of control and explode.")]
    public float damping = 15f;
    [Tooltip("If ANY individual joint bends further than this angle, the whole tower breaks.")]
    public float breakAngle = 55f;

    // Internal tracking
    private GameObject[] activeCubes;
    private HingeJoint2D[] joints;
    private bool isBroken = false;

    void Start()
    {
        BuildWobblyTower();
    }

    void BuildWobblyTower()
    {
        activeCubes = new GameObject[totalCubes];
        joints = new HingeJoint2D[totalCubes];

        // Start spawning slightly above the head
        Vector2 spawnPos = new Vector2(headAnchor.position.x, headAnchor.position.y + 0.5f);
        Rigidbody2D previousRb = headAnchor;

        for (int i = 0; i < totalCubes; i++)
        {
            GameObject newCube = Instantiate(cubePrefab, spawnPos, Quaternion.identity);
            activeCubes[i] = newCube;
            Rigidbody2D currentRb = newCube.GetComponent<Rigidbody2D>();

            // Add a Hinge connecting to the piece directly below it
            HingeJoint2D hinge = newCube.AddComponent<HingeJoint2D>();
            hinge.connectedBody = previousRb;

            // The anchor on THIS cube is exactly at its bottom center
            hinge.anchor = new Vector2(0, -0.5f);

            // The connected anchor on the PREVIOUS object is its top center 
            // (Unless it's the player's head anchor, then we just use the center)
            if (i == 0)
            {
                hinge.connectedAnchor = Vector2.zero;
            }
            else
            {
                hinge.connectedAnchor = new Vector2(0, 0.5f);
            }

            joints[i] = hinge;

            // Move up for the next cube
            spawnPos.y += cubeSpacing;
            previousRb = currentRb;
        }
    }

    void FixedUpdate()
    {
        if (isBroken) return;

        // Loop through every single cube to apply our custom "Spring" logic
        for (int i = 0; i < totalCubes; i++)
        {
            if (joints[i] == null) continue;

            Rigidbody2D rb = activeCubes[i].GetComponent<Rigidbody2D>();
            Rigidbody2D connectedRb = joints[i].connectedBody;

            // Calculate how far this specific cube is leaning relative to the one below it
            float angleDifference = Mathf.DeltaAngle(connectedRb.rotation, rb.rotation);

            // If any single joint bends too far, shatter everything
            if (Mathf.Abs(angleDifference) > breakAngle)
            {
                ShatterTower();
                return;
            }

            // Apply custom torque to push it back to a 0-degree angle
            float torque = -angleDifference * springForce * Time.fixedDeltaTime;

            // Apply damping (friction) to the swing so it naturally settles instead of wobbling to infinity
            torque -= rb.angularVelocity * damping * Time.fixedDeltaTime;

            rb.AddTorque(torque);
        }
    }

    void ShatterTower()
    {
        isBroken = true;
        Debug.Log("Tower Snapped!");

        // Destroy all joints so the cubes scatter independently
        foreach (HingeJoint2D joint in joints)
        {
            if (joint != null)
            {
                Destroy(joint);
            }
        }
    }
}