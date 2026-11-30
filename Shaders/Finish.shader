Shader "PaintMyMesh/Finish"
{
    Properties
    {
        _Roughness ("Roughness", Range(0, 1)) = 0.5
        _Metallic ("Metallic", Range(0, 1)) = 0
        _VariationSize ("Variation Size", Float) = 6
        _GrainSize ("Grain Size", Float) = 24
        _GrainStrength ("Grain Strength", Range(0, 1)) = 0
        _FineSize ("Fine Size", Float) = 80
        _FineStrength ("Fine Strength", Range(0, 1)) = 0
        _Oil ("Oil", Range(0, 1)) = 0
        _Translucency ("Translucency", Range(0, 1)) = 0
        _Creases ("Creases", Range(0, 1)) = 0
        _EdgeLight ("Edge Light", Range(0, 1)) = 0
        _EdgeRough ("Edge Rough", Range(0, 1)) = 0
        [HideInInspector] _ColorCount ("Color Count", Float) = 1
        [HideInInspector] _ImageCount ("Image Count", Float) = 0
        [HideInInspector] _ImagePlace0 ("Place 0", Vector) = (0.5, 0.5, 0.2, 0)
        [HideInInspector] _ImagePlace1 ("Place 1", Vector) = (0.5, 0.5, 0.2, 0)
        [HideInInspector] _ImagePlace2 ("Place 2", Vector) = (0.5, 0.5, 0.2, 0)
        [HideInInspector] _ImagePlace3 ("Place 3", Vector) = (0.5, 0.5, 0.2, 0)
        [HideInInspector] _ImagePlace4 ("Place 4", Vector) = (0.5, 0.5, 0.2, 0)
        [HideInInspector] _ImagePlace5 ("Place 5", Vector) = (0.5, 0.5, 0.2, 0)
        [HideInInspector] _ImagePlace6 ("Place 6", Vector) = (0.5, 0.5, 0.2, 0)
        [HideInInspector] _ImagePlace7 ("Place 7", Vector) = (0.5, 0.5, 0.2, 0)
        [HideInInspector] _ImageExtra0 ("Extra 0", Vector) = (0, 0, 0, 0)
        [HideInInspector] _ImageExtra1 ("Extra 1", Vector) = (0, 0, 0, 0)
        [HideInInspector] _ImageExtra2 ("Extra 2", Vector) = (0, 0, 0, 0)
        [HideInInspector] _ImageExtra3 ("Extra 3", Vector) = (0, 0, 0, 0)
        [HideInInspector] _ImageExtra4 ("Extra 4", Vector) = (0, 0, 0, 0)
        [HideInInspector] _ImageExtra5 ("Extra 5", Vector) = (0, 0, 0, 0)
        [HideInInspector] _ImageExtra6 ("Extra 6", Vector) = (0, 0, 0, 0)
        [HideInInspector] _ImageExtra7 ("Extra 7", Vector) = (0, 0, 0, 0)
        [NoScaleOffset] _PoreMap ("Grain", 2D) = "gray" {}
        [NoScaleOffset] _ColorRamp ("Colors", 2D) = "white" {}
        [HideInInspector] _Images ("Images", 2DArray) = "" {}
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "UniversalMaterialType" = "Lit"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex PaintVert
            #pragma fragment Frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_instancing
            #pragma shader_feature_local _MESH_UV

            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Roughness;
                half _Metallic;
                half _VariationSize;
                half _GrainSize;
                half _GrainStrength;
                half _FineSize;
                half _FineStrength;
                half _Oil;
                half _Translucency;
                half _Creases;
                half _EdgeLight;
                half _EdgeRough;
                half _ColorCount;
                half _ImageCount;
                float4 _ImagePlace0;
                float4 _ImagePlace1;
                float4 _ImagePlace2;
                float4 _ImagePlace3;
                float4 _ImagePlace4;
                float4 _ImagePlace5;
                float4 _ImagePlace6;
                float4 _ImagePlace7;
                float4 _ImageExtra0;
                float4 _ImageExtra1;
                float4 _ImageExtra2;
                float4 _ImageExtra3;
                float4 _ImageExtra4;
                float4 _ImageExtra5;
                float4 _ImageExtra6;
                float4 _ImageExtra7;
            CBUFFER_END

            #include "Packages/com.mmelooch.paintmymesh/Shaders/FinishLighting.hlsl"
            #include "Packages/com.mmelooch.paintmymesh/Shaders/FinishDetail.hlsl"

            half4 Frag(PaintVaryings input) : SV_Target
            {
                half3 baseNormal = normalize(input.normalWS);
                half3 albedo = SampleFinishColor(input.positionWS, baseNormal, _VariationSize);

                half3 normalWS = baseNormal;
                float valley = 0.0;
                if (_GrainStrength > 0.001)
                {
                    float height = TriplanarPore(input.positionWS, baseNormal, max(_GrainSize, 1.0));
                    valley = saturate((0.5 - height) * 2.0) * _GrainStrength;
                    normalWS = PoreNormal(input.positionWS, normalWS, max(_GrainSize, 1.0), _GrainStrength);
                }
                if (_FineStrength > 0.001)
                {
                    float height = TriplanarPore(input.positionWS, baseNormal, max(_FineSize, 1.0));
                    valley = max(valley, saturate((0.5 - height) * 2.0) * _FineStrength);
                    normalWS = PoreNormal(input.positionWS, normalWS, max(_FineSize, 1.0), _FineStrength);
                }

                half cavity = saturate(length(fwidth(baseNormal)) * 6.0);
                albedo *= lerp(1.0, 0.45, saturate(valley + cavity) * _Creases);

                half3 viewDir = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half edge = pow(saturate(1.0 - dot(normalWS, viewDir)), 2.5);
                albedo = lerp(albedo, albedo + (1.0 - albedo) * 0.65, edge * _EdgeLight);
                albedo = ApplyImages(albedo, input.uv, input.positionOS);

                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                half wrap = saturate(dot(normalWS, sun.direction) * 0.5 + 0.5);
                half back = saturate(dot(-normalWS, sun.direction));
                half3 emission = albedo * _Translucency * (wrap * 0.35 + back) * sun.color * sun.shadowAttenuation;

                half smoothness = saturate((1.0 - _Roughness) + _Oil * 0.45 - edge * _EdgeRough);
                return PaintLit(input, albedo, normalWS, smoothness, _Metallic, 1.0, emission);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Back

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex DepthOnlyVertex
            #pragma fragment DepthOnlyFragment
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormalsOnly"
            Tags { "LightMode" = "DepthNormalsOnly" }
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex DepthNormalsVertex
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthNormalsPass.hlsl"
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
