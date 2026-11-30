using GameScripts.Core.Common;
using GameScripts.Services.SettingsService;
using UnityEngine;

namespace GameScripts.UI.Windows
{
	public class HUDScale : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private RectTransform[] pieces;

		private ISettingsService settingsService;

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

		private void FollowHudScaleSetting(SettingId id)
		{
		}

		private void ApplyScale()
		{
		}
	}
}
