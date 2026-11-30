using System;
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
		private float hoverHeight = 0.008f; // [recovered]

		[SerializeField]
		private float pressDuration = 0.08f; // [recovered]

		[SerializeField]
		private float showDuration = 0.18f; // [recovered]

		[SerializeField]
		private float roomFoilScale = 1f; // [recovered]

		[SerializeField]
		private float clearingStrokeDuration;

		[SerializeField]
		private float clearingStrokeWindUpDuration = 0.06f; // [recovered]

		[SerializeField]
		private Vector2 clearingStrokeStart = new Vector2(0.5f, 1f); // [recovered]

		[SerializeField]
		private Vector2 clearingStrokeEnd = new Vector2(0.5f, 0f); // [recovered]

		[SerializeField]
		private Transform cuttingEdgeStart;

		[SerializeField]
		private Transform cuttingEdgeEnd;

		[SerializeField]
		private float swipeMoveDuration = 0.4f; // [recovered]

		private readonly Vector2[] cutFoilPoints = new Vector2[CuttingEdgeBrushCount]; // [recovered]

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

		private readonly ScratchSwipePlan swipePlan = new ScratchSwipePlan(); // [recovered]

		private ScratchSurface swipePlanSurface;

		private int nextSwipeMove;

		private ScratchSwipePlan.Move swipingMove;

		private Vector2 swipeStart;

		private Tween swipe;

		private bool isSwipeClickHeld;

		// [recovered]
		public Transform HandGrip => handGrip;

		// [recovered]
		public bool IsScratching => surface != null;

		// [recovered]
		public bool IsLedByAim => aim != null;

		// [recovered]
		public ScratchSurface Surface => surface;

		public bool IsInContact { get; private set; }

		public float RemovalRate { get; private set; }

		// [recovered]
		private bool IsClearing => clearingStroke != null;

		// [recovered]
		private bool IsSwiping => swipe != null;

		// [recovered] settings slot 8 = GetChoice; input slot 1 = IsUsingGamepad
		private ScratchMode CurrentScratchMode => (ScratchMode)settingsService.GetChoice(inputService.IsUsingGamepad ? SettingId.GamepadScratchMode : SettingId.ScratchMode);

		// [recovered]
		private bool IsSwipeModeOn => CurrentScratchMode == ScratchMode.Swipe && aim == null && !IsClearingAtOneTouch;

		// [recovered] input slot 15 = IsTouchpadTouched
		private bool IsFollowingSwipeClicks => IsSwipeModeOn && !inputService.IsTouchpadTouched && !wasTouchpadTouched;

		// [recovered] input slot 22 = IsPrimaryActionPressed
		private bool IsButtonHeldOverReadyFoil => CurrentScratchMode == ScratchMode.Hold && inputService.IsPrimaryActionPressed && !IsFoilMovingIntoPlace;

		// [recovered] Ticket.IsMovingIntoPlace (bringUp.IsActive()) was inlined
		private bool IsFoilMovingIntoPlace => surfaceTicket != null && surfaceTicket.IsMovingIntoPlace;

		// [recovered]
		private int BrushPasses => Math.Max((int)Math.Ceiling(1f / BrushStrength - 0.001f), 1);

		// [recovered] upgrades slot 0 = GetLevel
		private bool IsBladeInHand => upgradesService.GetLevel(UpgradeId.Blade) > 0;

		// [recovered]
		private bool IsClearingAtOneTouch => upgradesService.GetLevel(UpgradeId.Blade) > 0 && aim == null;

		// [recovered]
		private bool IsSurfaceGone => (object)surface != null && !surface;

		// [recovered] upgrades slot 1 = GetValue(id, baseValue); the upgrade works in millimetres
		private float BrushRadius
		{
			get
			{
				if (aim != null)
				{
					return aimBrushRadius;
				}
				if (upgradesService.GetLevel(UpgradeId.StrokeWidth) == 0)
				{
					return config.CoinBrushRadius;
				}
				return upgradesService.GetValue(UpgradeId.StrokeWidth, config.CoinBrushRadius * MillimetresPerBrushRadius) / MillimetresPerBrushRadius;
			}
		}

		// [recovered]
		private float TicketBrushRadius
		{
			get
			{
				if (upgradesService.GetLevel(UpgradeId.StrokeWidth) == 0)
				{
					return config.CoinBrushRadius;
				}
				return upgradesService.GetValue(UpgradeId.StrokeWidth, config.CoinBrushRadius * MillimetresPerBrushRadius) / MillimetresPerBrushRadius;
			}
		}

		// [recovered]
		private float BrushStrength
		{
			get
			{
				if (upgradesService.GetLevel(UpgradeId.StrokeWidth) == 0 && aim == null)
				{
					return config.CoinBrushStrength;
				}
				return config.ToolBrushStrength;
			}
		}

		// [recovered]
		private bool IsHerCoinInHand => upgradesService.GetLevel(UpgradeId.StrokeWidth) == 0;

		public event Action OnRaised;

		public event Action OnPutAway;

		public event Action OnCuttingStrokeStarted;

		public event Action OnSwipeStarted;

		// [recovered] camera slot 0 = MainCamera
		[Inject]
		private void Construct(IInputService inputService, ICameraService cameraService, IUpgradesService upgradesService, IConfigsProvider configsProvider, ISettingsService settingsService)
		{
			this.inputService = inputService;
			this.settingsService = settingsService;
			this.cameraService = cameraService;
			this.upgradesService = upgradesService;
			foreground = cameraService.MainCamera.Foreground;
			config = configsProvider.GetConfig<ScratchConfig>();
		}

		// [recovered]
		private void Awake()
		{
			modelScale = model.localScale;
			HideModelNow();
		}

		// [recovered] FollowPrimaryAction and MoveCursorAndScratch were inlined here in the build
		private void Update()
		{
			if (IsSurfaceGone)
			{
				StopScratchingNow();
				return;
			}
			if (!IsScratching || IsClearing)
			{
				return;
			}
			if (IsSwiping || IsFollowingSwipeClicks)
			{
				FollowSwipeClicks();
				return;
			}
			if (swipePlanSurface != null)
			{
				StopSwiping();
			}
			FollowPrimaryAction();
			if (IsScratching && !IsClearing)
			{
				MoveCursorAndScratch();
			}
		}

		// [recovered]
		private void LateUpdate()
		{
			if (surface != null)
			{
				PlaceOnCursor();
				if (isCutting)
				{
					CutUnderEdge();
				}
			}
		}

		// [recovered]
		private void OnDisable()
		{
			StopScratchingNow();
		}

		// [recovered] WaitAtNextSwipe was inlined
		public void StartScratching(ScratchSurface surface)
		{
			if (surface.IsRevealed)
			{
				return;
			}
			aim = null;
			cursor = new Vector2(0.5f, 0.5f);
			Raise(surface);
			if (IsSwipeModeOn)
			{
				LayOutSwipes();
				WaitAtNextSwipe();
			}
		}

		// [recovered]
		public void StartScratchingAtAim(ScratchSurface surface, Transform aim, float brushRadius)
		{
			if (surface.IsRevealed)
			{
				return;
			}
			this.aim = aim;
			aimBrushRadius = brushRadius;
			Raise(surface);
			MoveCursorToAim();
			StartContact();
		}

		// [recovered] ShowModel was inlined
		private void Raise(ScratchSurface surface)
		{
			this.surface = surface;
			surfaceTicket = surface.GetComponentInParent<Ticket>();
			wasTouchpadTouched = inputService.IsTouchpadTouched;
			surface.OnRevealed += PutAwayAfterReveal;
			scratchingStartFrame = Time.frameCount;
			ShowModel();
			OnRaised?.Invoke();
		}

		// [recovered] StopClearingStroke, EndContact and HideModel were inlined
		public void StopScratching()
		{
			if (surface != null)
			{
				StopClearingStroke();
				StopSwiping();
				EndContact();
				ReleaseSurface();
				HideModel();
				OnPutAway?.Invoke();
			}
		}

		// [recovered]
		private void PutAwayAfterReveal()
		{
			if (!IsClearing && !IsSwiping)
			{
				StopScratching();
			}
		}

		// [recovered]
		private void ReleaseSurface()
		{
			surface.OnRevealed -= PutAwayAfterReveal;
			surface = null;
			surfaceTicket = null;
			aim = null;
			RemovalRate = 0f;
		}

		// [recovered] StopClearingStroke and StopSwiping were inlined
		private void StopScratchingNow()
		{
			StopClearingStroke();
			StopSwiping();
			press?.Kill();
			IsInContact = false;
			contactBlend = 0f;
			if ((object)surface != null)
			{
				ReleaseSurface();
			}
			HideModelNow();
		}

		// [recovered] FollowContactRequest was inlined
		private void FollowPrimaryAction()
		{
			if (Time.frameCount != scratchingStartFrame)
			{
				FollowContactRequest();
			}
			wasTouchpadTouched = inputService.IsTouchpadTouched;
		}

		// [recovered] IsContactReleased and EndContact were inlined
		private void FollowContactRequest()
		{
			if (IsInContact)
			{
				if (IsContactReleased())
				{
					EndContact();
				}
			}
			else
			{
				TouchFoilOnRequest();
			}
		}

		// [recovered] input slot 21 = WasPrimaryActionPressedThisFrame, 16 = WasTouchpadTouchedThisFrame
		private void TouchFoilOnRequest()
		{
			if (inputService.WasPrimaryActionPressedThisFrame || inputService.WasTouchpadTouchedThisFrame)
			{
				TouchFoil();
			}
			else if ((inputService.IsTouchpadTouched || IsButtonHeldOverReadyFoil) && !IsClearingAtOneTouch)
			{
				StartContact();
			}
		}

		// [recovered]
		private void TouchFoil()
		{
			if (IsClearingAtOneTouch)
			{
				ClearWholeFoil();
			}
			else
			{
				StartContact();
			}
		}

		// [recovered]
		private bool IsContactReleased()
		{
			if (inputService.IsTouchpadTouched)
			{
				return false;
			}
			if (wasTouchpadTouched)
			{
				return !inputService.IsPrimaryActionPressed;
			}
			if (CurrentScratchMode == ScratchMode.Toggle)
			{
				return inputService.WasPrimaryActionPressedThisFrame;
			}
			return !inputService.IsPrimaryActionPressed;
		}

		// [recovered]
		private void StartContact()
		{
			IsInContact = true;
			TweenContact(1f);
		}

		// [recovered]
		private void EndContact()
		{
			if (IsInContact)
			{
				IsInContact = false;
				TweenContact(0f);
			}
		}

		// [recovered]
		private void ClearWholeFoil()
		{
			if (clearingStrokeDuration > 0f)
			{
				StartContact();
				clearingStroke = DOTween.Sequence()
					.Append(TweenCursorAlong(cursor, clearingStrokeStart, clearingStrokeWindUpDuration))
					.AppendCallback(StartCutting)
					.Append(TweenCursorAlong(clearingStrokeStart, clearingStrokeEnd, clearingStrokeDuration))
					.OnComplete(FinishClearingStroke)
					.SetLink(gameObject);
			}
			else
			{
				OnCuttingStrokeStarted?.Invoke();
				surface.Reveal();
			}
		}

		// [recovered]
		private Tween TweenCursorAlong(Vector2 fromFoilPoint, Vector2 toFoilPoint, float duration)
		{
			return DOVirtual.Float(0f, 1f, duration, progress =>
			{
				cursor = fromFoilPoint + (toFoilPoint - fromFoilPoint) * progress;
			}).SetEase(Ease.OutQuad);
		}

		// [recovered]
		private void StartCutting()
		{
			PlaceOnCursor();
			for (int i = 0; i < CuttingEdgeBrushCount; i++)
			{
				cutFoilPoints[i] = GetCuttingEdgeFoilPoint(i);
			}
			isCutting = true;
			OnCuttingStrokeStarted?.Invoke();
		}

		// [recovered]
		private void CutUnderEdge()
		{
			if (Time.deltaTime > 0f)
			{
				float edgeLength = Vector3.Distance(cuttingEdgeStart.position, cuttingEdgeEnd.position);
				float brushRadius = edgeLength * CuttingEdgeBrushRadiusPerSpacing / (CuttingEdgeBrushCount - 1);
				float removed = 0f;
				for (int i = 0; i < CuttingEdgeBrushCount; i++)
				{
					Vector2 point = GetCuttingEdgeFoilPoint(i);
					removed += surface.Scratch(cutFoilPoints[i], point, brushRadius, config.ToolBrushStrength);
					cutFoilPoints[i] = point;
				}
				RemovalRate = removed / Time.deltaTime;
			}
			else
			{
				RemovalRate = 0f;
			}
		}

		// [recovered] ScratchSurface.ToFoilPoint was inlined
		private Vector2 GetCuttingEdgeFoilPoint(int brushIndex)
		{
			Vector3 point = Vector3.Lerp(cuttingEdgeStart.position, cuttingEdgeEnd.position, (float)brushIndex / (CuttingEdgeBrushCount - 1));
			return surface.ToFoilPoint(point);
		}

		// [recovered]
		private void FinishClearingStroke()
		{
			PlaceOnCursor();
			CutUnderEdge();
			clearingStroke = null;
			isCutting = false;
			if (!surface.IsRevealed)
			{
				surface.Reveal();
			}
			else
			{
				StopScratching();
			}
		}

		// [recovered]
		private void StopClearingStroke()
		{
			clearingStroke?.Kill();
			clearingStroke = null;
			isCutting = false;
			RemovalRate = 0f;
		}

		// [recovered]
		private void FollowSwipeClicks()
		{
			if (swipePlanSurface != surface)
			{
				LayOutSwipes();
			}
			if (IsSwiping)
			{
				swipe.timeScale = surface.ToolSpeed;
			}
			else
			{
				RemovalRate = 0f;
			}
			if (IsFollowingSwipeClicks)
			{
				if (Time.frameCount == scratchingStartFrame || surface.IsRevealed)
				{
					return;
				}
				if (inputService.WasPrimaryActionPressedThisFrame)
				{
					if (!IsSwiping)
					{
						StartNextSwipe();
						return;
					}
					isSwipeClickHeld = nextSwipeMove < swipePlan.MoveCount;
				}
				return;
			}
			isSwipeClickHeld = false;
		}

		// [recovered] FoilWorldSize, BrushPasses and FindFirstMoveOfCoveredRow were inlined
		private void LayOutSwipes()
		{
			swipePlan.Build(surface.FoilWorldSize, BrushRadius * 2f, BrushPasses, config.SwipeEdgeOvershoot, config.SwipeTurnShare);
			swipePlanSurface = surface;
			nextSwipeMove = swipePlan.FindFirstMoveOfCoveredRow(surface);
		}

		// [recovered]
		private void WaitAtNextSwipe()
		{
			if (nextSwipeMove < swipePlan.MoveCount)
			{
				cursor = swipePlan.GetMove(nextSwipeMove).Start;
			}
		}

		// [recovered]
		private void StartNextSwipe()
		{
			if (nextSwipeMove >= swipePlan.MoveCount)
			{
				return;
			}
			swipingMove = swipePlan.GetMove(nextSwipeMove);
			nextSwipeMove++;
			swipeStart = cursor;
			if (!IsInContact)
			{
				StartContact();
			}
			swipe = DOVirtual.Float(0f, 1f, swipeMoveDuration, SwipeAlong)
				.SetEase(config.SwipeEase)
				.OnComplete(FinishSwipe)
				.SetLink(gameObject);
			OnSwipeStarted?.Invoke();
		}

		// [recovered]
		private void SwipeAlong(float share)
		{
			if (IsSurfaceGone)
			{
				return;
			}
			Vector2 from = cursor;
			cursor = swipingMove.GetPointAlong(share, swipeStart);
			float removed = surface.Scratch(from, cursor, BrushRadius, BrushStrength);
			RemovalRate = (Time.deltaTime > 0f) ? removed / Time.deltaTime : 0f;
		}

		// [recovered]
		private void FinishSwipe()
		{
			swipe = null;
			RemovalRate = 0f;
			if (IsSurfaceGone)
			{
				return;
			}
			if (surface.IsRevealed)
			{
				StopScratching();
			}
			else if (nextSwipeMove < swipePlan.MoveCount)
			{
				if (isSwipeClickHeld)
				{
					isSwipeClickHeld = false;
					StartNextSwipe();
				}
			}
			else
			{
				surface.Reveal();
			}
		}

		// [recovered]
		private void StopSwiping()
		{
			swipe?.Kill();
			swipe = null;
			isSwipeClickHeld = false;
			swipePlanSurface = null;
			RemovalRate = 0f;
		}

		// [recovered]
		private void MoveCursorAndScratch()
		{
			Vector2 from = cursor;
			if (aim == null)
			{
				MoveCursorByLookInput();
			}
			else
			{
				MoveCursorToAim();
			}
			if (IsInContact && Time.deltaTime > 0f)
			{
				float removed = surface.Scratch(from, cursor, BrushRadius, BrushStrength);
				RemovalRate = (surface != null) ? removed / Time.deltaTime : 0f;
			}
			else
			{
				RemovalRate = 0f;
			}
		}

		// [recovered] input slots 12/17/14 = LookDelta/TouchpadDelta/CursorStick; the cursor moves in screen
		// space by delta * pixelHeight, then is re-projected onto the foil
		private void MoveCursorByLookInput()
		{
			Vector2 delta = inputService.LookDelta * config.CursorSensitivity
				+ inputService.TouchpadDelta * config.CursorTouchpadSensitivity
				+ inputService.CursorStick * (Time.deltaTime * config.CursorStickSpeed);
			delta *= surface.ToolSpeed;
			if (delta == Vector2.zero)
			{
				return;
			}
			Camera camera = cameraService.MainCamera.Camera;
			Vector3 cameraForward = camera.transform.forward;
			if (Vector3.Dot(surface.SurfaceNormal, cameraForward) >= 0f)
			{
				return;
			}
			Vector3 screenPoint = camera.WorldToScreenPoint(surface.GetWorldPoint(cursor));
			screenPoint += (Vector3)(delta * camera.pixelHeight);
			Ray ray = camera.ScreenPointToRay(screenPoint);
			if (surface.TryGetFoilPoint(ray, out Vector2 foilPoint))
			{
				cursor = new Vector2(Mathf.Clamp01(foilPoint.x), Mathf.Clamp01(foilPoint.y));
			}
		}

		// [recovered]
		private void MoveCursorToAim()
		{
			Ray ray = new Ray(aim.position, aim.forward);
			if (surface.TryGetFoilPoint(ray, out Vector2 foilPoint))
			{
				cursor = new Vector2(Mathf.Clamp01(foilPoint.x), Mathf.Clamp01(foilPoint.y));
			}
		}

		// [recovered] hovers hoverHeight above the foil, sinking onto it as contactBlend goes to 1
		private void PlaceOnCursor()
		{
			Vector3 lift = surface.SurfaceNormal * ((1f - contactBlend) * hoverHeight);
			transform.SetPositionAndRotation(surface.GetWorldPoint(cursor) + lift, surface.SurfaceRotation);
		}

		// [recovered]
		private void TweenContact(float targetContactBlend)
		{
			press?.Kill();
			press = DOTween.To(() => contactBlend, value => contactBlend = value, targetContactBlend, pressDuration)
				.SetEase(Ease.OutQuad)
				.SetLink(gameObject);
		}

		// [recovered]
		public void ShowInHand()
		{
			visibility?.Kill();
			model.gameObject.SetActive(true);
			model.localScale = modelScale;
			foreground.Show(gameObject, this);
		}

		// [recovered]
		public void HideFromHand()
		{
			if (surface == null)
			{
				HideModelNow();
			}
		}

		// [recovered]
		private void ShowModel()
		{
			visibility?.Kill();
			model.gameObject.SetActive(true);
			foreground.Show(gameObject, this);
			Vector3 scale = (aim != null) ? modelScale * roomFoilScale : modelScale;
			visibility = model.DOScale(scale, showDuration).SetEase(Ease.OutBack).SetLink(gameObject);
		}

		// [recovered]
		private void HideModel()
		{
			visibility?.Kill();
			visibility = model.DOScale(Vector3.zero, showDuration).SetEase(Ease.InBack).SetLink(gameObject).OnComplete(HideModelNow);
		}

		// [recovered]
		private void HideModelNow()
		{
			visibility?.Kill();
			model.localScale = Vector3.zero;
			model.gameObject.SetActive(false);
			if ((bool)foreground)
			{
				foreground.Hide(gameObject, this);
			}
		}
	}
}
