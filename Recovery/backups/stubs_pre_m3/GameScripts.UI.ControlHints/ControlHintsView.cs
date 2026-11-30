using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.UI.ControlHints
{
	public class ControlHintsView : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private ControlHintView[] hints;

		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		[Unit(Units.Second)]
		private float settingFadeDuration;

		private ISettingsService settingsService;

		private bool IsShownBySetting => false;

		[Inject]
		private void Construct(ISettingsService settingsService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void ShowHint(ControlHintId id)
		{
		}

		public void HideHint(ControlHintId id)
		{
		}

		public void HideAllNow()
		{
		}

		private void FollowControlHintsSetting(SettingId id)
		{
		}

		private ControlHintView GetHint(ControlHintId id)
		{
			return null;
		}
	}
}
