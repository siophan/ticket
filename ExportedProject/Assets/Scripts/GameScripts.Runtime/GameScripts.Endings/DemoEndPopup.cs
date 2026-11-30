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
		private LocalizedString countLineFormat = new LocalizedString();

		[SerializeField]
		private TMP_Text upgradesLine;

		[SerializeField]
		private LocalizedString upgradesLineFormat = new LocalizedString();

		private CameraDepthOfField depthOfField;

		private int fullGameUpgradeCount;

		// [recovered]
		[Inject]
		private void Construct(ICameraService cameraService, IConfigsProvider configsProvider)
		{
			depthOfField = cameraService.MainCamera.DepthOfField;
			fullGameUpgradeCount = CountFullGameUpgrades(configsProvider.GetConfig<UpgradesConfig>());
		}

		// [recovered]
		public void Show(int clearedCount, int leftCount)
		{
			countLine.text = countLineFormat.GetLocalizedString(clearedCount, leftCount);
			upgradesLine.text = upgradesLineFormat.GetLocalizedString(fullGameUpgradeCount);
			Show();
		}

		// [recovered]
		protected override void OnShow()
		{
			depthOfField.Show(this);
		}

		// [recovered]
		protected override void OnHide()
		{
			depthOfField.Hide(this);
		}

		// [recovered] ranks for sale that are not in the demo
		private static int CountFullGameUpgrades(UpgradesConfig config)
		{
			int count = 0;
			foreach (UpgradeConfig upgrade in config.Configs.Values)
			{
				for (int i = 0; i < upgrade.Ranks.Length; i++)
				{
					if (upgrade.Ranks[i].IsForSale && !upgrade.Ranks[i].IsInDemo)
					{
						count++;
					}
				}
			}
			return count;
		}
	}
}
