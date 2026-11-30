using GameScripts.Currency.Common;
using GameScripts.StoryNotes;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using GameScripts.UI.Common;
using GameScripts.UI.ControlHints;

namespace GameScripts.UI.Windows;

public class HUD : UIWindow
{
	private CurrencyViewMono CurrencyViewBills__BackingField;

	public CurrencyViewMono CurrencyViewBills
	{
		get
		{
			return CurrencyViewBills__BackingField;
		}
		private set
		{
			CurrencyViewBills__BackingField = value;
		}
	}

	public CrosshairView Crosshair
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public InteractionPromptView InteractionPrompt
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public InteractionPromptView TutorialPrompt
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public InteractionPromptView CentrePrompt
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public InteractionPromptView Caption
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public SpotlightView Spotlight
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public TicketStackCounterView TicketStackCounter
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public ControlHintsView ControlHints
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public TicketSymbolTallyView SymbolTally
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public ClearedTicketsView ClearedTickets
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public StoryNoteView StoryNote
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public EyeHolesView EyeHoles
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public CurrencyView GetCurrencyView(CurrencyId currencyId)
	{
		return CurrencyViewBills__BackingField;
	}
}
