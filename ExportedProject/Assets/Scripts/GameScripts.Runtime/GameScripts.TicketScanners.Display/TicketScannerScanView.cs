using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.TicketScanners.Common;
using GameScripts.TicketTiers;
using GameScripts.Tickets;
using GameScripts.UI.Common;
using GameScripts.UI.ProgressBars;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization.Settings;

namespace GameScripts.TicketScanners.Display
{
	public class TicketScannerScanView : UIPanel, IInjectable
	{
		[SerializeField]
		private TMP_Text tierText;

		[SerializeField]
		private Transform tierLetteringRoot;

		[SerializeField]
		private TicketScannerMultiplierReel reel;

		[SerializeField]
		private ProgressBar progressBar;

		private Tween fill;

		private IAssetsProvider assetsProvider;

		private TicketTiersConfig.TicketTierConfig shownTier;

		private CancellationTokenSource letteringLoad;

		private TicketTierLettering lettering;

		private string letteringAssetGuid;

		private string localizedTierName;

		// [recovered]
		[Inject]
		private void Construct(IAssetsProvider assetsProvider)
		{
			this.assetsProvider = assetsProvider;
		}

		// [recovered]
		private void LateUpdate()
		{
			UpdateLetteringOpacity();
		}

		// [recovered]
		private void OnDestroy()
		{
			fill?.Kill();
			CancelLetteringLoad();
			if (shownTier != null)
			{
				shownTier.DisplayName.StringChanged -= ShowTierName;
			}
		}

		// [recovered:inferred] TicketScannerMultiplierReel.Spin and StartFilling were inlined; the reel/wait split was
		// partly lost: the reel spins for at most reelSpinDuration and lands multiplierLockDuration before the scan ends.
		public void StartScan(float duration, TicketTiersConfig.TicketTierConfig tier, IReadOnlyList<TicketScannerConfig.ScanMultiplier> multipliers, int multiplierIndex, float multiplierLockDuration, float reelSpinDuration)
		{
			ShowTier(tier);
			float available = Mathf.Max(0f, duration - multiplierLockDuration);
			float spinDuration = Mathf.Min(reelSpinDuration, available);
			reel.Spin(multipliers, multiplierIndex, available - spinDuration, spinDuration);
			StartFilling(duration);
		}

		// [recovered]
		public void Show()
		{
			ShowRoot();
		}

		// [recovered]
		public void Hide()
		{
			HideRoot();
		}

		// [recovered] CancelLetteringLoad inlined.
		private void ShowTier(TicketTiersConfig.TicketTierConfig tier)
		{
			CancelLetteringLoad();
			if (shownTier != null)
			{
				shownTier.DisplayName.StringChanged -= ShowTierName;
			}
			if ((bool)lettering)
			{
				lettering.gameObject.SetActive(false);
			}
			shownTier = tier;
			localizedTierName = string.Empty;
			tierText.text = string.Empty;
			bool hasLettering = tier.StampLetteringPrefab != null && tier.StampLetteringPrefab.RuntimeKeyIsValid();
			tierText.gameObject.SetActive(!hasLettering);
			tier.DisplayName.StringChanged += ShowTierName;
			if (hasLettering)
			{
				letteringLoad = new CancellationTokenSource();
				ShowLettering(tier, letteringLoad.Token).Forget();
			}
			else
			{
				RemoveLettering();
			}
		}

		// [recovered] reuses the loaded lettering when the prefab GUID did not change.
		private async UniTask ShowLettering(TicketTiersConfig.TicketTierConfig tier, CancellationToken cancellationToken)
		{
			AssetReferenceGameObject reference = tier.StampLetteringPrefab;
			if (!(bool)lettering || letteringAssetGuid != reference.AssetGUID)
			{
				GameObject prefab = await assetsProvider.Load<GameObject>(reference);
				cancellationToken.ThrowIfCancellationRequested();
				RemoveLettering();
				lettering = AssetsProvider.Instantiate(prefab.GetComponent<TicketTierLettering>(), tierLetteringRoot);
				letteringAssetGuid = reference.AssetGUID;
			}
			lettering.Fill(localizedTierName, LocalizationSettings.SelectedLocale);
			UpdateLetteringOpacity();
			lettering.gameObject.SetActive(true);
		}

		// [recovered]
		private void ShowTierName(string text)
		{
			localizedTierName = text;
			tierText.text = text;
			if ((bool)lettering)
			{
				string guid = shownTier.StampLetteringPrefab != null ? shownTier.StampLetteringPrefab.AssetGUID : null;
				if (guid == letteringAssetGuid)
				{
					lettering.Fill(text, LocalizationSettings.SelectedLocale);
					UpdateLetteringOpacity();
				}
			}
		}

		// [recovered]
		private void UpdateLetteringOpacity()
		{
			if ((bool)lettering)
			{
				float opacity = string.IsNullOrEmpty(localizedTierName) ? 0f : ((bool)CanvasGroup ? CanvasGroup.alpha : 1f);
				lettering.SetOpacity(opacity);
			}
		}

		// [recovered]
		private void RemoveLettering()
		{
			if ((bool)lettering)
			{
				lettering.gameObject.SetActive(false);
				Object.Destroy(lettering.gameObject);
				lettering = null;
				letteringAssetGuid = null;
			}
		}

		// [recovered]
		private void CancelLetteringLoad()
		{
			letteringLoad?.Cancel();
			letteringLoad?.Dispose();
			letteringLoad = null;
		}

		// [recovered] ease argument lost in Cpp2IL; Linear assumed for a progress fill timed to the scan.
		private void StartFilling(float duration)
		{
			fill?.Kill();
			progressBar.UpdateFillNow(0f);
			fill = DOVirtual.Float(0f, 1f, duration, progressBar.UpdateFillNow)
				.SetEase(Ease.Linear)
				.SetLink(gameObject);
		}
	}
}
