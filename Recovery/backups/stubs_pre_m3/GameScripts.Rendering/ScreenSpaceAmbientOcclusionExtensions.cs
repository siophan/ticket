using System.Reflection;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	public static class ScreenSpaceAmbientOcclusionExtensions
	{
		private static readonly FieldInfo SettingsField;

		private static readonly FieldInfo IntensityField;

		public static float GetIntensity(this ScreenSpaceAmbientOcclusion occlusion)
		{
			return 0f;
		}

		public static void SetIntensity(this ScreenSpaceAmbientOcclusion occlusion, float intensity)
		{
		}
	}
}
