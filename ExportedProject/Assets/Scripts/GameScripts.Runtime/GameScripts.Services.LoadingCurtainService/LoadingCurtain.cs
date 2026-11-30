using DG.Tweening;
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

		// [recovered]
		[Inject]
		private void Construct(IInputService inputService)
		{
			this.inputService = inputService;
		}

		// [recovered]
		private void OnDisable()
		{
			loader.Stop();
		}

		// [recovered]
		public void Show()
		{
			DOTween.Kill(this);
			BlockScreensBehind();
			ticketStage.Show();
			canvasGroup.DOFade(1f, 0.2f).SetId(this).SetLink(gameObject);
			loader.Play();
		}

		// [recovered]
		public void ShowNow()
		{
			DOTween.Kill(this);
			canvasGroup.alpha = 1f;
			BlockScreensBehind();
			ticketStage.Show();
			loader.Play();
		}

		// [recovered]
		public void Hide()
		{
			DOTween.Kill(this);
			canvasGroup.DOFade(0f, 0.2f).SetId(this).SetLink(gameObject).OnComplete(FinishHiding);
			loader.Stop();
		}

		// [recovered]
		public void HideNow()
		{
			DOTween.Kill(this);
			canvasGroup.alpha = 0f;
			FinishHiding();
		}

		// [recovered]
		private void FinishHiding()
		{
			ticketStage.Hide();
			UnblockScreensBehind();
		}

		// [recovered]
		private void BlockScreensBehind()
		{
			canvasGroup.blocksRaycasts = true;
			inputService.DisableUINavigation();
		}

		// [recovered]
		private void UnblockScreensBehind()
		{
			canvasGroup.blocksRaycasts = false;
			inputService.EnableUINavigation();
		}
	}
}
