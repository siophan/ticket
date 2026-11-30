using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Currency.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.InputService;
using GameScripts.UI.Popups;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeBoard : UIPopup
	{
		[SerializeField]
		private UpgradeCardView card;

		[SerializeField]
		private UpgradeBoardProgressView progress;

		[SerializeField]
		private UpgradeRootNodeView rootNode;

		[SerializeField]
		private UpgradeNodeView[] nodes;

		[SerializeField]
		private UpgradeConnectorView[] connectors;

		[SerializeField]
		private float cardGap;

		private IInputService inputService;

		private IUpgradesService upgradesService;

		private GameStateMachine gameStateMachine;

		private ICameraService cameraService;

		private CameraDepthOfField depthOfField;

		private UpgradeNodeView hoveredNode;

		private bool isRootCardShown;

		private UpgradeBoardGuide guide;

		public UpgradeBoardGuide Guide => null;

		public int NodeCount => 0;

		[Inject]
		private void Construct(IInputService inputService, IUpgradesService upgradesService, GameStateMachine gameStateMachine, ICameraService cameraService)
		{
		}

		public void Close()
		{
		}

		public UpgradeNodeView FindNode(UpgradeRank rank)
		{
			return null;
		}

		protected override void OnShow()
		{
		}

		protected override void OnHide()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void Subscribe()
		{
		}

		private void Unsubscribe()
		{
		}

		private void Refresh()
		{
		}

		private void RefreshAffordability(GameScripts.Currency.Common.Currency currency)
		{
		}

		private void RefreshAfterPurchase(UpgradeRank rank)
		{
		}

		private void ShowNodeCard(UpgradeNodeView node)
		{
		}

		private void HideNodeCard(UpgradeNodeView node)
		{
		}

		private void ShowRootCard(UpgradeRootNodeView root)
		{
		}

		private void HideRootCard(UpgradeRootNodeView root)
		{
		}

		private void PlaceCardBeside(RectTransform node)
		{
		}

		private static Vector2 GetAnchorReferencePoint(RectTransform child, RectTransform parent)
		{
			return default;
		}

		public int CountOwnedNodes()
		{
			return 0;
		}
	}
}
