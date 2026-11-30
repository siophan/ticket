using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.SettingsService;
using GameScripts.Tickets;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.Tools
{
	public class ScratchTool : MonoBehaviour, IInjectable
	{
		private const float MillimetresPerBrushRadius = 2000f;

		private const int CuttingEdgeBrushCount = 12;

		private const float CuttingEdgeBrushRadiusPerSpacing = 0.75f;

		[SerializeField]
		private Transform model;

		[SerializeField]
		private Transform handGrip;

		[SerializeField]
		private float hoverHeight;

		[SerializeField]
		private float pressDuration;

		[SerializeField]
		private float showDuration;

		[SerializeField]
		private float roomFoilScale;

		[SerializeField]
		private float clearingStrokeDuration;

		[SerializeField]
		private float clearingStrokeWindUpDuration;

		[SerializeField]
		private Vector2 clearingStrokeStart;

		[SerializeField]
		private Vector2 clearingStrokeEnd;

		[SerializeField]
		private Transform cuttingEdgeStart;

		[SerializeField]
		private Transform cuttingEdgeEnd;

		[SerializeField]
		private float swipeMoveDuration;

		private readonly Vector2[] cutFoilPoints;

		private IInputService inputService;

		private ISettingsService settingsService;

		private ICameraService cameraService;

		private IUpgradesService upgradesService;

		private CameraForeground foreground;

		private ScratchConfig config;

		private ScratchSurface surface;

		private Ticket surfaceTicket;

		private Transform aim;

		private float aimBrushRadius;

		private Vector3 modelScale;

		private Vector2 cursor;

		private int scratchingStartFrame;

		private float contactBlend;

		private bool isCutting;

		private bool wasTouchpadTouched;

		private Tween press;

		private Tween visibility;

		private Sequence clearingStroke;

		private readonly ScratchSwipePlan swipePlan;

		private ScratchSurface swipePlanSurface;

		private int nextSwipeMove;

		private ScratchSwipePlan.Move swipingMove;

		private Vector2 swipeStart;

		private Tween swipe;

		private bool isSwipeClickHeld;

		[CompilerGenerated]
		private Action m_OnRaised;

		[CompilerGenerated]
		private Action m_OnPutAway;

		[CompilerGenerated]
		private Action m_OnCuttingStrokeStarted;

		[CompilerGenerated]
		private Action m_OnSwipeStarted;

		public Transform HandGrip => null;

		public bool IsScratching => false;

		public bool IsLedByAim => false;

		public ScratchSurface Surface => null;

		public bool IsInContact { get; private set; }

		public float RemovalRate { get; private set; }

		private bool IsClearing => false;

		private bool IsSwiping => false;

		private ScratchMode CurrentScratchMode => ScratchMode.Hold;

		private bool IsSwipeModeOn => false;

		private bool IsFollowingSwipeClicks => false;

		private bool IsButtonHeldOverReadyFoil => false;

		private bool IsFoilMovingIntoPlace => false;

		private int BrushPasses => 0;

		private bool IsBladeInHand => false;

		private bool IsClearingAtOneTouch => false;

		private bool IsSurfaceGone => false;

		private float BrushRadius => 0f;

		private float TicketBrushRadius => 0f;

		private float BrushStrength => 0f;

		private bool IsHerCoinInHand => false;

		public event Action OnRaised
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

		public event Action OnPutAway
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

		public event Action OnCuttingStrokeStarted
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

		public event Action OnSwipeStarted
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
		private void Construct(IInputService inputService, ICameraService cameraService, IUpgradesService upgradesService, IConfigsProvider configsProvider, ISettingsService settingsService)
		{
		}

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}

		public void StartScratching(ScratchSurface surface)
		{
		}

		public void StartScratchingAtAim(ScratchSurface surface, Transform aim, float brushRadius)
		{
		}

		private void Raise(ScratchSurface surface)
		{
		}

		public void StopScratching()
		{
		}

		private void PutAwayAfterReveal()
		{
		}

		private void ReleaseSurface()
		{
		}

		private void StopScratchingNow()
		{
		}

		private void FollowPrimaryAction()
		{
		}

		private void FollowContactRequest()
		{
		}

		private void TouchFoilOnRequest()
		{
		}

		private void TouchFoil()
		{
		}

		private bool IsContactReleased()
		{
			return false;
		}

		private void StartContact()
		{
		}

		private void EndContact()
		{
		}

		private void ClearWholeFoil()
		{
		}

		private Tween TweenCursorAlong(Vector2 fromFoilPoint, Vector2 toFoilPoint, float duration)
		{
			return null;
		}

		private void StartCutting()
		{
		}

		private void CutUnderEdge()
		{
		}

		private Vector2 GetCuttingEdgeFoilPoint(int brushIndex)
		{
			return default;
		}

		private void FinishClearingStroke()
		{
		}

		private void StopClearingStroke()
		{
		}

		private void FollowSwipeClicks()
		{
		}

		private void LayOutSwipes()
		{
		}

		private void WaitAtNextSwipe()
		{
		}

		private void StartNextSwipe()
		{
		}

		private void SwipeAlong(float share)
		{
		}

		private void FinishSwipe()
		{
		}

		private void StopSwiping()
		{
		}

		private void MoveCursorAndScratch()
		{
		}

		private void MoveCursorByLookInput()
		{
		}

		private void MoveCursorToAim()
		{
		}

		private void PlaceOnCursor()
		{
		}

		private void TweenContact(float targetContactBlend)
		{
		}

		public void ShowInHand()
		{
		}

		public void HideFromHand()
		{
		}

		private void ShowModel()
		{
		}

		private void HideModel()
		{
		}

		private void HideModelNow()
		{
		}
	}
}
