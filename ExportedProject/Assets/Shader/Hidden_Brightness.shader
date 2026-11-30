// [recovered:inferred] hand-written from the original Shader object in globalgamemanagers.assets
// (pass name, property _HDRColorspace, cbuffer names) and its D3D11 bytecode (disassembled with
// Recovery/tools/shader_dxbc_dump.py), matched to GameScripts.Rendering.BrightnessPass (one pass,
// Blitter, then copied back). The HDR branch is URP's HDROutput.hlsl PerformRangeReduction (the
// bytecode is that function inlined: ICtCp/PQ constants, BT2390 knee, hue-shift lerp).
//
// Pass 0 "Brightness": gamma-like brightness slider.
//   SDR (_BrightnessHdrLuminance.x == 0): rgb = pow(max(rgb, 0), _BrightnessExponent).
//   HDR takeover of Neutral tonemapping (_BrightnessHdrLuminance = paperWhite, minNits, maxNits,
//   range reduction mode): scale to nits (max channel capped at 10000), range-reduce like URP's
//   Neutral HDR path (mode != 0), back to paper-white units, then the exponent applies to the
//   0..1 part only and anything above 1 is kept linear.
Shader "Hidden/Brightness"
{
    Properties
    {
        [HideInInspector] _HDRColorspace ("Scene Color Space (Rec. 709)", Int) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off

        Pass
        {
            Name "Brightness"
            Blend One Zero

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/HDROutput.hlsl"

            float _BrightnessExponent;
            float4 _BrightnessHdrLuminance; // (paperWhite, minNits, maxNits, range reduction mode)
            float _BrightnessHdrHueShift;

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord);
                float3 rgb = max(color.rgb, 0.0);

                if (_BrightnessHdrLuminance.x > 0.0)
                {
                    float paperWhite = _BrightnessHdrLuminance.x;
                    float scale = min(MAX_PQ_VALUE / max(Max3(rgb.r, rgb.g, rgb.b), 1.0), paperWhite);
                    float3 nits = rgb * scale;
                    int mode = (int)_BrightnessHdrLuminance.w;
                    if (mode != HDRRANGEREDUCTION_NONE)
                    {
                        nits = PerformRangeReduction(nits, _BrightnessHdrLuminance.y, _BrightnessHdrLuminance.z, mode, _BrightnessHdrHueShift);
                    }
                    float3 x = max(nits / paperWhite, 0.0);
                    color.rgb = pow(min(x, 1.0), _BrightnessExponent) + max(x - 1.0, 0.0);
                }
                else
                {
                    color.rgb = pow(rgb, _BrightnessExponent);
                }
                return color;
            }
            ENDHLSL
        }
    }
}
