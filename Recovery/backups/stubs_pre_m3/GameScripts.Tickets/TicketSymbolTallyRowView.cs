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
		private float leadGlowOpacity;

		[SerializeField]
		private float leadGlowFadeDuration;

		private TicketTiersConfig.TicketTierConfig tier;

		private Tween leadGlowFade;

		[field: SerializeField]
		public TicketTierId Symbol { get; private set; }

		public int Count { get; private set; }

		public bool IsLeading { get; private set; }

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void OnDestroy()
		{
		}

		public void ShowTier(Locale language)
		{
		}

		public void ShowCount(int count)
		{
		}

		public void Pulse()
		{
		}

		public void ShowLeadGlow()
		{
		}

		public void HideLeadGlow()
		{
		}

		public void HideLeadGlowNow()
		{
		}

		private void FadeLeadGlow(float alpha)
		{
		}
	}
}
