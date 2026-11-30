using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using UnityEngine;

namespace GameScripts.TicketPiles
{
	[RequireComponent(typeof(TicketPileCore))]
	public class TicketPileCoreRefill : MonoBehaviour, IInjectable
	{
		private enum LookKind
		{
			Early,
			Late
		}

		private readonly struct BusyCell
		{
			public readonly float Until;

			public readonly int Repeats;

			public BusyCell(float until, int repeats)
			{
				Until = 0f;
				Repeats = 0;
			}
		}

		private readonly struct Look
		{
			public readonly Vector3 LocalSpot;

			public readonly float Due;

			public readonly Vector2Int Cell;

			public readonly LookKind Kind;

			public Look(Vector3 localSpot, float due, Vector2Int cell, LookKind kind)
			{
				LocalSpot = default;
				Due = 0f;
				Cell = default;
				Kind = LookKind.Early;
			}
		}

		private const float NearFace = 1.5f;

		private const float FirstLookDelay = 0.12f;

		private const float SecondLookDelay = 1.2f;

		private const float RayStart = 2.5f;

		private const float RaySpacing = 0.2f;

		private const float RayPastFace = 0.3f;

		private const float CellSize = 0.5f;

		private const float LayingGap = 0.004f;

		private const float NudgeStep = 0.01f;

		private const int Nudges = 12;

		private const float Tilt = 12f;

		private const float Turn = 15f;

		private const float SlideTurn = 10f;

		private const float MaxSlideTip = 40f;

		private const int HandfulColumns = 3;

		private const float HandfulSpacing = 0.8f;

		private const int MaxPushesPerFrame = 4;

		private const float RepeatWindow = 10f;

		private const int MaxRepeatDoublings = 6;

		private const int MaxLooksPerFrame = 64;

		private static readonly RaycastHit[] Hits;

		private static readonly Collider[] Overlaps;

		[SerializeField]
		private PhysicsMaterial settlingGrip;

		private readonly List<Look> looks;

		private readonly HashSet<PileTicket> grippingCards;

		private readonly HashSet<(Vector2Int cell, LookKind kind)> pendingLooks;

		private readonly Dictionary<Vector2Int, BusyCell> busyCells;

		private TicketPileCoreConfig config;

		private TicketPileCore core;

		private TicketRoom room;

		private CharacterController player;

		private int pushesThisFrame;

		[CompilerGenerated]
		private Action<Vector3> m_OnPushedOut;

		private CharacterController Player => null;

		private bool CanPushOut => false;

		public event Action<Vector3> OnPushedOut
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void LookAfterTake(PileTicket card, Ticket ticket)
		{
		}

		private void LookAfterFall(PileTicket card)
		{
		}

		private void QueueLook(Vector3 spot, Vector3 face, float delay, LookKind kind)
		{
		}

		private void LookAtDueSpots()
		{
		}

		private bool TryFindBareFace(Vector3 spot, out Vector3 face)
		{
			face = default;
			return false;
		}

		private void PushOut(Vector3 near)
		{
		}

		private Vector3 FindSlideStart(Vector3 place, Vector3 up, Vector3 outward, float length)
		{
			return default;
		}

		private Vector3 FindLayingPlace(Vector3 spot, Vector3 outward)
		{
			return default;
		}

		private bool FindNearestCardOrCone(Vector3 origin, Vector3 direction, float length, out RaycastHit nearest)
		{
			nearest = default;
			return false;
		}

		private bool TryMoveClearOfCards(TicketPile pile, Vector3 position, Quaternion rotation, Vector3 outward, out Vector3 clearPosition)
		{
			clearPosition = default;
			return false;
		}

		private bool CutsIntoCard(Vector3 centre, Vector3 halfSize, Quaternion rotation)
		{
			return false;
		}

		private static Vector2 HandfulPlace(int index, int count, Vector2 size)
		{
			return default;
		}

		private static Vector2 LyingSize(TicketPile pile)
		{
			return default;
		}

		private static Quaternion LyingAlong(Vector3 outward, Vector3 up)
		{
			return default;
		}

		private float SlideIn(PileTicket card, Vector3 start, float delay, TicketPileCascade settling)
		{
			return 0f;
		}

		private void Settle(PileTicket card, TicketPileCascade settling)
		{
		}

		private void LetGoOfGrip(PileTicket card)
		{
		}

		private (Vector3, Vector3) FaceAxes(Vector3 face, Vector3 outward)
		{
			return default;
		}

		private Vector3 FromMiddle(Vector3 point)
		{
			return default;
		}

		private Vector2Int CellOf(Vector3 face)
		{
			return default;
		}
	}
}
