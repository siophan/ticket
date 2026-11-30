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
		private void Construct(IAudioService audioService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void PlayOpen()
		{
		}

		private void PlayClose()
		{
		}

		private void Play(SoundId sound)
		{
		}
	}
}
