using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.UI.Popups;
using GameScripts.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.Endings
{
	public class DemoEndPopup : UIPopup
	{
		[SerializeField]
		private TMP_Text countLine;

		[SerializeField]
		private LocalizedString countLineFormat;

		[SerializeField]
		private TMP_Text upgradesLine;

		[SerializeField]
		private LocalizedString upgradesLineFormat;

		private CameraDepthOfField depthOfField;

		private int fullGameUpgradeCount;

		[Inject]
		private void Construct(ICameraService cameraService, IConfigsProvider configsProvider)
		{
		}

		public void Show(int clearedCount, int leftCount)
		{
		}

		protected override void OnShow()
		{
		}

		protected override void OnHide()
		{
		}

		private static int CountFullGameUpgrades(UpgradesConfig config)
		{
			return 0;
		}
	}
}
