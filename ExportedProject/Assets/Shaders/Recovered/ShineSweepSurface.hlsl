// [recovered] Shader Graphs/ShineSweep: a soft diagonal band of light that ShineSweep.cs moves across a
// card by animating _ShineLocation (0..1). The band runs along _ShineRotation degrees; _Aspect keeps it
// straight on non-square cards.
void RecoveredSurface(Varyings input, float3 positionWS, float3 positionOS, half3 viewDirWS, inout SurfaceData s)
{
    float a = radians(_ShineRotation);
    float2 uv = input.uv - 0.5;
    uv.x *= _Aspect;
    float along = dot(uv, float2(cos(a), sin(a)));
    float span = 0.5 * (abs(cos(a)) * _Aspect + abs(sin(a))) + _ShineWidth;
    float center = lerp(-span, span, _ShineLocation);
    float d = abs(along - center) / max(_ShineWidth * 0.5, 1e-3);
    float band = 1.0 - smoothstep(1.0 - _ShineSoftness, 1.0, d);
    s.emission += band * _ShineBrightness * _ShineColor.rgb * lerp(1.0, s.albedo, 0.5);
    s.smoothness = lerp(s.smoothness, 1.0, band * _ShineGloss);
}
