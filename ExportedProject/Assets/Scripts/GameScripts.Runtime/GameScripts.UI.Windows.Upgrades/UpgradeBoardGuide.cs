using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.VibrationsService;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using GameScripts.Utilities.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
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
		private LocalizedString holdToBuyFormat = new LocalizedString(); // [recovered]

		private IAudioService audioService;

		private IVibrationsService vibrationsService;

		private IInputService inputService;

		private UpgradesConfig upgradesConfig;

		private UpgradeBoard board;

		private UpgradeBoardPages pages;

		private UpgradeNodeView node;

		public bool IsShown { get; private set; }

		// [recovered]
		private UpgradeBoard Board => board ? board : (board = GetComponent<UpgradeBoard>());

		// [recovered]
		private UpgradeBoardPages Pages => pages ? pages : (pages = GetComponent<UpgradeBoardPages>());

		[Inject]
		private void Construct(IAudioService audioService, IVibrationsService vibrationsService, IInputService inputService, IConfigsProvider configsProvider)
		{
			// [recovered]
			this.audioService = audioService;
			this.vibrationsService = vibrationsService;
			this.inputService = inputService;
			upgradesConfig = configsProvider.GetConfig<UpgradesConfig>();
		}

		private void OnDestroy()
		{
			// [recovered]
			spotlight.OnPressedOutsideLight -= Refuse;
		}

		private void Update()
		{
			// [recovered]
			if (IsShown && inputService.IsUsingGamepad)
			{
				KeepFocusOnNode();
			}
		}

		public void Show(UpgradeRank rank)
		{
			// [recovered] spotlights the node of the given rank and locks gamepad focus on it until hidden
			UpgradeNodeView target = Board.FindNode(rank);
			if (node && node != target)
			{
				node.ReleaseFocus();
			}
			node = target;
			IsShown = true;
			Pages.ShowUpgradesPage();
			spotlight.Show(node.RectTransform);
			prompt.Show(holdToBuyFormat.GetLocalizedStringOrEmpty(upgradesConfig.GetRank(rank).Title.GetLocalizedStringOrEmpty()));
			node.HoldFocus();
			spotlight.OnPressedOutsideLight -= Refuse;
			spotlight.OnPressedOutsideLight += Refuse;
			if (inputService.IsUsingGamepad)
			{
				KeepFocusOnNode();
			}
		}

		public void Hide()
		{
			// [recovered]
			if (IsShown)
			{
				LetGo();
				spotlight.Hide();
				prompt.Hide();
			}
		}

		public void HideNow()
		{
			// [recovered]
			if (IsShown)
			{
				LetGo();
				spotlight.HideNow();
				prompt.HideNow();
			}
		}

		public void Refuse()
		{
			// [recovered]
			audioService.PlayAtListener(SoundId.Error, 1f);
			vibrationsService.TriggerFailure();
		}

		private void LetGo()
		{
			// [recovered]
			IsShown = false;
			spotlight.OnPressedOutsideLight -= Refuse;
			node.ReleaseFocus();
			node = null;
		}

		private void KeepFocusOnNode()
		{
			// [recovered]
			if (EventSystem.current && EventSystem.current.currentSelectedGameObject != node.gameObject)
			{
				EventSystem.current.SetSelectedGameObject(node.gameObject);
			}
		}
	}
}
