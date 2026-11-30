#ifndef PAINTMYMESH_DETAIL_INCLUDED
#define PAINTMYMESH_DETAIL_INCLUDED

TEXTURE2D(_PoreMap);
SAMPLER(sampler_PoreMap);
TEXTURE2D(_ColorRamp);
SAMPLER(sampler_ColorRamp);
TEXTURE2D_ARRAY(_Images);
SAMPLER(sampler_Images);

float SamplePore(float2 uv)
{
    return SAMPLE_TEXTURE2D(_PoreMap, sampler_PoreMap, uv).r;
}

float TriplanarPore(float3 positionWS, float3 normalWS, float scale)
{
    float3 weight = pow(abs(normalWS), 4.0);
    weight = max(weight, 1e-4);
    weight /= (weight.x + weight.y + weight.z);
    float x = SamplePore(positionWS.zy * scale);
    float y = SamplePore(positionWS.xz * scale);
    float z = SamplePore(positionWS.xy * scale);
    return x * weight.x + y * weight.y + z * weight.z;
}

half3 PoreNormal(float3 positionWS, half3 normalWS, float scale, float strength)
{
    float span = max(0.001, 0.35 / scale);
    float height = TriplanarPore(positionWS, normalWS, scale);
    float hx = TriplanarPore(positionWS + float3(span, 0.0, 0.0), normalWS, scale);
    float hy = TriplanarPore(positionWS + float3(0.0, span, 0.0), normalWS, scale);
    float hz = TriplanarPore(positionWS + float3(0.0, 0.0, span), normalWS, scale);
    half3 slope = half3(hx - height, hy - height, hz - height);
    return normalize(normalWS - slope * (strength * 0.65));
}

half3 SampleFinishColor(float3 positionWS, float3 normalWS, float scale)
{
    int count = (int)round(_ColorCount);
    count = clamp(count, 1, 32);
    half3 sum = 0;
    float weightSum = 0;
    [loop]
    for (int i = 0; i < 32; i++)
    {
        if (i >= count)
            break;

        float u = (i + 0.5) / count;
        half4 texel = SAMPLE_TEXTURE2D(_ColorRamp, sampler_ColorRamp, float2(u, 0.5));
        float n = TriplanarNoise(positionWS + float3(i * 1.37, i * 0.71, i * 0.19), normalWS, max(scale, 1.0));
        float influence = max(texel.a, 0.001) * lerp(0.45, 1.55, n);
        sum += texel.rgb * influence;
        weightSum += influence;
    }

    return sum / max(weightSum, 0.001);
}

float2 ImageSurface(float2 meshUv, float3 positionOS, int plane)
{
#if defined(_MESH_UV)
    return meshUv;
#else
    if (plane == 1)
        return positionOS.zy;
    if (plane == 2)
        return positionOS.xz;
    return positionOS.xy;
#endif
}

float4 ImagePlaceAt(int index)
{
    if (index == 1) return _ImagePlace1;
    if (index == 2) return _ImagePlace2;
    if (index == 3) return _ImagePlace3;
    if (index == 4) return _ImagePlace4;
    if (index == 5) return _ImagePlace5;
    if (index == 6) return _ImagePlace6;
    if (index == 7) return _ImagePlace7;
    return _ImagePlace0;
}

float4 ImageExtraAt(int index)
{
    if (index == 1) return _ImageExtra1;
    if (index == 2) return _ImageExtra2;
    if (index == 3) return _ImageExtra3;
    if (index == 4) return _ImageExtra4;
    if (index == 5) return _ImageExtra5;
    if (index == 6) return _ImageExtra6;
    if (index == 7) return _ImageExtra7;
    return _ImageExtra0;
}

half3 ApplyImages(half3 albedo, float2 meshUv, float3 positionOS)
{
    int count = (int)round(_ImageCount);
    count = clamp(count, 0, 8);
    [loop]
    for (int i = 0; i < 8; i++)
    {
        if (i >= count)
            break;

        float4 placed = ImagePlaceAt(i);
        float4 extra = ImageExtraAt(i);
        float2 surface = ImageSurface(meshUv, positionOS, (int)round(extra.y));
        float2 delta = surface - placed.xy;
        float sine = sin(placed.w);
        float cosine = cos(placed.w);
        delta = float2(cosine * delta.x - sine * delta.y, sine * delta.x + cosine * delta.y);
        float2 sampleUv = delta / max(placed.z, 0.0001) + 0.5;
        if (sampleUv.x < 0.0 || sampleUv.y < 0.0 || sampleUv.x > 1.0 || sampleUv.y > 1.0)
            continue;

        half4 stamp = SAMPLE_TEXTURE2D_ARRAY(_Images, sampler_Images, sampleUv, i);
        albedo = lerp(albedo, stamp.rgb, stamp.a * saturate(extra.x));
    }

    return albedo;
}

#endif
