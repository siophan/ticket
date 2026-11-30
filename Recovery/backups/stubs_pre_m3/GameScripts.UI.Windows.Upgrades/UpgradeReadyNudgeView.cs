using DG.Tweening;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.AudioService;
using GameScripts.UI.Common;
using GameScripts.Upgrades;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Windows.Upgrades
{
	public class UpgradeReadyNudgeView : UIPanel, IInjectable
	{
		[SerializeField]
		private TMP_Text count;

		[SerializeField]
		private AttractAnimation countPunch;

		[SerializeField]
		private CanvasGroup glow;

		[SerializeField]
		private float glowDimOpacity;

		[SerializeField]
		private float glowBrightOpacity;

		[SerializeField]
		[Unit(Units.Second)]
		private float glowPulseDuration;

		private IUpgradesService upgradesService;

		private IAudioService audioService;

		private Tween glowPulse;

		private int shownCount;

		[Inject]
		private void Construct(IUpgradesService upgradesService, IAudioService audioService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void RefreshOnBalanceChange(GameScripts.Currency.Common.Currency currency)
		{
		}

		private void RefreshOnPurchase(UpgradeRank rank)
		{
		}

		private void Refresh()
		{
		}

		private void ShowNudge()
		{
		}

		private void HideNudge()
		{
		}
	}
}
