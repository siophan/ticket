using Unity.Mathematics;

namespace GameScripts.PaperDrape
{
	public struct PaperSheet
	{
		public float4x4 ModelToWorld;

		public float4x4 WorldToModel;

		public float3 SinkDirection;

		public float3 ColliderCenter;

		public float3 ColliderHalfSize;

		public quaternion ColliderRotation;

		public float ColliderBelowBack;

		public float ColliderAboveFront;

		public float2 NodeSpacing;

		public float Gravity;

		public float Curl;

		public int Slot;
	}
}
