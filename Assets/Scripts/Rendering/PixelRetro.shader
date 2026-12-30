Shader "Hidden/PixelRetro"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        Pass
        {
            Name "PixelRetro"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float ColorSteps;
            float DitherStrength;

            static const float Bayer[16] =
            {
                 0,  8,  2, 10,
                12,  4, 14,  6,
                 3, 11,  1,  9,
                15,  7, 13,  5
            };

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, input.texcoord);

                uint2 pixel = uint2(input.positionCS.xy) % 4;
                float dither = (Bayer[pixel.y * 4 + pixel.x] + 0.5) / 16.0 - 0.5;

                // Quantize in sRGB so dark areas keep their detail
                float3 srgb = LinearToSRGB(saturate(color.rgb));
                float levels = ColorSteps - 1.0;
                srgb = saturate(floor(srgb * levels + 0.5 + dither * DitherStrength) / levels);

                return half4(SRGBToLinear(srgb), color.a);
            }
            ENDHLSL
        }
    }
}