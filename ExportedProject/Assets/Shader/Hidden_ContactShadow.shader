// [recovered:inferred] hand-written from the original Shader object in globalgamemanagers.assets
// (pass names/order, blend state, cbuffer names) and its D3D11 bytecode (disassembled with
// Recovery/tools/shader_dxbc_dump.py: sample pattern, ring weights and constants are taken from it),
// matched to GameScripts.Rendering.ContactShadowPass (pass 0 factor, pass 1 composite, Blitter).
//
// Pass 0 "ContactShadowFactor": source = camera depth (_BlitTexture), target R8 (downsampled).
//   Reconstructs the view-space position and a depth-derivative normal, then tests 12 nearby
//   depth samples (3 rings of 4) for occluders that sit between MinGap and MaxGap in front of the
//   pixel and above its tangent plane. Output 1 - darkness * strongest ring weight hit.
// Pass 1 "ContactShadowComposite": multiplies the camera colour by the factor (Blend DstColor Zero).
Shader "Hidden/ContactShadow"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off

        Pass
        {
            Name "ContactShadowFactor"
            Blend One Zero

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #define USE_FULL_PRECISION_BLIT_TEXTURE 1

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _ContactShadowDepthSize; // (width, height, 1/width, 1/height) of the depth texture
            float4 _ContactShadowView;      // (1/|P00|, 1/|P11|, |P11|, height/1080)
            float4 _ContactShadowParams;    // (darkness, width, minReach, maxReach)
            float4 _ContactShadowGaps;      // (minGap, maxGap, 0, 0)

            // view-space-like position of a depth pixel (y follows the texture rows; only used relatively)
            float3 ViewPosition(int2 pixel, int2 maxPixel)
            {
                float raw = LOAD_TEXTURE2D_X(_BlitTexture, clamp(pixel, int2(0, 0), maxPixel)).r;
                float z = LinearEyeDepth(raw, _ZBufferParams);
                float2 ndc = ((float2)pixel + 0.5) * _ContactShadowDepthSize.zw * 2.0 - 1.0;
                return float3(ndc * _ContactShadowView.xy * z, z);
            }

            static const float2 kOffsets[12] =
            {
                float2( 0.25,  0.0), float2( 0.0,  0.25), float2(-0.25,  0.0), float2( 0.0, -0.25),
                float2( 0.476313978,  0.275), float2(-0.275,  0.476313978),
                float2(-0.476313978, -0.275), float2( 0.275, -0.476313978),
                float2( 0.425,  0.736121655), float2(-0.736121655,  0.425),
                float2(-0.425, -0.736121655), float2( 0.736121655, -0.425)
            };
            static const float kRingWeights[3] = { 1.0, 0.5625, 0.2025 };

            float Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 pix = input.texcoord * _ContactShadowDepthSize.xy;
                int2 p = (int2)pix;
                int2 maxPixel = (int2)_ContactShadowDepthSize.xy - 1;

                float raw = LOAD_TEXTURE2D_X(_BlitTexture, clamp(p, int2(0, 0), maxPixel)).r;
            #if UNITY_REVERSED_Z
                if (raw <= 0.0) return 1.0; // nothing rendered (far plane)
            #else
                if (raw >= 1.0) return 1.0;
            #endif
                float z = LinearEyeDepth(raw, _ZBufferParams);
                float2 ndc = (floor(pix) + 0.5) * _ContactShadowDepthSize.zw * 2.0 - 1.0;
                float3 P = float3(ndc * _ContactShadowView.xy * z, z);

                // normal from the smaller of the forward/backward differences on each axis
                float3 dxF = ViewPosition(p + int2(1, 0), maxPixel) - P;
                float3 dxB = P - ViewPosition(p - int2(1, 0), maxPixel);
                float3 dyF = ViewPosition(p + int2(0, 1), maxPixel) - P;
                float3 dyB = P - ViewPosition(p - int2(0, 1), maxPixel);
                float3 dX = abs(dxF.z) < abs(dxB.z) ? dxF : dxB;
                float3 dY = abs(dyF.z) < abs(dyB.z) ? dyF : dyB;
                float3 N = normalize(cross(dY, dX));
                if (dot(N, P) > 0.0) N = -N; // face the camera

                // search radius in depth pixels: the world-space width projected at this depth, clamped
                // to [minReach, maxReach] pixels at 1080p
                float radius = _ContactShadowDepthSize.y * _ContactShadowParams.y * _ContactShadowView.z / (2.0 * z);
                radius = clamp(radius, _ContactShadowView.w * _ContactShadowParams.z, _ContactShadowView.w * _ContactShadowParams.w);

                float occlusion = 0.0;
                [unroll]
                for (int i = 0; i < 12; i++)
                {
                    float3 S = ViewPosition(p + (int2)round(kOffsets[i] * radius), maxPixel);
                    float gap = z - S.z;
                    bool hit = gap > _ContactShadowGaps.x && gap < _ContactShadowGaps.y
                        && dot(S - P, N) > _ContactShadowGaps.x;
                    if (hit) occlusion = max(occlusion, kRingWeights[i / 4]);
                }
                return 1.0 - _ContactShadowParams.x * occlusion;
            }
            ENDHLSL
        }

        Pass
        {
            Name "ContactShadowComposite"
            Blend DstColor Zero

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float factor = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord).r;
                return float4(factor.xxx, 1.0);
            }
            ENDHLSL
        }
    }
}
