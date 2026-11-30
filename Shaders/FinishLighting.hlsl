#ifndef PAINTMYMESH_LIGHTING_INCLUDED
#define PAINTMYMESH_LIGHTING_INCLUDED

struct PaintAttributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct PaintVaryings
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    half3 normalWS : TEXCOORD1;
    half fog : TEXCOORD2;
    float2 uv : TEXCOORD3;
    float3 positionOS : TEXCOORD4;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

PaintVaryings PaintVert(PaintAttributes input)
{
    PaintVaryings output;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_TRANSFER_INSTANCE_ID(input, output);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    VertexPositionInputs pos = GetVertexPositionInputs(input.positionOS.xyz);
    output.positionCS = pos.positionCS;
    output.positionWS = pos.positionWS;
    output.normalWS = TransformObjectToWorldNormal(input.normalOS);
    output.fog = ComputeFogFactor(pos.positionCS.z);
    output.uv = input.uv;
    output.positionOS = input.positionOS.xyz;
    return output;
}

float Hash21(float2 p)
{
    float3 p3 = frac(float3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return frac((p3.x + p3.y) * p3.z);
}

float ValueNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    float a = Hash21(cell);
    float b = Hash21(cell + float2(1.0, 0.0));
    float c = Hash21(cell + float2(0.0, 1.0));
    float d = Hash21(cell + float2(1.0, 1.0));
    return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
}

float TriplanarNoise(float3 positionWS, float3 normalWS, float scale)
{
    float3 weight = pow(abs(normalWS), 4.0);
    weight = max(weight, 1e-4);
    weight /= (weight.x + weight.y + weight.z);
    float x = ValueNoise(positionWS.zy * scale);
    float y = ValueNoise(positionWS.xz * scale);
    float z = ValueNoise(positionWS.xy * scale);
    return x * weight.x + y * weight.y + z * weight.z;
}

half4 PaintLit(PaintVaryings input, half3 albedo, half3 normalWS, half smoothness, half metallic, half occlusion, half3 emission)
{
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

    InputData data = (InputData)0;
    data.positionWS = input.positionWS;
    data.positionCS = input.positionCS;
    data.normalWS = NormalizeNormalPerPixel(normalWS);
    data.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);

    half3 tangent = abs(data.normalWS.y) < 0.999 ? half3(0.0, 1.0, 0.0) : half3(1.0, 0.0, 0.0);
    half3 bitangent = normalize(cross(data.normalWS, tangent));
    tangent = cross(bitangent, data.normalWS);
    data.tangentToWorld = half3x3(tangent, bitangent, data.normalWS);

    data.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
    data.fogCoord = input.fog;
    data.vertexLighting = half3(0.0, 0.0, 0.0);
    data.bakedGI = SampleSH(data.normalWS);
    data.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
    data.shadowMask = half4(1.0, 1.0, 1.0, 1.0);

    SurfaceData surface = (SurfaceData)0;
    surface.albedo = albedo;
    surface.specular = half3(0.0, 0.0, 0.0);
    surface.metallic = metallic;
    surface.smoothness = smoothness;
    surface.normalTS = half3(0.0, 0.0, 1.0);
    surface.emission = emission;
    surface.occlusion = occlusion;
    surface.alpha = 1.0;
    surface.clearCoatMask = 0.0;
    surface.clearCoatSmoothness = 0.0;

    return UniversalFragmentPBR(data, surface);
}

#endif
