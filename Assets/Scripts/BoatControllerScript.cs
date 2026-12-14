
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class BoatControllerScript : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;

    private InputAction moveAction;
    private InputAction steerAction;

    [Header("Movement")]
    [SerializeField] private float motorForce = 10f;
    [SerializeField] private float turnTorque = 5f;

    [Header("Center Of Mass")]
    [SerializeField] private Transform centerOfMassOffset;

    [Header("Physics")]
    [SerializeField] private float lateralDrag = 2f;
    [SerializeField] private float steeringReferenceSpeed = 5f;

    [Header("Wake")]
    public Transform boatWakePoint;

    private Rigidbody rb;

    private float verticalInput;
    private float horizontalInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (inputActions == null)
            inputActions = Resources.Load<InputActionAsset>(
                "BoatInputActions"
            );

        if (inputActions == null)
            return;

        moveAction = inputActions.FindAction("Boat/Move");
        steerAction = inputActions.FindAction("Boat/Steer");

        if (centerOfMassOffset != null)
        {
            rb.centerOfMass = transform.InverseTransformPoint(
                centerOfMassOffset.position
            );
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        steerAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        steerAction?.Disable();
    }

    private void Update()
    {
        if (moveAction == null || steerAction == null)
            return;

        verticalInput = moveAction.ReadValue<float>();
        horizontalInput = steerAction.ReadValue<float>();
    }

    private void FixedUpdate()
    {
        if (rb == null)
            return;

        // Forward / Reverse Movement
        Vector3 movementForce =
            transform.forward * verticalInput * motorForce;

        if (boatWakePoint != null)
        {
            rb.AddForceAtPosition(
                movementForce,
                boatWakePoint.position,
                ForceMode.Acceleration
            );
        }

        // Lateral Drag
        Vector3 localVelocity =
            transform.InverseTransformDirection(rb.linearVelocity);

        Vector3 lateralVelocity =
            transform.right * localVelocity.x;

        rb.AddForce(
            -lateralVelocity * lateralDrag,
            ForceMode.Acceleration
        );

        // Speed-Based Steering
        float forwardSpeed = Mathf.Abs(
            Vector3.Dot(rb.linearVelocity, transform.forward)
        );

        float steeringFactor = Mathf.Clamp01(
            forwardSpeed / steeringReferenceSpeed
        );

        Vector3 steeringTorque =
            Vector3.up * horizontalInput * turnTorque * steeringFactor;

        rb.AddTorque(
            steeringTorque,
            ForceMode.Force
        );
    }
}
