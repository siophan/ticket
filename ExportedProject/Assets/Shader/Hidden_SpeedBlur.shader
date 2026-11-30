// [recovered:inferred] hand-written from the original Shader object in globalgamemanagers.assets
// (pass name, state, cbuffer names) and its D3D11 bytecode (disassembled with
// Recovery/tools/shader_dxbc_dump.py: 24 taps, interleaved-gradient-noise jitter, smoothstep clear
// zone), matched to GameScripts.Rendering.SpeedBlurPass (one pass, Blitter, then copied back).
//
// Pass 0 "SpeedBlur": radial (zoom) blur toward the screen centre. Each pixel averages 24 samples
// along the way to the centre; how far they reach = _SpeedBlurStrength (intensity * length) times a
// smoothstep that is 0 inside _SpeedBlurClear.x (radius, screen heights) and reaches 1 after
// _SpeedBlurClear.y (falloff). Alpha is the unblurred source alpha.
Shader "Hidden/SpeedBlur"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off

        Pass
        {
            Name "SpeedBlur"
            Blend One Zero

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Random.hlsl"

            float _SpeedBlurStrength;
            float2 _SpeedBlurClear; // (clear radius, clear falloff) in screen heights

            #define SPEED_BLUR_SAMPLES 24

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                float noise = InterleavedGradientNoise(input.positionCS.xy, 0);

                float2 toCentre = 0.5 - uv;
                float dist = length(toCentre * float2(_ScreenParams.x / _ScreenParams.y, 1.0));
                float amount = smoothstep(0.0, 1.0, saturate((dist - _SpeedBlurClear.x) / _SpeedBlurClear.y));
                float reach = amount * _SpeedBlurStrength;

                float3 sum = 0.0;
                [unroll]
                for (int i = 0; i < SPEED_BLUR_SAMPLES; i++)
                {
                    float t = (noise + i) * reach / SPEED_BLUR_SAMPLES;
                    sum += SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv + toCentre * t, 0).rgb;
                }
                float alpha = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0).a;
                return float4(sum / SPEED_BLUR_SAMPLES, alpha);
            }
            ENDHLSL
        }
    }
}
