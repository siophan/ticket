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
		private float cardGap = 10f; // [recovered]

		private IInputService inputService;

		private IUpgradesService upgradesService;

		private GameStateMachine gameStateMachine;

		private ICameraService cameraService;

		private CameraDepthOfField depthOfField;

		private UpgradeNodeView hoveredNode;

		private bool isRootCardShown;

		private UpgradeBoardGuide guide;

		// [recovered]
		public UpgradeBoardGuide Guide => guide ? guide : (guide = GetComponent<UpgradeBoardGuide>());

		// [recovered]
		public int NodeCount => nodes.Length;

		[Inject]
		private void Construct(IInputService inputService, IUpgradesService upgradesService, GameStateMachine gameStateMachine, ICameraService cameraService)
		{
			// [recovered]
			this.inputService = inputService;
			this.upgradesService = upgradesService;
			this.gameStateMachine = gameStateMachine;
			this.cameraService = cameraService;
			depthOfField = cameraService.MainCamera.DepthOfField;
		}

		public void Close()
		{
			// [recovered] closing is refused while the guide is shown
			if (!Guide.IsShown)
			{
				Hide();
			}
			else
			{
				Guide.Refuse();
			}
		}

		public UpgradeNodeView FindNode(UpgradeRank rank)
		{
			// [recovered]
			for (int i = 0; i < nodes.Length; i++)
			{
				if (nodes[i].Rank.Id == rank.Id && nodes[i].Rank.Level == rank.Level)
				{
					return nodes[i];
				}
			}
			return null;
		}

		protected override void OnShow()
		{
			// [recovered]
			inputService.DisablePlayerInput();
			depthOfField.Show(this);
			cameraService.CoverView(this);
			Subscribe();
			Refresh();
		}

		protected override void OnHide()
		{
			// [recovered] player input comes back only if the game is still in the level loop
			Unsubscribe();
			hoveredNode = null;
			isRootCardShown = false;
			card.HideNow();
			depthOfField.Hide(this);
			cameraService.UncoverView(this);
			if (gameStateMachine.CurrentState is LevelLoopState)
			{
				inputService.EnablePlayerInput();
			}
		}

		protected override void OnDestroy()
		{
			// [recovered]
			base.OnDestroy();
			Unsubscribe();
		}

		private void Subscribe()
		{
			// [recovered]
			Unsubscribe();
			GameScripts.Currency.Common.Currency.OnCurrencyChanged += RefreshAffordability;
			upgradesService.OnPurchased += RefreshAfterPurchase;
			rootNode.OnHoverStarted += ShowRootCard;
			rootNode.OnHoverEnded += HideRootCard;
			foreach (UpgradeNodeView node in nodes)
			{
				node.OnHoverStarted += ShowNodeCard;
				node.OnHoverEnded += HideNodeCard;
			}
		}

		private void Unsubscribe()
		{
			// [recovered]
			GameScripts.Currency.Common.Currency.OnCurrencyChanged -= RefreshAffordability;
			if (upgradesService != null)
			{
				upgradesService.OnPurchased -= RefreshAfterPurchase;
			}
			rootNode.OnHoverStarted -= ShowRootCard;
			rootNode.OnHoverEnded -= HideRootCard;
			foreach (UpgradeNodeView node in nodes)
			{
				node.OnHoverStarted -= ShowNodeCard;
				node.OnHoverEnded -= HideNodeCard;
			}
		}

		private void Refresh()
		{
			// [recovered]
			foreach (UpgradeNodeView node in nodes)
			{
				node.Refresh();
			}
			foreach (UpgradeConnectorView connector in connectors)
			{
				connector.Refresh();
			}
			progress.Show(CountOwnedNodes(), nodes.Length);
		}

		private void RefreshAffordability(GameScripts.Currency.Common.Currency currency)
		{
			// [recovered]
			foreach (UpgradeNodeView node in nodes)
			{
				node.RefreshAffordability();
			}
			card.RefreshPrice();
		}

		private void RefreshAfterPurchase(UpgradeRank rank)
		{
			// [recovered]
			Refresh();
			if (hoveredNode)
			{
				ShowNodeCard(hoveredNode);
			}
		}

		private void ShowNodeCard(UpgradeNodeView node)
		{
			// [recovered]
			hoveredNode = node;
			isRootCardShown = false;
			card.ShowNode(node.Rank);
			PlaceCardBeside(node.RectTransform);
		}

		private void HideNodeCard(UpgradeNodeView node)
		{
			// [recovered]
			if (hoveredNode == node)
			{
				hoveredNode = null;
				card.Hide();
			}
		}

		private void ShowRootCard(UpgradeRootNodeView root)
		{
			// [recovered]
			hoveredNode = null;
			isRootCardShown = true;
			card.ShowBoardRoot();
			PlaceCardBeside(root.RectTransform);
		}

		private void HideRootCard(UpgradeRootNodeView root)
		{
			// [recovered]
			if (isRootCardShown)
			{
				isRootCardShown = false;
				card.Hide();
			}
		}

		private void PlaceCardBeside(RectTransform node)
		{
			// [recovered] the card goes on the side of the node facing the board centre, cardGap away, clamped vertically
			RectTransform cardRect = card.RectTransform;
			RectTransform parent = (RectTransform)cardRect.parent;
			Vector3 nodeCenter = parent.InverseTransformPoint(node.TransformPoint(node.rect.center));
			float halfNodeWidth = node.rect.width * 0.5f;
			Rect parentRect = parent.rect;
			bool isNodeOnLeft = parentRect.x + parentRect.width * 0.5f > nodeCenter.x;
			cardRect.pivot = new Vector2(isNodeOnLeft ? 0f : 1f, 0.5f);
			float offsetX = isNodeOnLeft ? (cardGap + halfNodeWidth) : (0f - halfNodeWidth - cardGap);
			float halfCardHeight = cardRect.rect.height * 0.5f;
			float minY = halfCardHeight + parent.rect.y;
			float maxY = parent.rect.height + parent.rect.y - halfCardHeight;
			float y = minY > nodeCenter.y ? minY : Mathf.Min(maxY, nodeCenter.y);
			float x = nodeCenter.x + offsetX;
			cardRect.anchoredPosition = new Vector2(x, y) - GetAnchorReferencePoint(cardRect, parent);
		}

		private static Vector2 GetAnchorReferencePoint(RectTransform child, RectTransform parent)
		{
			// [recovered]
			Vector2 anchor = (child.anchorMin + child.anchorMax) * 0.5f;
			Rect rect = parent.rect;
			return new Vector2(rect.x + rect.width * anchor.x, rect.y + rect.height * anchor.y);
		}

		public int CountOwnedNodes()
		{
			// [recovered]
			int count = 0;
			foreach (UpgradeNodeView node in nodes)
			{
				if (node.State == UpgradeRankState.Owned)
				{
					count++;
				}
			}
			return count;
		}
	}
}
