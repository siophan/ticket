using DG.Tweening;
using GameScripts.AttractAttentionAnimations;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace GameScripts.Tickets
{
	public class TicketSymbolTallyRowView : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private RawImage icon;

		[SerializeField]
		private TMP_Text nameText;

		[SerializeField]
		private TMP_Text prizeText;

		[SerializeField]
		private TMP_Text countText;

		[SerializeField]
		private AttractAnimation pulse;

		[SerializeField]
		private Graphic leadGlow;

		[SerializeField]
		private CanvasGroup leadGlowGroup;

		[SerializeField]
		private float leadGlowOpacity = 0.85f;

		[SerializeField]
		private float leadGlowFadeDuration = 0.2f;

		private TicketTiersConfig.TicketTierConfig tier;

		private Tween leadGlowFade;

		[field: SerializeField]
		public TicketTierId Symbol { get; private set; }

		public int Count { get; private set; }

		public bool IsLeading { get; private set; }

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			tier = configsProvider.GetConfig<TicketTiersConfig>().GetConfig(Symbol);
			icon.texture = tier.Symbol;
			leadGlow.color = tier.Color;
			nameText.color = tier.Color;
		}

		// [recovered]
		private void OnDestroy()
		{
			if (leadGlowFade != null)
			{
				leadGlowFade.Kill();
			}
		}

		// [recovered]
		public void ShowTier(Locale language)
		{
			base.gameObject.SetActive(true);
			nameText.text = tier.DisplayName.GetLocalizedString().ToUpper(language.Identifier.CultureInfo);
			prizeText.text = tier.Payout.ToSingleLineString();
		}

		// [recovered]
		public void ShowCount(int count)
		{
			Count = count;
			countText.text = count.ToString();
		}

		// [recovered:inferred] single AttractAnimation virtual, read as StartAnimation()
		public void Pulse()
		{
			pulse.StartAnimation();
		}

		// [recovered]
		public void ShowLeadGlow()
		{
			if (!IsLeading)
			{
				IsLeading = true;
				FadeLeadGlow(leadGlowOpacity);
			}
		}

		// [recovered]
		public void HideLeadGlow()
		{
			if (IsLeading)
			{
				IsLeading = false;
				FadeLeadGlow(0f);
			}
		}

		// [recovered]
		public void HideLeadGlowNow()
		{
			if (leadGlowFade != null)
			{
				leadGlowFade.Kill();
			}
			IsLeading = false;
			leadGlowGroup.alpha = 0f;
		}

		// [recovered] unresolved tween setting read as SetUpdate(true) [recovered:inferred]
		private void FadeLeadGlow(float alpha)
		{
			if (leadGlowFade != null)
			{
				leadGlowFade.Kill();
			}
			leadGlowFade = leadGlowGroup.DOFade(alpha, leadGlowFadeDuration).SetUpdate(isIndependentUpdate: true).SetLink(base.gameObject);
		}
	}
}
