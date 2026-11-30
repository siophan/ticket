// [recovered] Shader Graphs/ScratchCoating: the scratch-off foil drawn over a ticket's play area.
// The coating mesh is the ticket mesh itself, pushed _SurfaceOffset toward the viewer; it only exists
// inside _FoilRect (centre.xy, size.xy in the ticket mesh's object space, set by ScratchSurface).
// _ScratchMask (R: 0 = intact, 1 = scratched) is painted by ScratchSurface; _Dissolve (0..1) removes
// what is left when the ticket is revealed, with a glowing rim.
float RecoveredHash(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

float RecoveredValueNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(RecoveredHash(i), RecoveredHash(i + float2(1, 0)), u.x),
                lerp(RecoveredHash(i + float2(0, 1)), RecoveredHash(i + float2(1, 1)), u.x), u.y);
}

void RecoveredSurface(Varyings input, float3 positionWS, float3 positionOS, half3 viewDirWS, inout SurfaceData s)
{
    float2 size = max(abs(_FoilRect.zw), 1e-5);
    float2 foilUV = (positionOS.xy - _FoilRect.xy) / size + 0.5;
    clip(0.5 - max(abs(foilUV.x - 0.5), abs(foilUV.y - 0.5)));

    half scratched = SAMPLE_TEXTURE2D(_ScratchMask, sampler_ScratchMask, foilUV).r;
    half chips = RecoveredValueNoise(foilUV * _ChipScale);
    half coverage = (1.0 - scratched) * (1.0 - _ChipStrength * 0.25 * chips);
    half dissolveNoise = RecoveredValueNoise(foilUV * 18.0) * 0.7 + chips * 0.3;
    half alive = dissolveNoise - _Dissolve * 1.05;
    clip(min(coverage - 0.5, alive));

    half grain = RecoveredValueNoise(foilUV * _GrainScale);
    half motif = SAMPLE_TEXTURE2D(_MotifMap, sampler_MotifMap, foilUV).r;
    half edge = saturate(scratched * 2.0);   // darker where the coating is already worn

    s.albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, foilUV).rgb * _BaseColor.rgb;
    s.albedo *= 1.0 - _EdgeDarkening * edge - _GrainStrength * (grain - 0.5);
    s.albedo = lerp(s.albedo, s.albedo * (1.0 + _ReliefShade * 0.5), motif);
    s.metallic = lerp(_Metallic, _MotifMetallic, motif);
    s.smoothness = lerp(_Smoothness, _MotifSmoothness, motif) * (1.0 - _GrainStrength * grain);

    half3 n = normalize(input.normalWS);
    half3 h = normalize(normalize(_LipLightDirection.xyz) + viewDirWS);
    half glint = pow(saturate(dot(n, h)), _MotifGlintPower) * _MotifGlint * motif;
    half rim = saturate(1.0 - alive * 12.0) * step(0.001, _Dissolve);
    s.emission += glint * _LipColor.rgb + rim * _DissolveGlow * _LipColor.rgb;
    s.alpha = 1.0;
}
