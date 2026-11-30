using GameScripts.Core.Common;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.Utilities.Draw
{
	public class UniqueColorGenerator : MonoBehaviour, IInjectable
	{
		[SerializeField]
		[Range(0f, 1f)]
		private float saturation;

		[SerializeField]
		[Range(0f, 1f)]
		private float minBrightness;

		[SerializeField]
		[Range(0f, 1f)]
		private float maxBrightness;

		private IPlayerProgressService playerProgressService;

		private const float GoldenRatioConjugate = 0.618034f;

		private float Hue { get; set; }

		[Inject]
		private void Construct(IPlayerProgressService playerProgressService)
		{
		}

		public Color GetNextColor()
		{
			return default;
		}

		public void Clear()
		{
		}
	}
}
