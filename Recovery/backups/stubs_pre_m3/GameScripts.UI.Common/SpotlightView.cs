using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameScripts.UI.Common
{
	[DefaultExecutionOrder(200)]
	public class SpotlightView : UIPanel, IInjectable, ICanvasRaycastFilter, IPointerDownHandler, IEventSystemHandler
	{
		private static readonly Quaternion PointingDown;

		private const float SightLineEndGap = 0.01f;

		[SerializeField]
		private RectTransform hole;

		[SerializeField]
		private RectTransform leftShade;

		[SerializeField]
		private RectTransform rightShade;

		[SerializeField]
		private RectTransform topShade;

		[SerializeField]
		private RectTransform bottomShade;

		[SerializeField]
		private RectTransform pointer;

		[SerializeField]
		private CanvasGroup pointerGroup;

		[SerializeField]
		private RectTransform pointerArrow;

		[SerializeField]
		private float minClearRadius;

		[SerializeField]
		private float clearMargin;

		[SerializeField]
		private float holeClearShare;

		[SerializeField]
		private float pointerInset;

		[SerializeField]
		private float pointerNudgeDistance;

		[SerializeField]
		[Unit(Units.Second)]
		private float pointerNudgeDuration;

		[SerializeField]
		[Unit(Units.Second)]
		private float pointerFadeDuration;

		[SerializeField]
		private float pointerLift;

		[SerializeField]
		private float pointerTurnDistance;

		[SerializeField]
		[Unit(Units.Second)]
		private float lightTurnDuration;

		[SerializeField]
		private bool blocksPressesOutsideLight;

		private ICameraService cameraService;

		private RectTransform rectTransform;

		private Collider target;

		private LayerMask sightBlockers;

		private RectTransform piece;

		private bool isPointing;

		private Vector2 lightCentre;

		private float lightRadius;

		private float lightOpening;

		private Tween lightTurn;

		private Tween pointerFade;

		private Tween pointerNudge;

		[CompilerGenerated]
		private Action m_OnPressedOutsideLight;

		private RectTransform RectTransform => null;

		public event Action OnPressedOutsideLight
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
		private void Construct(ICameraService cameraService)
		{
		}

		protected override void Awake()
		{
		}

		public void Show()
		{
		}

		public void Show(RectTransform piece)
		{
		}

		public void Show(Collider target, LayerMask sightBlockers)
		{
		}

		public void Hide()
		{
		}

		public void HideNow()
		{
		}

		private void OnDestroy()
		{
		}

		public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			return false;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		private void LateUpdate()
		{
		}

		private void FollowTarget()
		{
		}

		private void LightUpPiece()
		{
		}

		private void BlockPresses()
		{
		}

		private void LightUpTarget()
		{
		}

		private static bool IsAnyOfItOnScreen(Camera viewer, Bounds bounds, Vector3 middle)
		{
			return false;
		}

		private static bool IsOnScreen(Vector3 viewportPoint)
		{
			return false;
		}

		private static Vector3 GetCorner(Bounds bounds, int corner)
		{
			return default;
		}

		private bool IsHidden(Camera viewer, Bounds bounds)
		{
			return false;
		}

		private void PlaceLight(Vector2 size)
		{
		}

		private void PutLightInPlace()
		{
		}

		private void TurnLight()
		{
		}

		private float GetClearRadius(Camera viewer, Bounds bounds, Vector2 size)
		{
			return 0f;
		}

		private void PlaceHole(Vector2 centre, float clearRadius, Vector2 size)
		{
		}

		private void ShadeEverything(Vector2 size)
		{
		}

		private static void Shade(RectTransform shade, float xMin, float xMax, float yMin, float yMax)
		{
		}

		private void PointAt(Vector3 cameraLocalPoint, Vector2 place, Vector2 size)
		{
		}

		private static Vector2 ToLocal(Vector3 viewportPoint, Vector2 size)
		{
			return default;
		}

		private void PutPointerInPlace()
		{
		}

		private void FadePointer()
		{
		}

		private void PutPointerAway()
		{
		}

		private void StartNudge()
		{
		}

		private void KillTweens()
		{
		}
	}
}
