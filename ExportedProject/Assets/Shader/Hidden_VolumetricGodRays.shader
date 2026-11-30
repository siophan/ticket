// [recovered:inferred] hand-written from the original Shader object in globalgamemanagers.assets
// (pass names/order, blend states, keywords, cbuffer/texture names) and its D3D11 bytecode
// (disassembled with Recovery/tools/shader_dxbc_dump.py: march, phase function, height fog, blur
// weights), matched to GameScripts.Rendering.VolumetricGodRaysPass (raymarch -> blur H -> blur V ->
// composite, all through Blitter).
//
// Pass 0 "VolumetricGodRaysRaymarch": from the camera to the scene depth (at most MaxDistance),
//   StepCount steps with interleaved-gradient-noise jitter; each step adds main-light shadow
//   visibility * exp(-HeightFalloff * max(y - HeightStart, 0)). Result * Henyey-Greenstein phase
//   (Scattering, without 1/4pi) * step length * Density * Intensity * Tint * main light colour.
// Pass 1 "VolumetricGodRaysBlur": 5-tap linear-sampled Gaussian along _VolumetricBlurParams.zw.
// Pass 2 "VolumetricGodRaysComposite": additive (Blend One One) onto the camera colour.
Shader "Hidden/VolumetricGodRays"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off

        Pass
        {
            Name "VolumetricGodRaysRaymarch"
            Blend One Zero

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            // the original lists _MAIN_LIGHT_SHADOWS_SCREEN too but shipped no variant for it (stripped);
            // left out here (screen-space shadow lookups make no sense along a ray)
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Random.hlsl"

            float4 _VolumetricRayParams;  // (density, intensity, scattering g, max distance)
            float4 _VolumetricRayParams2; // (step count, height falloff, height start, 0)
            float4 _VolumetricRayTint;    // linear tint

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                float depth = SampleSceneDepth(uv);
                float3 positionWS = ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);

                float3 ray = positionWS - _WorldSpaceCameraPos;
                float rayLength = length(ray);
                float3 dir = ray / max(rayLength, 1e-5);
                float marchLength = min(rayLength, _VolumetricRayParams.w);

                int steps = (int)_VolumetricRayParams2.x;
                float stepLength = marchLength / max(trunc(_VolumetricRayParams2.x), 1.0);
                float jitter = InterleavedGradientNoise(input.positionCS.xy, 0) * stepLength;
                float3 position = _WorldSpaceCameraPos + dir * jitter;

                float g = _VolumetricRayParams.z;
                float cosTheta = dot(dir, _MainLightPosition.xyz);
                float phase = (1.0 - g * g) / pow(max(1.0 + g * g - 2.0 * g * cosTheta, 1e-4), 1.5);

                float accumulated = 0.0;
                [loop] for (int i = 0; i < steps; i++)
                {
                    float visibility = MainLightRealtimeShadow(TransformWorldToShadowCoord(position));
                    float height = max(position.y - _VolumetricRayParams2.z, 0.0);
                    accumulated += visibility * exp(-height * _VolumetricRayParams2.y);
                    position += dir * stepLength;
                }

                float scattered = phase * stepLength * _VolumetricRayParams.x * _VolumetricRayParams.y * accumulated;
                return float4(scattered * _VolumetricRayTint.rgb * _MainLightColor.rgb, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "VolumetricGodRaysBlur"
            Blend One Zero

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _VolumetricBlurParams; // (texel width, texel height, horizontal size, vertical size)

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                float2 stepUV = _VolumetricBlurParams.zw * _VolumetricBlurParams.xy;
                float2 near = stepUV * 1.38461542;
                float2 far = stepUV * 3.23076916;

                float3 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb * 0.227026999;
                c += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + near).rgb * 0.316216201;
                c += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv - near).rgb * 0.316216201;
                c += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + far).rgb * 0.0702702999;
                c += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv - far).rgb * 0.0702702999;
                return float4(c, 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "VolumetricGodRaysComposite"
            Blend One One

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return float4(SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord).rgb, 1.0);
            }
            ENDHLSL
        }
    }
}
