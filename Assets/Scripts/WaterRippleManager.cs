
using UnityEngine;
using UnityEngine.InputSystem;

public class WaterRippleManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer waterRenderer;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private WaterSurfaceHeightProvider waterHeightProvider;

    private const int RippleSlotCount = 10;

    private static readonly int[] RippleDataIDs =
    {
        Shader.PropertyToID("_RippleData0"),
        Shader.PropertyToID("_RippleData1"),
        Shader.PropertyToID("_RippleData2"),
        Shader.PropertyToID("_RippleData3"),
        Shader.PropertyToID("_RippleData4"),
        Shader.PropertyToID("_RippleData5"),
        Shader.PropertyToID("_RippleData6"),
        Shader.PropertyToID("_RippleData7"),
        Shader.PropertyToID("_RippleData8"),
        Shader.PropertyToID("_RippleData9")
    };

    private MaterialPropertyBlock propertyBlock;

    private readonly Vector4[] rippleData =
        new Vector4[RippleSlotCount];

    private int nextRippleSlot;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();

        waterRenderer.GetPropertyBlock(propertyBlock);

        for (int i = 0; i < RippleSlotCount; i++)
        {
            rippleData[i] = new Vector4(0f, 0f, 0f, -1f);

            propertyBlock.SetVector(
                RippleDataIDs[i],
                rippleData[i]
            );
        }

        waterRenderer.SetPropertyBlock(propertyBlock);
    }

    private void Update()
    {
        if (Mouse.current == null || playerCamera == null)
            return;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Ray ray = playerCamera.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector3 ripplePosition = hit.point;

            ripplePosition.y = waterHeightProvider.GetWaveHeight(
                ripplePosition,
                Time.time
            );

            TriggerRipple(ripplePosition);
        }
    }

    public void TriggerRipple(Vector3 worldPosition)
    {
        Vector4 newRippleData = new Vector4(
            worldPosition.x,
            worldPosition.y,
            worldPosition.z,
            Time.time
        );

        rippleData[nextRippleSlot] = newRippleData;

        waterRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetVector(
            RippleDataIDs[nextRippleSlot],
            newRippleData
        );

        waterRenderer.SetPropertyBlock(propertyBlock);

        nextRippleSlot++;

        if (nextRippleSlot >= RippleSlotCount)
            nextRippleSlot = 0;
    }

    public Vector4 GetRippleData(int index)
    {
        if (index < 0 || index >= RippleSlotCount)
            return new Vector4(0f, 0f, 0f, -1f);

        return rippleData[index];
    }
}
