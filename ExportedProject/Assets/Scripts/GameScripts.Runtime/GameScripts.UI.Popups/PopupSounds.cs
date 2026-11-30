using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.UI.Popups
{
	[DisallowMultipleComponent]
	public class PopupSounds : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private UIPopup popup;

		[SerializeField]
		private SoundId openSound;

		[SerializeField]
		private SoundId closeSound;

		private IAudioService audioService;

		private bool isOpenHeard;

		[Inject]
		private void Construct(IAudioService audioService) // [recovered]
		{
			this.audioService = audioService;
		}

		private void OnEnable() // [recovered]
		{
			popup.OnOpened += PlayOpen;
			popup.OnClosed += PlayClose;
		}

		private void OnDisable() // [recovered]
		{
			popup.OnOpened -= PlayOpen;
			popup.OnClosed -= PlayClose;
			isOpenHeard = false;
		}

		private void PlayOpen() // [recovered]
		{
			isOpenHeard = true;
			Play(openSound);
		}

		private void PlayClose() // [recovered]
		{
			if (isOpenHeard)
			{
				isOpenHeard = false;
				Play(closeSound);
			}
		}

		private void Play(SoundId sound) // [recovered] (IAudioService slot 8 = PlayAtListener)
		{
			if (sound != SoundId.None)
			{
				audioService.PlayAtListener(sound, 1f);
			}
		}
	}
}
