
using UnityEngine;
using UnityEngine.InputSystem;

public class FreeOrbitBoatCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform cameraTransform;

    [Header("Follow Settings")]
    [SerializeField] private float followHeight = 2f;
    [SerializeField] private float followSmoothTime = 0.2f;

    [Header("Orbit Settings")]
    [SerializeField] private float distance = 8f;
    [SerializeField] private float minPitch = 25f;
    [SerializeField] private float maxPitch = 25f;
    [SerializeField] private float initialPitch = 25f;

    [Header("Input Sensitivity")]
    [SerializeField] private float mouseSensitivity = 2f;

    [Header("Rotation Smoothing")]
    [SerializeField] private float rotationSmoothTime = 0.15f;

    private InputActionAsset inputActions;
    private InputAction cameraLookAction;

    private Vector3 followVelocity;

    private float yaw;
    private float targetYaw;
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
        {
            yaw = Quaternion.LookRotation(
                target.forward
            ).eulerAngles.y + 180f;

            targetYaw = yaw;
        }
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

        Vector2 mouseLook =
            cameraLookAction.ReadValue<Vector2>();

        mouseLook = Vector2.ClampMagnitude(
            mouseLook,
            1f
        );

        targetYaw += mouseLook.x * mouseSensitivity;

        pitch -= mouseLook.y * mouseSensitivity;

        pitch = Mathf.Clamp(
            pitch,
            minPitch,
            maxPitch
        );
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

        yaw = Mathf.SmoothDampAngle(
            yaw,
            targetYaw,
            ref yawVelocity,
            rotationSmoothTime
        );

        transform.rotation = Quaternion.Euler(
            pitch,
            yaw,
            0f
        );

        cameraTransform.localPosition =
            new Vector3(0f, 0f, -distance);

        cameraTransform.localRotation =
            Quaternion.identity;
    }
}
