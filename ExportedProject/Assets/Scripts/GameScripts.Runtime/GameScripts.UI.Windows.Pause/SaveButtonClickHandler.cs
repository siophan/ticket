using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.SaveGameService;
using GameScripts.UI.Buttons;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace GameScripts.UI.Windows.Pause
{
	public class SaveButtonClickHandler : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private BaseButton button;

		[SerializeField]
		private LocalizeStringEvent label;

		[SerializeField]
		private CanvasGroup labelFade;

		[SerializeField]
		private LocalizedString savedLabel = new LocalizedString();

		[SerializeField]
		private float labelFadeDuration = 0.12f;

		private SaveGameService saveGameService;

		private LocalizedString saveLabel;

		private Sequence labelChange;

		[Inject]
		private void Construct(SaveGameService saveGameService) // [recovered]
		{
			this.saveGameService = saveGameService;
		}

		private void OnEnable() // [recovered]
		{
			button.OnClickUp += Save;
		}

		private void OnDisable() // [recovered]
		{
			button.OnClickUp -= Save;
			ShowSaveLabelNow();
		}

		private void Save() // [recovered]
		{
			saveGameService.SaveAll();
			ShowSavedLabel();
		}

		private void ShowSavedLabel() // [recovered]
		{
			if (saveLabel == null)
			{
				saveLabel = label.StringReference;
			}
			if (labelChange != null)
			{
				labelChange.Kill();
			}
			labelChange = DOTween.Sequence().SetUpdate(true).SetLink(gameObject)
				.Append(labelFade.DOFade(0f, labelFadeDuration))
				.AppendCallback(() => label.StringReference = savedLabel)
				.Append(labelFade.DOFade(1f, labelFadeDuration));
		}

		private void ShowSaveLabelNow() // [recovered]
		{
			if (labelChange != null)
			{
				labelChange.Kill();
			}
			labelChange = null;
			labelFade.alpha = 1f;
			if (saveLabel != null)
			{
				label.StringReference = saveLabel;
			}
		}
	}
}
