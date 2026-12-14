
using UnityEngine;

public class BoatWakeController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaterRippleManager rippleManager;
    [SerializeField] private WaterSurfaceHeightProvider waterHeightProvider;

    [Header("Wake Settings")]
    [SerializeField] private float wakeSpacing = 1f;
    [SerializeField] private float movementThreshold = 0.5f;

    private Rigidbody boatRigidbody;

    private Vector3 lastWakePointPosition;
    private float distanceSinceLastWake;

    private void Awake()
    {
        boatRigidbody = GetComponentInParent<Rigidbody>();

        lastWakePointPosition = transform.position;
    }


    private void FixedUpdate()
    {
        if (boatRigidbody == null ||
            rippleManager == null ||
            waterHeightProvider == null)
            return;

        float boatSpeed = boatRigidbody.linearVelocity.magnitude;

        if (boatSpeed < movementThreshold)
        {
            lastWakePointPosition = transform.position;
            return;
        }

        Vector3 currentPosition = transform.position;

        Vector3 movement = currentPosition - lastWakePointPosition;
        movement.y = 0f;

        distanceSinceLastWake += movement.magnitude;

        lastWakePointPosition = currentPosition;

        if (distanceSinceLastWake < wakeSpacing)
            return;

        CreateWake();

        distanceSinceLastWake -= wakeSpacing;
    }


    private void CreateWake()
    {
        Vector3 wakePosition = transform.position;

        wakePosition.y = waterHeightProvider.GetWaveHeight(
            wakePosition,
            Time.time
        );

        rippleManager.TriggerRipple(wakePosition);
    }
}
