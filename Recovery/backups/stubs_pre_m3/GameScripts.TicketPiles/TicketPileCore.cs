using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.TicketRooms;
using GameScripts.Tickets;
using GameScripts.Vaults;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace GameScripts.TicketPiles
{
	[RequireComponent(typeof(MeshCollider))]
	public class TicketPileCore : MonoBehaviour, IInjectable
	{
		[BurstCompile]
		internal struct SlideModelsJob : IJobParallelForTransform
		{
			[ReadOnly]
			public NativeArray<Vector3> Rests;

			[ReadOnly]
			public NativeArray<Vector3> Drops;

			public float Shift;

			public void Execute(int index, TransformAccess model)
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLandCarriedCards_003Ed__123 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TicketPileCore _003C_003E4__this;

			public Vector3 drop;

			public CancellationToken cancellationToken;

			private int _003Clanded_003E5__2;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSink_003Ed__121 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TicketPileCore _003C_003E4__this;

			public float distance;

			public CancellationToken cancellationToken;

			private TaskAwaiter _003C_003Eu__1;

			private UniTask.Awaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWaitForFallsToEnd_003Ed__120 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public TicketPileCore _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask<int>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWatch_003Ed__119 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

			public TicketPileCore _003C_003E4__this;

			public CancellationToken cancellationToken;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const float LooseReach = 2.5f;

		private const float LooseRestingHeight = 0.1f;

		private const float GoingUnderDepth = 0.01f;

		private const float UnderFloorMargin = 0.005f;

		private const double LandingMillisecondsPerFrame = 2.0;

		private const int LandingBatch = 250;

		private const float SupportReach = 0.02f;

		private const float SupportInset = 0.001f;

		private const int OnConePasses = 4;

		private const int CarriedCapacity = 50000;

		private static readonly RaycastHit[] SupportHits;

		private static readonly Collider[] CardsAround;

		[SerializeField]
		private float footRadius;

		[SerializeField]
		private float height;

		[SerializeField]
		private float roundTopRadius;

		[SerializeField]
		private int stepCount;

		[SerializeField]
		private TicketPileCoreLining lining;

		private readonly Dictionary<TicketPile, bool[]> lyingOnCone;

		private readonly Dictionary<TicketPile, bool[]> startingInside;

		private readonly List<PileTicket> carried;

		private readonly Dictionary<PileTicket, int> carriedSlots;

		private readonly List<float> carriedTops;

		private TransformAccessArray carriedModels;

		private NativeList<Vector3> carriedModelRests;

		private NativeList<Vector3> carriedModelDrops;

		private readonly HashSet<PileTicket> leaning;

		private readonly List<PileTicket> settling;

		private readonly HashSet<PileTicket> changedWhileSinking;

		private readonly Stack<PileTicket> cardsToLookAt;

		private readonly List<PileTicket> goneUnder;

		private readonly Dictionary<TicketPile, List<PileTicket>> shiftedByPile;

		private TicketPileCoreConfig config;

		private TicketRoom room;

		private CodeTicketDealer codeTicketDealer;

		private MeshCollider coneCollider;

		private float floorHeight;

		private CancellationTokenSource watching;

		private int[] cardsAboveStep;

		private int cardsLeft;

		[CompilerGenerated]
		private Action m_OnSunk;

		public float SunkDepth { get; private set; }

		public bool IsSinking { get; private set; }

		public float FloorRadius => 0f;

		public TicketPile HiddenTickets { get; private set; }

		internal float FootRadius => 0f;

		internal float Height => 0f;

		internal MeshCollider ConeCollider => null;

		internal Vector3 Tip => default;

		internal float TopHeight => 0f;

		internal float RoundTopRadius => 0f;

		internal float RoundTopCentreHeight => 0f;

		internal float RoundTopMeetsSlope => 0f;

		private float SlopeLength => 0f;

		public int HiddenCardCount => 0;

		public TicketPile PileGivingOutNext => null;

		private float StepHeight => 0f;

		private float FloorInCone => 0f;

		private TicketRoom Room => null;

		private CodeTicketDealer CodeTicketDealer => null;

		public event Action OnSunk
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

		public void FindCardsOnCone()
		{
		}

		private void HideTicketsNotPoured()
		{
		}

		private void FindCardsKeptInside()
		{
		}

		private void KeepGrippingCardsInside(TicketPile pile)
		{
		}

		private void KeepCardsPutAwayInside(TicketPileCoreCover cover)
		{
		}

		private bool TryFindPile(int pileId, out TicketPile pile)
		{
			pile = null;
			return false;
		}

		private void FindCardsPouredBesideCone()
		{
		}

		private void CountCardsAboveSteps()
		{
		}

		internal void FindCardsRestingOnCone(List<PileTicket> loose, Predicate<PileTicket> isOnCone, Action<PileTicket> markOnCone)
		{
		}

		private bool RestsOnCone(PileTicket card, Predicate<PileTicket> isOnCone)
		{
			return false;
		}

		private bool IsOnConeAsPoured(PileTicket card)
		{
			return false;
		}

		private bool IsOnConeAsPoured(TicketPile pile, int cardIndex)
		{
			return false;
		}

		private bool IsCarried(PileTicket card)
		{
			return false;
		}

		public void RestoreSunkDepth(float depth, int steps)
		{
		}

		public void ReturnCardsToCone()
		{
		}

		private bool StartsInside(TicketPile pile, int cardIndex)
		{
			return false;
		}

		private void FindCarriedCards()
		{
		}

		private void CountTakenCard(PileTicket card, Ticket ticket)
		{
		}

		private void Forget(PileTicket card)
		{
		}

		private void LookAtFrozenCard(PileTicket card)
		{
		}

		private void LookAt(PileTicket card)
		{
		}

		private void Carry(PileTicket card)
		{
		}

		private void QueueCardsLyingOn(PileTicket card)
		{
		}

		private void StopCarrying(PileTicket card)
		{
		}

		private void WatchIfOwed()
		{
		}

		private float SinkOwed()
		{
			return 0f;
		}

		private float TargetDepth()
		{
			return 0f;
		}

		private void StartWatching()
		{
		}

		private void StopWatching()
		{
		}

		[AsyncStateMachine(typeof(_003CWatch_003Ed__119))]
		private UniTaskVoid Watch(CancellationToken cancellationToken)
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CWaitForFallsToEnd_003Ed__120))]
		private UniTask WaitForFallsToEnd(CancellationToken cancellationToken)
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CSink_003Ed__121))]
		private UniTask Sink(float distance, CancellationToken cancellationToken)
		{
			return default;
		}

		private void MoveModels(float shift)
		{
		}

		[AsyncStateMachine(typeof(_003CLandCarriedCards_003Ed__123))]
		private UniTask LandCarriedCards(Vector3 drop, CancellationToken cancellationToken)
		{
			return default;
		}

		private void LandCarriedCards(int first, int end, Vector3 drop)
		{
		}

		private void LookAgainAtCardsChangedWhileSinking()
		{
		}

		private void ReturnCardsGoneUnder()
		{
		}

		private void SettleLeaningCards()
		{
		}

		private bool IsRoomStill()
		{
			return false;
		}

		private bool Rides(TicketPile pile, int cardIndex)
		{
			return false;
		}

		private bool LiesWithin(Vector3 point, float distanceOutside)
		{
			return false;
		}

		internal bool LiesBesideCone(PileTicket card)
		{
			return false;
		}

		private float RadiusAt(float coneHeight)
		{
			return 0f;
		}

		private float LowestCornerHeight(PileTicket card)
		{
			return 0f;
		}

		private bool IsAllUnderFloor(PileTicket card)
		{
			return false;
		}

		private static float HalfHeight(BoxCollider box, Quaternion rotation)
		{
			return 0f;
		}

		internal bool TryFindFaceNear(Vector3 point, out Vector3 facePoint, out Vector3 outward, out float distanceOut)
		{
			facePoint = default;
			outward = default;
			distanceOut = default;
			return false;
		}

		private (Vector2, Vector2) NearestOnRoundTop(Vector2 point)
		{
			return default;
		}
	}
}
