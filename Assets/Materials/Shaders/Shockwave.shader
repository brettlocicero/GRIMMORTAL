Shader "GRIMMORTAL/Shockwave"
{
    Properties
    {
        [HDR] _Color ("Color", Color) = (2, 0.1, 0.05, 1)
        _FresnelPower ("Fresnel Power", Range(0.5, 8)) = 2
        _Fill ("Fill", Range(0, 1)) = 0.05
        _EdgeWidth ("Edge Width", Range(0.01, 3)) = 0.5
        _WobbleAmount ("Wobble Amount", Range(0, 0.1)) = 0.02
        _WobbleFrequency ("Wobble Frequency", Float) = 10
        _WobbleSpeed ("Wobble Speed", Float) = 4
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" }

        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _FresnelPower;
                float _Fill;
                float _EdgeWidth;
                float _WobbleAmount;
                float _WobbleFrequency;
                float _WobbleSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                float3 position = input.positionOS.xyz;
                float3 wave = sin(position * _WobbleFrequency + _Time.y * _WobbleSpeed);
                position += normalize(position) * (wave.x + wave.y + wave.z) * _WobbleAmount;

                output.positionWS = TransformObjectToWorld(position);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // abs() makes it work whether the normals point in or out
                float3 viewDirection = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float facing = abs(dot(normalize(input.normalWS), viewDirection));
                float fresnel = pow(saturate(1.0 - facing), _FresnelPower);

                // Glows where the sphere cuts through the level
                float2 screenUV = input.positionCS.xy / _ScaledScreenParams.xy;
                float sceneDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
                float surfaceDepth = -TransformWorldToView(input.positionWS).z;
                float edge = 1.0 - saturate((sceneDepth - surfaceDepth) / _EdgeWidth);

                float alpha = saturate(_Fill + fresnel + edge) * _Color.a;
                return half4(_Color.rgb, alpha);
            }
            ENDHLSL
        }
    }
}