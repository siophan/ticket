using GameScripts.Core.Common;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.Utilities.Draw
{
	public class UniqueColorGenerator : MonoBehaviour, IInjectable
	{
		[SerializeField]
		[Range(0f, 1f)]
		private float saturation = 0.8f;

		[SerializeField]
		[Range(0f, 1f)]
		private float minBrightness = 0.5f;

		[SerializeField]
		[Range(0f, 1f)]
		private float maxBrightness = 1f;

		private IPlayerProgressService playerProgressService;

		private const float GoldenRatioConjugate = 0.618034f;

		private float Hue { get; set; }

		// [recovered]
		[Inject]
		private void Construct(IPlayerProgressService playerProgressService)
		{
			this.playerProgressService = playerProgressService;
		}

		// [recovered] golden-ratio hue walk
		public Color GetNextColor()
		{
			Hue = (Hue + GoldenRatioConjugate) % 1f;
			float value = Random.Range(minBrightness, maxBrightness);
			return Color.HSVToRGB(Hue, saturation, value);
		}

		// [recovered]
		public void Clear()
		{
			Hue = 0f;
		}
	}
}
