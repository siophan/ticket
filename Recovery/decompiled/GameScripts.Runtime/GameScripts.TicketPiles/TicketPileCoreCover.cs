using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.TicketPiles;

public class TicketPileCoreCover : MonoBehaviour
{
	[Serializable]
	public class PutAwayCards
	{
		public int PileId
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

		public int PourFingerprint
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

		public int[] CardIndices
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

		public PutAwayCards(int pileId, int pourFingerprint, int[] cardIndices)
		{
			PileId__BackingField = pileId;
			PourFingerprint__BackingField = pourFingerprint;
			CardIndices__BackingField = cardIndices;
		}
	}

	private PileTicket[] cardVariants;

	private float smallestPatch = 0.01f;

	private float outlineOverSlope = 0.65f;

	private float pointRadius = 0.5f;

	private float shoulderPerMeterDown = 0.2f;

	private int seed = 1;

	private PutAwayCards[] cardsPutAway;

	public IReadOnlyList<PutAwayCards> CardsPutAway => cardsPutAway;

	internal PileTicket[] CardVariants => cardVariants;

	internal float SmallestPatch => smallestPatch;

	internal float OutlineOverSlope => outlineOverSlope;

	internal float PointRadius => pointRadius;

	internal float ShoulderPerMeterDown => shoulderPerMeterDown;

	internal int Seed => seed;

	public TicketPileCoreCover()
	{
		//IL_0020: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.TicketPiles.TicketPileCoreCover+PutAwayCards>>)+98]");
		cardsPutAway = (PutAwayCards[])0;
		base._002Ector();
	}
}
