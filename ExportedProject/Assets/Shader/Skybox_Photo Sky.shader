// [recovered] Skybox/Photo Sky, rebuilt by hand from the original's property list.
// The sky photo is a polar (fisheye) image with the zenith at its centre; its edge is
// _CapZenithAngle degrees from the zenith. A sun disk and glow follow the main light.
Shader "Skybox/Photo Sky"
{
    Properties
    {
        [NoScaleOffset] _SkyTexture ("Sky photo (polar, zenith at the centre)", 2D) = "black" {}
        _SkyTint ("Sky tint", Color) = (1,1,1,1)
        _SkyBrightness ("Sky brightness", Float) = 1
        _CapZenithAngle ("Zenith angle at the photo's edge", Range(10, 180)) = 120
        _Rotation ("Rotation", Range(-180, 180)) = 0
        _SunRadius ("Sun angular radius", Float) = 0.27
        _SunDisk ("Sun disk brightness", Float) = 1
        _SunAureole ("Sun glow", Float) = 0.04
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_SkyTexture); SAMPLER(sampler_SkyTexture);
            CBUFFER_START(UnityPerMaterial)
                float4 _SkyTint;
                float _SkyBrightness, _CapZenithAngle, _Rotation, _SunRadius, _SunDisk, _SunAureole;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.dir = v.positionOS.xyz;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float zenith = degrees(acos(clamp(d.y, -1, 1)));
                float r = 0.5 * saturate(zenith / _CapZenithAngle);
                float az = atan2(d.z, d.x) + radians(_Rotation);
                float2 uv = 0.5 + r * float2(cos(az), sin(az));
                half3 col = SAMPLE_TEXTURE2D_LOD(_SkyTexture, sampler_SkyTexture, uv, 0).rgb * _SkyTint.rgb * _SkyBrightness;

                Light sun = GetMainLight();
                float cosAng = dot(d, normalize(sun.direction));
                float ang = degrees(acos(clamp(cosAng, -1, 1)));
                half disk = 1 - smoothstep(_SunRadius * 0.8, _SunRadius, ang);
                half glow = _SunAureole * 10 * exp(-ang * 0.1);
                col += sun.color * (disk * _SunDisk + glow);
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
