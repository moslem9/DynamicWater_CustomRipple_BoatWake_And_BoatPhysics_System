using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class WaterBuoyancy : MonoBehaviour
{
    [Header("Floaters")]
    [SerializeField] private Transform[] floaters;

    [Header("Water Reference")]
    [SerializeField] private WaterSurfaceHeightProvider waterHeightProvider;

    [Header("Buoyancy Settings")]
    [SerializeField] private float floatingPower = 35f;
    [SerializeField] private float buoyancyDamping = 5f;
    [SerializeField] private float maxSubmersionDepth = 0.5f;
    [SerializeField] private float maxBuoyancyForce = 25f;

    [Header("Underwater Settings")]
    [SerializeField] private float underWaterDrag = 3f;
    [SerializeField] private float underWaterAngularDrag = 1f;

    [Header("Air Settings")]
    [SerializeField] private float airDrag = 0f;
    [SerializeField] private float airAngularDrag = 0.05f;

    private Rigidbody rb;
    private bool underWater;
    private int floatersUnderWater;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        SwitchState(false);
    }

    private void FixedUpdate()
    {
        if (waterHeightProvider == null || floaters == null)
            return;

        floatersUnderWater = 0;

        for (int i = 0; i < floaters.Length; i++)
        {
            if (floaters[i] == null)
                continue;

            Vector3 floaterPosition = floaters[i].position;

            float waterY = waterHeightProvider.GetWaveHeight(
                floaterPosition,
                Time.time
            );

            float depth = waterY - floaterPosition.y;

            if (depth <= 0f)
                continue;

            floatersUnderWater++;

            float clampedDepth = Mathf.Min(
                depth,
                maxSubmersionDepth
            );

            float verticalVelocity =
                rb.GetPointVelocity(floaterPosition).y;

            float springForce = floatingPower * clampedDepth;

            float dampingForce =
                buoyancyDamping * verticalVelocity;

            float finalForce = springForce - dampingForce;

            finalForce = Mathf.Clamp(
                finalForce,
                0f,
                maxBuoyancyForce
            );

            rb.AddForceAtPosition(
                Vector3.up * finalForce,
                floaterPosition,
                ForceMode.Force
            );
        }

        bool isUnderWater = floatersUnderWater > 0;

        if (underWater != isUnderWater)
        {
            underWater = isUnderWater;
            SwitchState(underWater);
        }
    }

    private void SwitchState(bool isUnderWater)
    {
        if (isUnderWater)
        {
            rb.linearDamping = underWaterDrag;
            rb.angularDamping = underWaterAngularDrag;
        }
        else
        {
            rb.linearDamping = airDrag;
            rb.angularDamping = airAngularDrag;
        }
    }
}

