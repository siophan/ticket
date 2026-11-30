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
		private Color litColor;

		[SerializeField]
		private Color dimColor;

		[SerializeField]
		private float lightUpDuration;

		private IUpgradesService upgradesService;

		private Tween recolor;

		private bool isRefreshed;

		[field: SerializeField]
		public UpgradeRank Target { get; private set; }

		[Inject]
		private void Construct(IUpgradesService upgradesService)
		{
		}

		private void OnDestroy()
		{
		}

		public void Refresh()
		{
		}
	}
}
