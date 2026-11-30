// [recovered:inferred] hand-written from the original Shader object in the Addressables bundle
// defaultlocalgroup_assets_all (properties, pass "Default" state, tags, keyword UNITY_UI_ALPHACLIP,
// names _ClipRect/_ParamTex/_TextureSampleAdd) and its D3D11 bytecode (disassembled with
// Recovery/tools/shader_dxbc_dump.py), written as an equivalent of Coffee.UIEffect's (MIT)
// UI-Effect-Shiny / ApplyShinyEffect; nothing was downloaded.
//
// Needs the real UIShiny mesh modifier: it packs TEXCOORD0 as x = packed uv, y = packed
// (normalized position along the shine, row in _ParamTex), 12 bits per component (4096 steps).
// _ParamTex row: (0.25) = location, width, softness, brightness; (0.75).x = gloss.
Shader "UI/Hidden/UI-Effect-Shiny"
{
    Properties
    {
        [PerRendererData] _MainTex ("Main Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255

        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0

        _ParamTex ("Parameter Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            #pragma multi_compile __ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
                half2 effectParam : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            sampler2D _ParamTex;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;

            // UIEffect packing: two 12-bit values in one float
            half2 UnpackToVec2(float value)
            {
                const int PACKER_STEP = 4096;
                const int PRECISION = PACKER_STEP - 1;
                half2 unpacked;
                unpacked.x = (value % PACKER_STEP) / PRECISION;
                unpacked.y = (floor(value / PACKER_STEP) % PACKER_STEP) / PRECISION;
                return unpacked;
            }

            half4 ApplyShinyEffect(half4 color, half2 shinyParam)
            {
                fixed4 param1 = tex2D(_ParamTex, float2(0.25, shinyParam.y));
                fixed4 param2 = tex2D(_ParamTex, float2(0.75, shinyParam.y));
                half location = param1.x * 2 - 0.5;
                fixed width = param1.y;
                fixed soft = param1.z;
                fixed brightness = param1.w;
                fixed gloss = param2.x;

                half normalized = 1 - saturate(abs((shinyParam.x - location) / width));
                half shinePower = smoothstep(0, soft * 2, normalized);
                half3 reflectColor = lerp(fixed3(1, 1, 1), color.rgb * 10, gloss);
                color.rgb += color.a * (shinePower / 2) * brightness * reflectColor;
                return color;
            }

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = UnityObjectToClipPos(v.vertex);
                OUT.texcoord = UnpackToVec2(v.texcoord.x);
                OUT.effectParam = UnpackToVec2(v.texcoord.y);
                OUT.color = v.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                half4 color = (tex2D(_MainTex, IN.texcoord) + _TextureSampleAdd) * IN.color;
                color.a *= UnityGet2DClipping(IN.worldPosition.xy, _ClipRect);

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return ApplyShinyEffect(color, IN.effectParam);
            }
            ENDCG
        }
    }
}
