using UnityEngine;
using UnityEngine.InputSystem;

public class SimpleCarDrive : MonoBehaviour
{
    [Header("Hinge Joints")]
    public HingeJoint2D backWheel;
    public HingeJoint2D frontWheel;

    [Header("Motor Settings")]
    public float speed = 1500f;
    public float torque = 1000f;

    private InputAction moveAction;
    private float moveInput;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Player/Move");
        if (moveAction != null) moveAction.Enable();
    }

    void Update()
    {
        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>().x;
        }
    }

    void FixedUpdate()
    {
        ApplyMotor(backWheel);
        ApplyMotor(frontWheel);
    }

    private void ApplyMotor(HingeJoint2D wheel)
    {
        if (wheel == null) return;

        if (Mathf.Abs(moveInput) > 0.1f)
        {
            wheel.useMotor = true;
            JointMotor2D motor = wheel.motor;

            // Using moveInput directly maintains direction
            motor.motorSpeed = moveInput * -speed;
            motor.maxMotorTorque = torque;
            wheel.motor = motor;
        }
        else
        {
            wheel.useMotor = false;
        }
    }
}