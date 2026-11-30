// [recovered:inferred] hand-written from the original Shader object in globalgamemanagers.assets
// (pass name, Blend SrcAlpha OneMinusSrcAlpha, cbuffer names) and its D3D11 bytecode (disassembled
// with Recovery/tools/shader_dxbc_dump.py: 16-direction search, +0.5 width, ceil reach), matched to
// GameScripts.Rendering.OutlinePass (one pass, Blitter, _BlitTexture = R16 "_OutlineMask", scissored).
//
// Pass 0 "OutlineComposite": inside the mask -> fill colour (discarded when its alpha is 0);
// outside -> searches 16 directions up to ceil(width + 0.5) pixels for the nearest mask pixel and
// draws the outline colour with alpha saturate(width + 0.5 - distance).
Shader "Hidden/CameraOutline"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off

        Pass
        {
            Name "OutlineComposite"
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #define USE_FULL_PRECISION_BLIT_TEXTURE 1

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _OutlineColor;
            float4 _OutlineFillColor;
            float4 _OutlineParams; // (width in mask pixels, mask width, mask height, 0)

            float LoadMask(int2 pixel, int2 maxPixel)
            {
                return LOAD_TEXTURE2D_X(_BlitTexture, clamp(pixel, int2(0, 0), maxPixel)).r;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                int2 p = (int2)input.positionCS.xy;
                int2 maxPixel = (int2)_OutlineParams.yz - 1;

                if (LoadMask(p, maxPixel) > 0.0)
                {
                    if (_OutlineFillColor.a <= 0.0) discard;
                    return _OutlineFillColor;
                }

                float width = _OutlineParams.x + 0.5;
                float reach = ceil(width);
                float nearest = reach + 1.0;

                for (int i = 0; i < 16; i++)
                {
                    float sinA, cosA;
                    sincos(i * 0.392699093, sinA, cosA); // 2 pi / 16
                    float2 dir = float2(cosA, sinA);
                    for (float d = 1.0; d <= reach; d += 1.0)
                    {
                        float2 offset = round(d * dir);
                        if (LoadMask(p + (int2)offset, maxPixel) > 0.0)
                        {
                            nearest = min(length(offset), nearest);
                            break;
                        }
                    }
                }

                float alpha = saturate(width - nearest);
                if (alpha <= 0.0) discard;
                return float4(_OutlineColor.rgb, alpha * _OutlineColor.a);
            }
            ENDHLSL
        }
    }
}
