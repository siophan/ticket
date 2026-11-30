using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Rendering
{
	[CreateAssetMenu(fileName = "BrightnessConfig", menuName = "Configs/BrightnessConfig")]
	public class BrightnessConfig : ScriptableObject, IConfig
	{
		// [recovered] initializers from the Cpp2IL .ctor
		[field: SerializeField]
		public float DarkestExponent { get; private set; } = 1.4f;

		[field: SerializeField]
		public float BrightestExponent { get; private set; } = 0.6f;

		// [recovered] lower half of the slider goes darkest -> 1, upper half 1 -> brightest
		public float GetExponent(float sliderPosition)
		{
			if (sliderPosition < 0.5f)
			{
				return Mathf.Lerp(DarkestExponent, 1f, sliderPosition * 2f);
			}
			return Mathf.Lerp(1f, BrightestExponent, (sliderPosition - 0.5f) * 2f);
		}
	}
}
