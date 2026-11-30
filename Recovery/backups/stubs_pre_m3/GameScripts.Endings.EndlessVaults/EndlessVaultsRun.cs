using GameScripts.Audio;
using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Endings.EndlessVaults
{
	public class EndlessVaultsRun : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Volume blur;

		[SerializeField]
		[Unit(Units.Degree)]
		private float widening;

		private EndlessVaultsConfig config;

		private IAudioService audioService;

		private Vector3 middleLinePoint;

		private Vector3 direction;

		private float startSpeed;

		private float elapsed;

		private SoundHandle wind;

		private bool isWindDying;

		public bool IsStarted { get; private set; }

		public Player Runner { get; private set; }

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IAudioService audioService)
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		public void StartRun(Player player, Vector3 middleLinePoint, Vector3 direction)
		{
		}

		public void StopRun()
		{
		}

		private static void LetGoOf(Player player)
		{
		}

		private void RunOn()
		{
		}

		private void BlowWind(float volumeScale)
		{
		}

		private Vector3 OffMiddleLine()
		{
			return default;
		}
	}
}
