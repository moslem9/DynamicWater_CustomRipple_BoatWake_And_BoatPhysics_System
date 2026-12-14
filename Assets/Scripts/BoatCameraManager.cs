
using UnityEngine;
using UnityEngine.InputSystem;

public class BoatCameraManager : MonoBehaviour
{
    [Header("Camera Modes")]
    [SerializeField] private FreeOrbitBoatCamera freeOrbitCamera;
    [SerializeField] private BoatChaseCamera chaseCamera;

    private InputActionAsset inputActions;
    private InputAction switchCameraAction;

    private bool isChaseCamera = true;

    private void Awake()
    {
        inputActions = Resources.Load<InputActionAsset>(
            "BoatInputActions"
        );

        if (inputActions != null)
        {
            switchCameraAction =
                inputActions.FindAction("Boat/SwitchCamera");
        }
    }

    private void OnEnable()
    {
        if (switchCameraAction == null)
            return;

        switchCameraAction.performed += OnSwitchCamera;
        switchCameraAction.Enable();
    }

    private void OnDisable()
    {
        if (switchCameraAction == null)
            return;

        switchCameraAction.performed -= OnSwitchCamera;
        switchCameraAction.Disable();
    }

    private void Start()
    {
        SetCameraMode(true);
    }

    private void OnSwitchCamera(
        InputAction.CallbackContext context)
    {
        SetCameraMode(!isChaseCamera);
    }

    private void SetCameraMode(bool chaseMode)
    {
        isChaseCamera = chaseMode;

        if (chaseCamera != null)
            chaseCamera.enabled = chaseMode;

        if (freeOrbitCamera != null)
            freeOrbitCamera.enabled = !chaseMode;
    }
}
