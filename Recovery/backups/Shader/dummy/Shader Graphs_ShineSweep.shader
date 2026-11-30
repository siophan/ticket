Shader "Shader Graphs/ShineSweep" {
	Properties {
		[NoScaleOffset] _BaseMap ("Base Map", 2D) = "white" {}
		_ShineLocation ("Shine Location", Range(0, 1)) = 0
		_ShineWidth ("Shine Width", Range(0.01, 1)) = 0.25
		_ShineSoftness ("Shine Softness", Range(0.01, 1)) = 1
		_ShineBrightness ("Shine Brightness", Range(0, 4)) = 0.6
		_ShineGloss ("Shine Gloss", Range(0, 1)) = 1
		_ShineRotation ("Shine Rotation", Range(-180, 180)) = 120
		_Aspect ("Aspect", Float) = 0.639
		[HDR] _ShineColor ("Shine Color", Vector) = (1,1,1,1)
		_SurfaceOffset ("Surface Offset", Float) = 0.0005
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