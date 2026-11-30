using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.TicketTiers;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.Tickets
{
	public class TicketTierStamp : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TMP_Text label;

		[SerializeField]
		private float stampDuration = 0.3f;

		[SerializeField]
		private float stampStartScale = 1.8f;

		[SerializeField]
		private Ease stampEase = Ease.OutBack;

		private Vector3 restScale;

		private bool isRestScaleKnown;

		private Sequence stamp;

		private TicketTiersConfig.TicketTierConfig shownTier;

		private IAssetsProvider assetsProvider;

		private CancellationTokenSource letteringLoad;

		private TicketTierLettering lettering;

		private string letteringAssetGuid;

		private Renderer originalLabelRenderer;

		[CompilerGenerated]
		private Action m_OnLetteringChanged;

		public bool IsVisible { get; private set; }

		// [recovered]
		private Renderer OriginalLabelRenderer
		{
			get
			{
				if ((bool)originalLabelRenderer)
				{
					return originalLabelRenderer;
				}
				return originalLabelRenderer = label.GetComponent<Renderer>();
			}
		}

		public event Action OnLetteringChanged
		{
			[CompilerGenerated]
			add
			{
				m_OnLetteringChanged = (Action)Delegate.Combine(m_OnLetteringChanged, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnLetteringChanged = (Action)Delegate.Remove(m_OnLetteringChanged, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(IAssetsProvider assetsProvider)
		{
			this.assetsProvider = assetsProvider;
		}

		// [recovered]
		private void Awake()
		{
			RememberRestScale();
			if (!IsVisible)
			{
				base.gameObject.SetActive(false);
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			if (stamp != null)
			{
				stamp.Kill();
			}
			CancelLetteringLoad();
			if (shownTier != null)
			{
				LocalizationSettings.SelectedLocaleChanged -= ShowNameInLanguage;
			}
		}

		// [recovered] AssetReference virtual read as RuntimeKeyIsValid() [recovered:inferred]
		public void Show(TicketTiersConfig.TicketTierConfig tier)
		{
			if (stamp != null)
			{
				stamp.Kill();
			}
			CancelLetteringLoad();
			IsVisible = true;
			RememberRestScale();
			base.gameObject.SetActive(true);
			if (shownTier == null)
			{
				LocalizationSettings.SelectedLocaleChanged += ShowNameInLanguage;
			}
			shownTier = tier;
			if (tier.StampLetteringPrefab != null && tier.StampLetteringPrefab.RuntimeKeyIsValid())
			{
				OriginalLabelRenderer.enabled = false;
				if ((bool)lettering)
				{
					lettering.SetOpacity(0f);
				}
				letteringLoad = new CancellationTokenSource();
				ShowLettering(tier, letteringLoad.Token).Forget();
				return;
			}
			RemoveLettering();
			OriginalLabelRenderer.enabled = true;
			label.text = tier.DisplayName.GetLocalizedString();
			label.color = tier.Color;
			AnimateStamp();
		}

		// [recovered] loader call unresolved, read as IAssetsProvider.Load<GameObject> [recovered:inferred]
		private async UniTask ShowLettering(TicketTiersConfig.TicketTierConfig tier, CancellationToken cancellationToken)
		{
			AssetReferenceGameObject reference = tier.StampLetteringPrefab;
			if (!lettering || letteringAssetGuid != reference.AssetGUID)
			{
				GameObject prefab = await assetsProvider.Load<GameObject>(reference);
				cancellationToken.ThrowIfCancellationRequested();
				RemoveLettering();
				lettering = AssetsProvider.Instantiate(prefab.GetComponent<TicketTierLettering>(), base.transform);
				letteringAssetGuid = reference.AssetGUID;
				lettering.SetOpacity(0f);
			}
			lettering.Fill(tier.DisplayName.GetLocalizedString(), LocalizationSettings.SelectedLocale);
			m_OnLetteringChanged?.Invoke();
			AnimateStamp();
		}

		// [recovered] stamp scale SetEase read as stampEase [recovered:inferred]
		private void AnimateStamp()
		{
			SetOpacity(0f);
			base.transform.localScale = restScale * stampStartScale;
			if (stamp != null)
			{
				stamp.Kill();
			}
			stamp = DOTween.Sequence().Join(base.transform.DOScale(restScale, stampDuration).SetEase(stampEase)).Join(DOVirtual.Float(0f, 1f, stampDuration * 0.5f, SetOpacity))
				.SetLink(base.gameObject);
		}

		// [recovered]
		private void ShowNameInLanguage(Locale language)
		{
			if (!lettering)
			{
				label.text = shownTier.DisplayName.GetLocalizedString();
				return;
			}
			lettering.Fill(shownTier.DisplayName.GetLocalizedString(), language);
			m_OnLetteringChanged?.Invoke();
		}

		// [recovered]
		private void SetOpacity(float opacity)
		{
			if (!lettering)
			{
				label.alpha = opacity;
			}
			else
			{
				lettering.SetOpacity(opacity);
			}
		}

		// [recovered]
		private void RemoveLettering()
		{
			if ((bool)lettering)
			{
				lettering.SetOpacity(0f);
				lettering.transform.SetParent(null, worldPositionStays: false);
				UnityEngine.Object.Destroy(lettering.gameObject);
				lettering = null;
				letteringAssetGuid = null;
				m_OnLetteringChanged?.Invoke();
			}
		}

		// [recovered]
		private void CancelLetteringLoad()
		{
			if (letteringLoad != null)
			{
				letteringLoad.Cancel();
			}
			if (letteringLoad != null)
			{
				letteringLoad.Dispose();
			}
			letteringLoad = null;
		}

		// [recovered]
		private void RememberRestScale()
		{
			if (!isRestScaleKnown)
			{
				restScale = base.transform.localScale;
				isRestScaleKnown = true;
			}
		}
	}
}
