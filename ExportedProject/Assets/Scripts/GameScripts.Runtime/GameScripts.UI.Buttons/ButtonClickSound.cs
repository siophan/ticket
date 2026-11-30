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
		private SoundId clickSound = SoundId.ButtonClick; // [recovered] ctor

		[SerializeField]
		private SoundId inactiveClickSound = SoundId.Error; // [recovered] ctor

		private IAudioService audioService;

		[Inject]
		private void Construct(IAudioService audioService)
		{
			// [recovered]
			this.audioService = audioService;
		}

		private void OnEnable()
		{
			// [recovered]
			button.OnClickUp += PlayClick;
			button.OnClickUpInactive += PlayInactiveClick;
		}

		private void OnDisable()
		{
			// [recovered]
			button.OnClickUp -= PlayClick;
			button.OnClickUpInactive -= PlayInactiveClick;
		}

		private void PlayClick()
		{
			// [recovered] (interface slot 8 = PlayAtListener)
			audioService.PlayAtListener(clickSound, 1f);
		}

		private void PlayInactiveClick()
		{
			// [recovered]
			audioService.PlayAtListener(inactiveClickSound, 1f);
		}
	}
}
