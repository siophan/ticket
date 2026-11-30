using GameScripts.Currency.Common;
using GameScripts.StoryNotes;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using GameScripts.UI.Common;
using GameScripts.UI.ControlHints;
using UnityEngine;
using UnityEngine.Serialization;

namespace GameScripts.UI.Windows
{
	public class HUD : UIWindow
	{
		[field: Header("References")]
		[field: SerializeField]
		public CurrencyViewMono CurrencyViewBills { get; private set; }

		[field: SerializeField]
		public CrosshairView Crosshair { get; private set; }

		[field: SerializeField]
		[field: FormerlySerializedAs("<HeldItemPrompt>k__BackingField")]
		public InteractionPromptView InteractionPrompt { get; private set; }

		[field: SerializeField]
		public InteractionPromptView TutorialPrompt { get; private set; }

		[field: SerializeField]
		public InteractionPromptView CentrePrompt { get; private set; }

		[field: SerializeField]
		public InteractionPromptView Caption { get; private set; }

		[field: SerializeField]
		public SpotlightView Spotlight { get; private set; }

		[field: SerializeField]
		public TicketStackCounterView TicketStackCounter { get; private set; }

		[field: SerializeField]
		public ControlHintsView ControlHints { get; private set; }

		[field: SerializeField]
		public TicketSymbolTallyView SymbolTally { get; private set; }

		[field: SerializeField]
		public ClearedTicketsView ClearedTickets { get; private set; }

		[field: SerializeField]
		public StoryNoteView StoryNote { get; private set; }

		[field: SerializeField]
		public EyeHolesView EyeHoles { get; private set; }

		public CurrencyView GetCurrencyView(CurrencyId currencyId) // [recovered] (ignores id: only bills view exists)
		{
			return CurrencyViewBills;
		}
	}
}
