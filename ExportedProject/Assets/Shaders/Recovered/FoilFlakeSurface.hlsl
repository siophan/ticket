// [recovered] Shader Graphs/FoilFlake: scratched-off coating flakes (particles). Lit with emission and
// a sharp glint toward a fixed "lip" light direction, so flakes sparkle as they tumble.
void RecoveredSurface(Varyings input, float3 positionWS, float3 positionOS, half3 viewDirWS, inout SurfaceData s)
{
    half3 n = normalize(input.normalWS);
    half3 l = normalize(_LipLightDirection.xyz);
    half3 h = normalize(l + viewDirWS);
    half glint = pow(saturate(abs(dot(n, h))), _GlintPower) * _GlintStrength;
    s.emission = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, input.uv).rgb * _EmissionColor.rgb
               + glint * s.albedo;
}
