using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.Services.LoadingCurtainService
{
	public class LoadingCurtain : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		private Loader loader;

		[SerializeField]
		private LoadingTicketStage ticketStage;

		private IInputService inputService;

		[Inject]
		private void Construct(IInputService inputService)
		{
		}

		private void OnDisable()
		{
		}

		public void Show()
		{
		}

		public void ShowNow()
		{
		}

		public void Hide()
		{
		}

		public void HideNow()
		{
		}

		private void FinishHiding()
		{
		}

		private void BlockScreensBehind()
		{
		}

		private void UnblockScreensBehind()
		{
		}
	}
}
