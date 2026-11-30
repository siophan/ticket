using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.UI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	[DisallowMultipleComponent]
	public class HoverSound : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, ISelectHandler
	{
		[SerializeField]
		private Selectable control;

		[SerializeField]
		private SoundId sound = SoundId.MenuItemHovered;

		[SerializeField]
		private bool playsForMouse = true;

		private IAudioService audioService;

		private bool IsUsable // [recovered]
		{
			get
			{
				if (!control.IsInteractable())
				{
					return false;
				}
				if (control is BaseButton baseButton)
				{
					return baseButton.isInteractive;
				}
				return true;
			}
		}

		[Inject]
		private void Construct(IAudioService audioService) // [recovered]
		{
			this.audioService = audioService;
		}

		public void OnPointerEnter(PointerEventData eventData) // [recovered]
		{
			if (playsForMouse && eventData.delta != Vector2.zero)
			{
				Play();
			}
		}

		public void OnSelect(BaseEventData eventData) // [recovered]
		{
			if (eventData is AxisEventData)
			{
				Play();
			}
		}

		private void Play() // [recovered] (IAudioService slot 8 = PlayAtListener)
		{
			if (IsUsable)
			{
				audioService.PlayAtListener(sound, 1f);
			}
		}
	}
}
