Shader "Shader Graphs/ScratchCoating" {
	Properties {
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		_BaseColor ("Base Color", Vector) = (1,1,1,1)
		_Metallic ("Metallic", Range(0, 1)) = 0.6
		_Smoothness ("Smoothness", Range(0, 1)) = 0.45
		[NoScaleOffset] _ScratchMask ("Scratch Mask", 2D) = "black" {}
		_FoilRect ("Foil Rect", Vector) = (0,0,1,1)
		_Dissolve ("Dissolve", Range(0, 1)) = 0
		_ChipScale ("Chip Scale", Float) = 45
		_ChipStrength ("Chip Strength", Range(0, 1)) = 0.55
		_GrainScale ("Grain Scale", Float) = 350
		_GrainStrength ("Grain Strength", Range(0, 1)) = 0.12
		_BevelSoftness ("Bevel Softness", Range(0.001, 0.5)) = 0.15
		_BevelStep ("Bevel Step", Float) = 1.5
		_BevelStrength ("Bevel Strength", Float) = 0.8
		_EdgeDarkening ("Edge Darkening", Range(0, 1)) = 0.35
		[HDR] _LipColor ("Lip Color", Vector) = (0.8,0.688,0.44,1)
		_LipLightDirection ("Lip Light Direction", Vector) = (-0.45,0.75,0.5,0)
		_LipGlintPower ("Lip Glint Power", Float) = 6
		_DissolveGlow ("Dissolve Glow", Float) = 1.5
		_SurfaceOffset ("Surface Offset", Float) = 0.0004
		[NoScaleOffset] _MotifMap ("Motif Map", 2D) = "black" {}
		_MotifRelief ("Motif Relief", Float) = 1.2
		_MotifMetallic ("Motif Metallic", Range(0, 1)) = 0.85
		_MotifSmoothness ("Motif Smoothness", Range(0, 1)) = 0.6
		_EdgeShadow ("Edge Shadow", Range(0, 1)) = 0.42
		_EdgeOcclusion ("Edge Occlusion", Range(0, 1)) = 0.18
		_EdgeShadowLength ("Edge Shadow Length", Float) = 0.017
		_MotifGlint ("Motif Glint", Float) = 0.85
		_MotifGlintPower ("Motif Glint Power", Float) = 14
		_ReliefShade ("Relief Shade", Float) = 0.55
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}