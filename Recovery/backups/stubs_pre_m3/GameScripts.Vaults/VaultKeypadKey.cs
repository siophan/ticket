using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class VaultKeypadKey : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Transform cap;

		[SerializeField]
		private float pressDepth;

		[SerializeField]
		private float pressDuration;

		[SerializeField]
		private float releaseDuration;

		private IAudioService audioService;

		private VaultKeypad keypad;

		private Vector3 capRestPosition;

		private Sequence press;

		[field: SerializeField]
		public VaultKeypadKeyId Id { get; private set; }

		public bool IsPressable => false;

		[Inject]
		private void Construct(IAudioService audioService)
		{
		}

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void Press()
		{
		}

		private void SinkCap()
		{
		}
	}
}
