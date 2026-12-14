
using UnityEngine;

public class WaterSurfaceHeightProvider : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Material waterMaterial;
    [SerializeField] private WaterRippleManager rippleManager;

    [Header("Wave 1")]
    [SerializeField] private float waveFrequencyX1 = 1f;
    [SerializeField] private float waveFrequencyZ1 = 1f;
    [SerializeField] private float waveSpeed1 = 0.5f;

    [Header("Wave 2")]
    [SerializeField] private float waveFrequencyX2 = 2f;
    [SerializeField] private float waveFrequencyZ2 = 0.5f;
    [SerializeField] private float waveSpeed2 = 0.75f;

    [Header("Wave Settings")]
    [SerializeField] private float waveAmplitude = 0.3f;

    [Header("Noise Settings")]
    [SerializeField] private float noiseScale = 3f;
    [SerializeField] private float noiseAmplitude = 0.05f;

    [Header("Ripple Settings")]
    [SerializeField] private float rippleAmplitude = 0.15f;
    [SerializeField] private float rippleFrequency = 8f;
    [SerializeField] private float rippleSpeed = 2f;
    [SerializeField] private float rippleWidth = 0.4f;
    [SerializeField] private float rippleDecay = 0.3f;
    [SerializeField] private float rippleLifetime = 5f;



    private static readonly int WaveFrequencyXID =
    Shader.PropertyToID("_Wave_Frequency_X");

    private static readonly int WaveFrequencyZID =
        Shader.PropertyToID("_Wave_Frequency_Z");

    private static readonly int WaveFrequencyX2ID =
        Shader.PropertyToID("_Wave_Frequency_X2");

    private static readonly int WaveFrequencyZ2ID =
        Shader.PropertyToID("_Wave_Frequency_Z2");

    private static readonly int WaveSpeed1ID =
        Shader.PropertyToID("_Wave_Speed_1");

    private static readonly int WaveSpeed2ID =
        Shader.PropertyToID("_Wave_Speed_2");

    private static readonly int WaveAmplitudeID =
        Shader.PropertyToID("_Wave_Amplitude");

    private static readonly int NoiseScaleID =
        Shader.PropertyToID("_Noise_Scale");

    private static readonly int NoiseAmplitudeID =
        Shader.PropertyToID("_Noise_Amplitude");

    private static readonly int RippleAmplitudeID =
    Shader.PropertyToID("_RippleAmplitude");

    private static readonly int RippleFrequencyID =
        Shader.PropertyToID("_RippleFrequency");

    private static readonly int RippleSpeedID =
        Shader.PropertyToID("_RippleSpeed");

    private static readonly int RippleWidthID =
        Shader.PropertyToID("_RippleWidth");

    private static readonly int RippleDecayID =
        Shader.PropertyToID("_RippleDecay");

    private static readonly int RippleLifetimeID =
        Shader.PropertyToID("_RippleLifetime");


    private void LoadWaveSettingsFromMaterial()
    {
        if (waterMaterial == null)
            return;

        waveFrequencyX1 = waterMaterial.GetFloat(WaveFrequencyXID);
        waveFrequencyZ1 = waterMaterial.GetFloat(WaveFrequencyZID);

        waveFrequencyX2 = waterMaterial.GetFloat(WaveFrequencyX2ID);
        waveFrequencyZ2 = waterMaterial.GetFloat(WaveFrequencyZ2ID);

        waveSpeed1 = waterMaterial.GetFloat(WaveSpeed1ID);
        waveSpeed2 = waterMaterial.GetFloat(WaveSpeed2ID);

        waveAmplitude = waterMaterial.GetFloat(WaveAmplitudeID);

        noiseScale = waterMaterial.GetFloat(NoiseScaleID);
        noiseAmplitude = waterMaterial.GetFloat(NoiseAmplitudeID);

        rippleAmplitude = waterMaterial.GetFloat(RippleAmplitudeID);
        rippleFrequency = waterMaterial.GetFloat(RippleFrequencyID);
        rippleSpeed = waterMaterial.GetFloat(RippleSpeedID);
        rippleWidth = waterMaterial.GetFloat(RippleWidthID);
        rippleDecay = waterMaterial.GetFloat(RippleDecayID);
        rippleLifetime = waterMaterial.GetFloat(RippleLifetimeID);
    }

    private void Awake()
    {
        LoadWaveSettingsFromMaterial();
    }

    public float GetWaveHeight(
        Vector3 worldPosition,
        float currentTime)
    {
        Vector3 localPosition =
            transform.InverseTransformPoint(worldPosition);

        float localWaveHeight = CalculateLocalWaveHeight(
            localPosition,
            currentTime
        );

        float rippleHeight = CalculateRippleHeight(
            worldPosition,
            currentTime
        );

        float finalLocalHeight =
            localWaveHeight + rippleHeight;

        Vector3 localSurfacePosition = new Vector3(
            localPosition.x,
            finalLocalHeight,
            localPosition.z
        );

        return transform.TransformPoint(localSurfacePosition).y;
    }

    private float CalculateLocalWaveHeight(
        Vector3 localPosition,
        float currentTime)
    {
        float wave1 = Mathf.Sin(
            localPosition.x * waveFrequencyX1 +
            localPosition.z * waveFrequencyZ1 +
            currentTime * waveSpeed1
        );

        float wave2 = Mathf.Sin(
            localPosition.x * waveFrequencyX2 +
            localPosition.z * waveFrequencyZ2 +
            currentTime * waveSpeed2
        );

        float wavesHeight =
            (wave1 + wave2) * waveAmplitude;

        Vector2 noiseUV = new Vector2(
            localPosition.x,
            localPosition.z
        );

        float noise = CalculateSimpleNoise(
            noiseUV,
            noiseScale
        );

        float noiseHeight =
            (noise - 0.5f) * noiseAmplitude;

        return wavesHeight + noiseHeight;
    }

    private static float HashTchou21(Vector2Int coordinate)
    {
        uint x = (uint)coordinate.x;
        uint y = (uint)coordinate.y;

        unchecked
        {
            y ^= 1103515245u;

            x += y;
            x *= y;
            x ^= x >> 5;
            x *= 0x27d4eb2du;

            uint result = x;

            return (result >> 8) * (1f / 16777215f);
        }
    }

    private static float CalculateValueNoise(Vector2 uv)
    {
        Vector2Int cell = new Vector2Int(
            Mathf.FloorToInt(uv.x),
            Mathf.FloorToInt(uv.y)
        );

        Vector2 f = new Vector2(
            uv.x - cell.x,
            uv.y - cell.y
        );

        f.x = f.x * f.x * (3f - 2f * f.x);
        f.y = f.y * f.y * (3f - 2f * f.y);

        float r0 = HashTchou21(cell);

        float r1 = HashTchou21(
            cell + new Vector2Int(1, 0)
        );

        float r2 = HashTchou21(
            cell + new Vector2Int(0, 1)
        );

        float r3 = HashTchou21(
            cell + new Vector2Int(1, 1)
        );

        float bottom = Mathf.Lerp(r0, r1, f.x);
        float top = Mathf.Lerp(r2, r3, f.x);

        return Mathf.Lerp(bottom, top, f.y);
    }

    private static float CalculateSimpleNoise(
        Vector2 uv,
        float scale)
    {
        float output = 0f;

        output += CalculateValueNoise(
            uv * (scale / 1f)
        ) * 0.125f;

        output += CalculateValueNoise(
            uv * (scale / 2f)
        ) * 0.25f;

        output += CalculateValueNoise(
            uv * (scale / 4f)
        ) * 0.5f;

        return output;
    }

    private float CalculateRippleHeight(
        Vector3 worldPosition,
        float currentTime)
    {
        float totalRippleHeight = 0f;

        for (int i = 0; i < 10; i++)
        {
            Vector4 rippleData =
                rippleManager.GetRippleData(i);

            totalRippleHeight += CalculateSingleRipple(
                worldPosition,
                rippleData,
                currentTime
            );
        }

        return totalRippleHeight;
    }

    private float CalculateSingleRipple(
        Vector3 worldPosition,
        Vector4 rippleData,
        float currentTime)
    {
        if (rippleData.w < 0f)
            return 0f;

        float age = Mathf.Max(
            currentTime - rippleData.w,
            0f
        );

        float radius = rippleSpeed * age;

        Vector2 positionXZ = new Vector2(
            worldPosition.x,
            worldPosition.z
        );

        Vector2 centerXZ = new Vector2(
            rippleData.x,
            rippleData.z
        );

        float distanceFromCenter =
            Vector2.Distance(positionXZ, centerXZ);

        float ringOffset = distanceFromCenter - radius;

        float wave = Mathf.Sin(
            ringOffset * rippleFrequency
        );

        float normalizedOffset =
            ringOffset / Mathf.Max(rippleWidth, 0.001f);

        float ringEnvelope = Mathf.Exp(
            -(normalizedOffset * normalizedOffset)
        );

        float timeFade = Mathf.Exp(
            -rippleDecay * age
        );

        float lifetimeStart = rippleLifetime * 0.8f;

        float lifetimeT = Mathf.Clamp01(
            (age - lifetimeStart) /
            Mathf.Max(rippleLifetime - lifetimeStart, 0.001f)
        );

        float lifetimeFade = 1f -
            (lifetimeT * lifetimeT * (3f - 2f * lifetimeT));

        return rippleAmplitude *
               wave *
               ringEnvelope *
               timeFade *
               lifetimeFade;
    }
}
