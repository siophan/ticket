using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	[DisallowMultipleComponent]
	public class ButtonClickSound : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private SoundId clickSound;

		[SerializeField]
		private SoundId inactiveClickSound;

		private IAudioService audioService;

		[Inject]
		private void Construct(IAudioService audioService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void PlayClick()
		{
		}

		private void PlayInactiveClick()
		{
		}
	}
}
