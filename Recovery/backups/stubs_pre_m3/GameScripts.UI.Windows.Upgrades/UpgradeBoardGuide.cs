using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.VibrationsService;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.Localization;

namespace GameScripts.UI.Windows.Upgrades
{
	[RequireComponent(typeof(UpgradeBoard))]
	[RequireComponent(typeof(UpgradeBoardPages))]
	public class UpgradeBoardGuide : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private SpotlightView spotlight;

		[SerializeField]
		private InteractionPromptView prompt;

		[SerializeField]
		private LocalizedString holdToBuyFormat;

		private IAudioService audioService;

		private IVibrationsService vibrationsService;

		private IInputService inputService;

		private UpgradesConfig upgradesConfig;

		private UpgradeBoard board;

		private UpgradeBoardPages pages;

		private UpgradeNodeView node;

		public bool IsShown { get; private set; }

		private UpgradeBoard Board => null;

		private UpgradeBoardPages Pages => null;

		[Inject]
		private void Construct(IAudioService audioService, IVibrationsService vibrationsService, IInputService inputService, IConfigsProvider configsProvider)
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		public void Show(UpgradeRank rank)
		{
		}

		public void Hide()
		{
		}

		public void HideNow()
		{
		}

		public void Refuse()
		{
		}

		private void LetGo()
		{
		}

		private void KeepFocusOnNode()
		{
		}
	}
}
