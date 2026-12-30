Shader "Hidden/ColorBanding"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        Pass
        {
            Name "ColorBanding"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float ColorSteps;

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_PointClamp, input.texcoord);

                // Band in sRGB so dark areas keep their detail
                float3 srgb = LinearToSRGB(saturate(color.rgb));
                float levels = ColorSteps - 1.0;
                srgb = round(srgb * levels) / levels;

                return half4(SRGBToLinear(srgb), color.a);
            }
            ENDHLSL
        }
    }
}