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
		private LocalizedString savedLabel;

		[SerializeField]
		private float labelFadeDuration;

		private SaveGameService saveGameService;

		private LocalizedString saveLabel;

		private Sequence labelChange;

		[Inject]
		private void Construct(SaveGameService saveGameService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Save()
		{
		}

		private void ShowSavedLabel()
		{
		}

		private void ShowSaveLabelNow()
		{
		}
	}
}
