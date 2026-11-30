using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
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
		private SoundId sound;

		[SerializeField]
		private bool playsForMouse;

		private IAudioService audioService;

		private bool IsUsable => false;

		[Inject]
		private void Construct(IAudioService audioService)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnSelect(BaseEventData eventData)
		{
		}

		private void Play()
		{
		}
	}
}
