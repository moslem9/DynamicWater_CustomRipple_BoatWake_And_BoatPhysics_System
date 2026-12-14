
#ifndef WATER_RIPPLE_MULTI_INCLUDED
#define WATER_RIPPLE_MULTI_INCLUDED

float CalculateSingleRipple(
    float3 PositionWS,
    float3 RippleCenterWS,
    float StartTime,
    float CurrentTime,
    float Amplitude,
    float Frequency,
    float Speed,
    float Width,
    float Decay,
    float Lifetime
)
{
    float age = max(CurrentTime - StartTime, 0.0);

    float radius = Speed * age;

    float distanceFromCenter = distance(
        PositionWS.xz,
        RippleCenterWS.xz
    );

    float ringOffset = distanceFromCenter - radius;

    float wave = sin(ringOffset * Frequency);

    float normalizedOffset = ringOffset / max(Width, 0.001);

    float ringEnvelope = exp(
        -(normalizedOffset * normalizedOffset)
    );

    float timeFade = exp(-Decay * age);

    float lifetimeFade = 1.0 - smoothstep(
        Lifetime * 0.8,
        Lifetime,
        age
    );

    return Amplitude *
        wave *
        ringEnvelope *
        timeFade *
        lifetimeFade;
}


void RippleHeightMulti_float(
    float3 PositionWS,
    float CurrentTime,
    float4 RippleData0,
    float4 RippleData1,
    float4 RippleData2,
    float4 RippleData3,
    float4 RippleData4,
    float4 RippleData5,
    float4 RippleData6,
    float4 RippleData7,
    float4 RippleData8,
    float4 RippleData9,
    float Amplitude,
    float Frequency,
    float Speed,
    float Width,
    float Decay,
    float Lifetime,

    out float RippleHeight
)
{
    RippleHeight = 0.0;

    if (RippleData0.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData0.xyz, RippleData0.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }

    if (RippleData1.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData1.xyz, RippleData1.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }

    if (RippleData2.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData2.xyz, RippleData2.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }

    if (RippleData3.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData3.xyz, RippleData3.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }

    if (RippleData4.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData4.xyz, RippleData4.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }
    if (RippleData5.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData5.xyz, RippleData5.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }
    if (RippleData6.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData6.xyz, RippleData6.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }
    if (RippleData7.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData7.xyz, RippleData7.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }
    if (RippleData8.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData8.xyz, RippleData8.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }
    if (RippleData9.w >= 0.0)
    {
        RippleHeight += CalculateSingleRipple(
            PositionWS, RippleData9.xyz, RippleData9.w,
            CurrentTime, Amplitude, Frequency, Speed,
            Width, Decay, Lifetime
        );
    }
}

#endif
