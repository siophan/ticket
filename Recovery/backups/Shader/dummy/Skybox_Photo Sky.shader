Shader "Skybox/Photo Sky" {
	Properties {
		[NoScaleOffset] _SkyTexture ("Sky photo (polar, zenith at the centre)", 2D) = "black" {}
		_SkyTint ("Sky tint", Vector) = (1,1,1,1)
		_SkyBrightness ("Sky brightness", Float) = 1
		_CapZenithAngle ("Zenith angle at the photo's edge", Range(10, 180)) = 120
		_Rotation ("Rotation", Range(-180, 180)) = 0
		_SunRadius ("Sun angular radius", Float) = 0.27
		_SunDisk ("Sun disk brightness", Float) = 1
		_SunAureole ("Sun glow", Float) = 0.04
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
}