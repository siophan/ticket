// [recovered:inferred] hand-written from the original Shader object in globalgamemanagers.assets
// (pass names/order, ColorMask/ZWrite state, keywords DOTS_INSTANCING_ON/INSTANCING_ON, cbuffer names)
// and its D3D11 bytecode (disassembled with Recovery/tools/shader_dxbc_dump.py), matched to
// GameScripts.Rendering.InFocusPass (override material for the in-focus rendering layer, drawn into
// the camera depth texture before Bokeh depth of field).
//
// Both passes write the raw depth of the eye distance _InFocusDistance for every covered pixel
// (ZTest Always), so Bokeh DoF sees those objects exactly at the focus distance (sharp):
//   raw = (1 / _InFocusDistance - _ZBufferParams.w) / _ZBufferParams.z   (inverse of LinearEyeDepth)
// Pass 0 "InFocusDepthTexture": camera depth texture is a depth format -> SV_Depth, ColorMask 0.
// Pass 1 "InFocusColorTexture": depth copy is a colour format (R32) -> written to SV_Target.r.
Shader "Hidden/InFocus"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        float _InFocusDistance;

        struct Attributes
        {
            float4 positionOS : POSITION;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            UNITY_VERTEX_OUTPUT_STEREO
        };

        Varyings InFocusVert(Attributes input)
        {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
            output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
            return output;
        }

        float InFocusRawDepth()
        {
            return (1.0 / _InFocusDistance - _ZBufferParams.w) / _ZBufferParams.z;
        }
        ENDHLSL

        Pass
        {
            Name "InFocusDepthTexture"
            ZTest Always ZWrite On Cull Off ColorMask 0

            HLSLPROGRAM
            #pragma vertex InFocusVert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

            float Frag(Varyings input) : SV_Depth
            {
                return InFocusRawDepth();
            }
            ENDHLSL
        }

        Pass
        {
            Name "InFocusColorTexture"
            ZTest Always ZWrite Off Cull Off

            HLSLPROGRAM
            #pragma vertex InFocusVert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

            float Frag(Varyings input) : SV_Target
            {
                return InFocusRawDepth();
            }
            ENDHLSL
        }
    }
}
