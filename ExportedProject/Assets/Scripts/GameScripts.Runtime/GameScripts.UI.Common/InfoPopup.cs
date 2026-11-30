using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class InfoPopup : CanvasGroupFader, IInjectable
	{
		[SerializeField]
		private TMP_Text text;

		[SerializeField]
		private bool hideWithClick;

		[SerializeField]
		private float autoHideDelay;

		private IInputService inputService;

		private Tween autoHideTween;

		[Inject]
		private void Construct(IInputService inputService) // [recovered]
		{
			this.inputService = inputService;
		}

		private void Update() // [recovered] (IInputService slot 5 = Pointer)
		{
			if (hideWithClick && inputService.Pointer.PointerDown)
			{
				Hide();
			}
		}

		public void SetText(string text) // [recovered]
		{
			this.text.text = text;
		}

		public void Show(string text) // [recovered] (StartAutoHide runs twice, as in the binary)
		{
			this.text.text = text;
			Show();
			StartAutoHide();
		}

		public override void Show(float duration) // [recovered]
		{
			base.Show(duration);
			StartAutoHide();
		}

		public override void ShowNow() // [recovered]
		{
			base.ShowNow();
			StartAutoHide();
		}

		private void StartAutoHide() // [recovered]
		{
			if (0f < autoHideDelay)
			{
				if (autoHideTween != null)
				{
					autoHideTween.Kill();
				}
				autoHideTween = DOVirtual.DelayedCall(autoHideDelay, Hide);
			}
		}
	}
}
