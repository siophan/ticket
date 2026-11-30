using System;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketTiers;

namespace GameScripts.Tickets;

public class SymbolStreaksConfig : ConfigsContainerDictionary<SymbolStreaksConfig.SymbolStreakConfig, TicketTierId>
{
	[Serializable]
	public class SymbolStreakConfig
	{
		public CameraShakeId Shake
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

		public CameraShakeId LongShake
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

		public float GlowPeak
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = 0.45f;

		public float LongGlowPeak
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = 0.6f;

		public float ToolSlowdown
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = 0.35f;

		public float LongToolSlowdown
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = 0.45f;

		public float GripDuration
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = 0.35f;
	}

	public int LongStreakLength
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 3;

	public SymbolStreaksConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
