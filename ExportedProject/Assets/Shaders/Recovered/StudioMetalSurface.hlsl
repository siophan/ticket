// [recovered] Shader Graphs/StudioMetal: polished metal (coins, trims) lit by a fake photo-studio
// environment (top/bottom gradient plus a large soft key light) so it reads well in dark rooms.
void RecoveredSurface(Varyings input, float3 positionWS, float3 positionOS, half3 viewDirWS, inout SurfaceData s)
{
    float2 uv = input.uv;
    s.metallic = _Metallic * SAMPLE_TEXTURE2D(_MetallicGlossMap, sampler_MetallicGlossMap, uv).r;
    s.smoothness = _Smoothness * (1.0 - SAMPLE_TEXTURE2D(_RoughnessMap, sampler_RoughnessMap, uv).r);
    s.occlusion = lerp(1.0, SAMPLE_TEXTURE2D(_OcclusionMap, sampler_OcclusionMap, uv).g, _OcclusionStrength);
    s.normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _BumpScale);

    half3 n = normalize(input.normalWS);
    half3 r = reflect(-viewDirWS, n);
    half3 env = lerp(_StudioBottomColor.rgb, _StudioTopColor.rgb, saturate(r.y * 0.5 + 0.5));
    half cosKey = cos(radians(_StudioKeySize * 0.5));
    half key = smoothstep(cosKey, 1.0, dot(r, normalize(_StudioKeyDirection.xyz)));
    env += key * _StudioKeyColor.rgb;
    half3 spec = lerp(s.albedo, 1.0.xxx, _HighlightWhitening * key);
    s.emission += env * spec * s.metallic * s.smoothness * s.occlusion * 0.6;
}
