// [recovered] Shader Graphs/PaperCard: Lit card stock. The graph's only extra input is a switch
// that takes metallic (R) and smoothness (A) from _MetallicGlossMap instead of the sliders.
void RecoveredSurface(Varyings input, float3 positionWS, float3 positionOS, half3 viewDirWS, inout SurfaceData s)
{
    half4 mg = SAMPLE_TEXTURE2D(_MetallicGlossMap, sampler_MetallicGlossMap, input.uv);
    s.metallic = lerp(_Metallic, mg.r, _UseMetallicGlossMap);
    s.smoothness = lerp(_Smoothness, mg.a, _UseMetallicGlossMap);
}
