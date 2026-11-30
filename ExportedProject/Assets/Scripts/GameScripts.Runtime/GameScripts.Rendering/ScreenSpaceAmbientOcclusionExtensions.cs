using System.Reflection;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Rendering
{
	public static class ScreenSpaceAmbientOcclusionExtensions
	{
		// [recovered] static initializers from the Cpp2IL .cctor (BindingFlags 36 = Instance | NonPublic)
		private static readonly FieldInfo SettingsField = typeof(ScreenSpaceAmbientOcclusion).GetField("m_Settings", BindingFlags.Instance | BindingFlags.NonPublic);

		private static readonly FieldInfo IntensityField = SettingsField.FieldType.GetField("Intensity", BindingFlags.Instance | BindingFlags.NonPublic);

		// [recovered]
		public static float GetIntensity(this ScreenSpaceAmbientOcclusion occlusion)
		{
			return (float)IntensityField.GetValue(SettingsField.GetValue(occlusion));
		}

		// [recovered] the settings object is a class, so writing its field is enough
		public static void SetIntensity(this ScreenSpaceAmbientOcclusion occlusion, float intensity)
		{
			IntensityField.SetValue(SettingsField.GetValue(occlusion), intensity);
		}
	}
}
