using GameScripts.Core.Common;
using GameScripts.Players;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Endings.WallsAreATicket
{
	public class WallHolePull : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Volume blur;

		[SerializeField]
		[Unit(Units.Degree)]
		private float widening;

		[SerializeField]
		[Unit(Units.Meter)]
		private float approach;

		[SerializeField]
		[Unit(Units.Meter)]
		private float lookDepth;

		private WallsAreATicketConfig config;

		private IAudioService audioService;

		private Player pulled;

		private Transform eyesEnd;

		private Vector3 eyesStart;

		private float elapsed;

		public bool IsStarted { get; private set; }

		[Inject]
		private void Construct(IConfigsProvider configsProvider, IAudioService audioService)
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		public void StartPull(Player player, Transform eyesEnd)
		{
		}

		public void StopPull()
		{
		}

		private static void LetGoOf(Player player)
		{
		}

		private void PullOn()
		{
		}

		private Vector3 GetEyesAt(float pull)
		{
			return default;
		}
	}
}
