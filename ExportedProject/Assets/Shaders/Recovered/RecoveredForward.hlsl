// [recovered] Shared forward fragment for the hand-rebuilt versions of the game's Shader Graph shaders.
// The pass reuses URP's LitForwardPass (vertex, Varyings, InputData, GI) and only swaps the fragment
// so each shader can adjust SurfaceData after URP's standard Lit sampling:
//
//   void RecoveredSurface(Varyings input, float3 positionWS, float3 positionOS, half3 viewDirWS,
//                         inout SurfaceData s)
//
// defined in <Name>Surface.hlsl before this file is included.
#ifndef RECOVERED_FORWARD_INCLUDED
#define RECOVERED_FORWARD_INCLUDED

#ifdef RECOVERED_SURFACE_OFFSET
// Overlay layers (scratch coating, shine) reuse the ticket mesh and lift it off the card by
// _SurfaceOffset along the normal so they do not z-fight with it.
Varyings RecoveredVertex(Attributes input)
{
    input.positionOS.xyz += input.normalOS * _SurfaceOffset;
    return LitPassVertex(input);
}
#endif

void RecoveredFragment(
    Varyings input
    , out half4 outColor : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

    SurfaceData surfaceData;
    InitializeStandardLitSurfaceData(input.uv, surfaceData);

    float3 positionWS = input.positionWS;
    float3 positionOS = TransformWorldToObject(positionWS);
    half3 viewDirWS = GetWorldSpaceNormalizeViewDir(positionWS);
    RecoveredSurface(input, positionWS, positionOS, viewDirWS, surfaceData);

#ifdef LOD_FADE_CROSSFADE
    LODFadeCrossFade(input.positionCS);
#endif

    InputData inputData;
    InitializeInputData(input, surfaceData.normalTS, inputData);
    SETUP_DEBUG_TEXTURE_DATA(inputData, UNDO_TRANSFORM_TEX(input.uv, _BaseMap));

#if defined(_DBUFFER)
    ApplyDecalToSurfaceData(input.positionCS, surfaceData, inputData);
#endif

    InitializeBakedGIData(input, inputData);

    half4 color = UniversalFragmentPBR(inputData, surfaceData);
    color.rgb = MixFog(color.rgb, inputData.fogCoord);
    color.a = OutputAlpha(color.a, IsSurfaceTypeTransparent());
    outColor = color;

#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}

#endif
