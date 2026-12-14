
using UnityEngine;
using UnityEngine.InputSystem;

public class BoatChaseCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform cameraTransform;

    [Header("Follow Settings")]
    [SerializeField] private float followHeight = 2f;
    [SerializeField] private float followSmoothTime = 0.2f;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationSmoothTime = 0.3f;
    [SerializeField] private float initialPitch = 20f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 65f;

    [Header("Camera Distance")]
    [SerializeField] private float distance = 8f;

    [Header("Input Sensitivity")]
    [SerializeField] private float mouseSensitivity = 2f;

    private InputActionAsset inputActions;
    private InputAction cameraLookAction;

    private Vector3 followVelocity;

    private float currentYaw;
    private float yawVelocity;
    private float pitch;

    private void Awake()
    {
        if (cameraTransform == null)
        {
            Camera childCamera = GetComponentInChildren<Camera>();

            if (childCamera != null)
                cameraTransform = childCamera.transform;
        }

        inputActions = Resources.Load<InputActionAsset>(
            "BoatInputActions"
        );

        if (inputActions == null)
            return;

        cameraLookAction =
            inputActions.FindAction("Boat/CameraLook");

        pitch = initialPitch;

        if (target != null)
            currentYaw = target.eulerAngles.y;
    }

    private void OnEnable()
    {
        cameraLookAction?.Enable();
    }

    private void OnDisable()
    {
        cameraLookAction?.Disable();
    }

    private void Update()
    {
        if (cameraLookAction == null)
            return;

        Vector2 mouseLook = cameraLookAction.ReadValue<Vector2>();

        mouseLook = Vector2.ClampMagnitude(mouseLook, 1f);
        pitch -= mouseLook.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void LateUpdate()
    {
        if (target == null || cameraTransform == null)
            return;

        Vector3 targetPosition =
            target.position + Vector3.up * followHeight;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref followVelocity,
            followSmoothTime
        );

        currentYaw = Mathf.SmoothDampAngle(
            currentYaw,
            target.eulerAngles.y,
            ref yawVelocity,
            rotationSmoothTime
        );

        transform.rotation = Quaternion.Euler(
            pitch,
            currentYaw,
            0f
        );

        cameraTransform.localPosition =
            new Vector3(0f, 0f, -distance);

        cameraTransform.localRotation =
            Quaternion.identity;
    }
}
