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
		private void Construct(IInputService inputService)
		{
		}

		private void Update()
		{
		}

		public void SetText(string text)
		{
		}

		public void Show(string text)
		{
		}

		public override void Show(float duration)
		{
		}

		public override void ShowNow()
		{
		}

		private void StartAutoHide()
		{
		}
	}
}
