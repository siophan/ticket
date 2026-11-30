using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Rendering
{
	[CreateAssetMenu(fileName = "BrightnessConfig", menuName = "Configs/BrightnessConfig")]
	public class BrightnessConfig : ScriptableObject, IConfig
	{
		[field: SerializeField]
		public float DarkestExponent { get; private set; }

		[field: SerializeField]
		public float BrightestExponent { get; private set; }

		public float GetExponent(float sliderPosition)
		{
			return 0f;
		}
	}
}
