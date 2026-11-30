using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Upgrades;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeConnectorView : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private Graphic line;

		[SerializeField]
		private Color litColor = Color.white; // [recovered] ctor loads a static (1,1,1,1) colour

		[SerializeField]
		private Color dimColor = Color.gray; // [recovered]

		[SerializeField]
		private float lightUpDuration = 0.3f; // [recovered]

		private IUpgradesService upgradesService;

		private Tween recolor;

		private bool isRefreshed;

		[field: SerializeField]
		public UpgradeRank Target { get; private set; }

		[Inject]
		private void Construct(IUpgradesService upgradesService)
		{
			// [recovered]
			this.upgradesService = upgradesService;
		}

		private void OnDestroy()
		{
			// [recovered]
			if (recolor != null)
			{
				recolor.Kill();
			}
		}

		public void Refresh()
		{
			// [recovered] lit when the target rank is Owned or OnSale
			Color color = upgradesService.GetState(Target) <= UpgradeRankState.OnSale ? litColor : dimColor;
			if (recolor != null)
			{
				recolor.Kill();
			}
			if (!isRefreshed)
			{
				line.color = color;
				isRefreshed = true;
			}
			else
			{
				recolor = line.DOColor(color, lightUpDuration).SetUpdate(true);
				isRefreshed = true;
			}
		}
	}
}
