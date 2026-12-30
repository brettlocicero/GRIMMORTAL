Shader "Hidden/Toon"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        Pass
        {
            Name "Toon"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float Steps;
            float4 OutlineColor;
            float OutlineThickness;
            float OutlineThreshold;

            // Inverse depth is flat across a flat surface, so floors don't get false outlines
            float InverseDepth(float2 uv)
            {
                return 1.0 / LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, uv);

                // Band the brightness only, so colors keep their hue
                float3 srgb = LinearToSRGB(saturate(color.rgb));
                float brightness = dot(srgb, float3(0.299, 0.587, 0.114));
                float banded = round(brightness * Steps) / Steps;
                srgb = saturate(srgb * banded / max(brightness, 0.001));

                float2 offset = OutlineThickness / _ScaledScreenParams.xy;
                float center = InverseDepth(uv);
                float horizontal = InverseDepth(uv - float2(offset.x, 0)) + InverseDepth(uv + float2(offset.x, 0));
                float vertical = InverseDepth(uv - float2(0, offset.y)) + InverseDepth(uv + float2(0, offset.y));
                float difference = (abs(horizontal - 2.0 * center) + abs(vertical - 2.0 * center)) / center;

                float outline = step(OutlineThreshold, difference) * OutlineColor.a;
                float3 result = lerp(SRGBToLinear(srgb), OutlineColor.rgb, outline);

                return half4(result, color.a);
            }
            ENDHLSL
        }
    }
}