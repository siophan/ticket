using System;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	[DefaultExecutionOrder(200)]
	public class SpotlightView : UIPanel, IInjectable, ICanvasRaycastFilter, IPointerDownHandler, IEventSystemHandler
	{
		private static readonly Quaternion PointingDown = Quaternion.Euler(0f, 0f, -90f);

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
		private float minClearRadius = 70f;

		[SerializeField]
		private float clearMargin = 1.15f;

		[SerializeField]
		private float holeClearShare = 0.55f;

		[SerializeField]
		private float pointerInset = 90f;

		[SerializeField]
		private float pointerNudgeDistance = 10f;

		[SerializeField]
		[Unit(Units.Second)]
		private float pointerNudgeDuration = 0.5f;

		[SerializeField]
		[Unit(Units.Second)]
		private float pointerFadeDuration = 0.15f;

		[SerializeField]
		private float pointerLift = 60f;

		[SerializeField]
		private float pointerTurnDistance = 120f;

		[SerializeField]
		[Unit(Units.Second)]
		private float lightTurnDuration = 0.25f;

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

		private float lightOpening = 1f;

		private Tween lightTurn;

		private Tween pointerFade;

		private Tween pointerNudge;

		private RectTransform RectTransform // [recovered]
		{
			get
			{
				if ((bool)rectTransform)
				{
					return rectTransform;
				}
				return rectTransform = (RectTransform)transform;
			}
		}

		public event Action OnPressedOutsideLight; // [recovered]

		[Inject]
		private void Construct(ICameraService cameraService) // [recovered]
		{
			this.cameraService = cameraService;
		}

		protected override void Awake() // [recovered]
		{
			base.Awake();
			if (blocksPressesOutsideLight)
			{
				BlockPresses();
			}
		}

		public void Show() // [recovered]
		{
			target = null;
			piece = null;
			ShadeEverything(RectTransform.rect.size);
			PutPointerAway();
			ShowRoot();
		}

		public void Show(RectTransform piece) // [recovered]
		{
			target = null;
			this.piece = piece;
			LightUpPiece();
			PutPointerAway();
			ShowRoot();
		}

		public void Show(Collider target, LayerMask sightBlockers) // [recovered]
		{
			bool wasFollowingTarget = IsVisible && (bool)this.target;
			bool wasPointing = isPointing;
			this.target = target;
			this.sightBlockers = sightBlockers;
			piece = null;
			LightUpTarget();
			if (wasFollowingTarget)
			{
				if (isPointing != wasPointing)
				{
					FadePointer();
					TurnLight();
				}
			}
			else
			{
				PutPointerInPlace();
				PutLightInPlace();
			}
			StartNudge();
			ShowRoot();
		}

		public void Hide() // [recovered]
		{
			HideRoot();
		}

		public void HideNow() // [recovered]
		{
			KillTweens();
			HideRootNow();
		}

		private void OnDestroy() // [recovered]
		{
			KillTweens();
		}

		public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) // [recovered]
		{
			if (!IsVisible)
			{
				return false;
			}
			if (!piece)
			{
				return true;
			}
			return !RectTransformUtility.RectangleContainsScreenPoint(piece, screenPoint, eventCamera);
		}

		public void OnPointerDown(PointerEventData eventData) // [recovered]
		{
			OnPressedOutsideLight?.Invoke();
		}

		private void LateUpdate() // [recovered]
		{
			if ((bool)target)
			{
				FollowTarget();
			}
			else if ((bool)piece)
			{
				LightUpPiece();
			}
		}

		private void FollowTarget() // [recovered]
		{
			bool wasPointing = isPointing;
			LightUpTarget();
			if (isPointing != wasPointing)
			{
				FadePointer();
				TurnLight();
			}
		}

		private void LightUpPiece() // [recovered]
		{
			Vector2 size = RectTransform.rect.size;
			Vector2 centre = RectTransform.InverseTransformPoint(piece.TransformPoint(piece.rect.center));
			Vector2 extent = RectTransform.InverseTransformVector(piece.TransformVector(piece.rect.size));
			float clearRadius = Mathf.Max(minClearRadius, extent.magnitude * 0.5f * clearMargin);
			PlaceHole(centre, clearRadius, size);
		}

		private void BlockPresses() // [recovered]
		{
			CanvasGroup[] groups = GetComponentsInChildren<CanvasGroup>(true);
			for (int i = 0; i < groups.Length; i++)
			{
				groups[i].blocksRaycasts = true;
			}
			hole.GetComponent<Graphic>().raycastTarget = true;
			leftShade.GetComponent<Graphic>().raycastTarget = true;
			rightShade.GetComponent<Graphic>().raycastTarget = true;
			topShade.GetComponent<Graphic>().raycastTarget = true;
			bottomShade.GetComponent<Graphic>().raycastTarget = true;
		}

		private void LightUpTarget() // [recovered] (ICameraService slot 0 = MainCamera)
		{
			Vector2 size = RectTransform.rect.size;
			Camera camera = cameraService.MainCamera.Camera;
			Bounds bounds = target.bounds;
			Vector3 middle = camera.WorldToViewportPoint(bounds.center);
			isPointing = !IsAnyOfItOnScreen(camera, bounds, middle) || IsHidden(camera, bounds);
			if (!isPointing)
			{
				lightCentre = ToLocal(middle, size);
				lightRadius = GetClearRadius(camera, bounds, size);
			}
			else
			{
				Vector3 cameraLocalPoint = camera.transform.InverseTransformPoint(bounds.center);
				PointAt(cameraLocalPoint, ToLocal(middle, size), size);
			}
			PlaceLight(size);
		}

		private static bool IsAnyOfItOnScreen(Camera viewer, Bounds bounds, Vector3 middle) // [recovered]
		{
			if (!(0f < middle.z))
			{
				return false;
			}
			if (IsOnScreen(middle))
			{
				return true;
			}
			for (int i = 0; i < 8; i++)
			{
				if (IsOnScreen(viewer.WorldToViewportPoint(GetCorner(bounds, i))))
				{
					return true;
				}
			}
			return false;
		}

		private static bool IsOnScreen(Vector3 viewportPoint) // [recovered]
		{
			if (viewportPoint.z > 0f && !(viewportPoint.x < 0f) && !(1f < viewportPoint.x) && !(viewportPoint.y < 0f))
			{
				return !(1f < viewportPoint.y);
			}
			return false;
		}

		private static Vector3 GetCorner(Bounds bounds, int corner) // [recovered]
		{
			float x = (corner & 1) != 0 ? 1f : -1f;
			float y = (corner & 2) != 0 ? 1f : -1f;
			float z = (corner & 4) != 0 ? 1f : -1f;
			Vector3 center = bounds.center;
			Vector3 extents = bounds.extents;
			return new Vector3(center.x + x * extents.x, center.y + y * extents.y, center.z + z * extents.z);
		}

		private bool IsHidden(Camera viewer, Bounds bounds) // [recovered]
		{
			Vector3 eye = viewer.transform.position;
			Vector3 closest = bounds.ClosestPoint(eye);
			Vector3 toTarget = closest - eye;
			float distance = toTarget.magnitude - SightLineEndGap;
			if (!(distance > 0f))
			{
				return false;
			}
			return Physics.Raycast(eye, toTarget.normalized, distance, sightBlockers, QueryTriggerInteraction.Ignore);
		}

		private void PlaceLight(Vector2 size) // [recovered]
		{
			if (!(lightOpening > 0f))
			{
				ShadeEverything(size);
				return;
			}
			PlaceHole(lightCentre, lightOpening * lightRadius, size);
		}

		private void PutLightInPlace() // [recovered]
		{
			if (lightTurn != null)
			{
				lightTurn.Kill();
			}
			lightTurn = null;
			lightOpening = isPointing ? 0f : 1f;
			PlaceLight(RectTransform.rect.size);
		}

		private void TurnLight() // [recovered]
		{
			if (lightTurn != null)
			{
				lightTurn.Kill();
			}
			lightTurn = DOTween.To(() => lightOpening, opening => lightOpening = opening, isPointing ? 0f : 1f, lightTurnDuration)
				.SetUpdate(true)
				.SetLink(gameObject);
		}

		private float GetClearRadius(Camera viewer, Bounds bounds, Vector2 size) // [recovered]
		{
			float xMin = float.MaxValue;
			float yMin = float.MaxValue;
			float xMax = float.MinValue;
			float yMax = float.MinValue;
			for (int i = 0; i < 8; i++)
			{
				Vector3 viewportPoint = viewer.WorldToViewportPoint(GetCorner(bounds, i));
				if (0f < viewportPoint.z)
				{
					Vector2 local = ToLocal(viewportPoint, size);
					xMin = Mathf.Min(xMin, local.x);
					yMin = Mathf.Min(yMin, local.y);
					xMax = Mathf.Max(xMax, local.x);
					yMax = Mathf.Max(yMax, local.y);
				}
			}
			float diagonal = new Vector2(xMax - xMin, yMax - yMin).magnitude;
			return Mathf.Max(minClearRadius, diagonal * 0.5f * clearMargin);
		}

		private void PlaceHole(Vector2 centre, float clearRadius, Vector2 size) // [recovered]
		{
			float holeRadius = clearRadius / holeClearShare;
			hole.anchoredPosition = centre;
			hole.sizeDelta = Vector2.one * (holeRadius + holeRadius);
			float halfWidth = size.x * 0.5f;
			float halfHeight = size.y * 0.5f;
			float xMin = Mathf.Clamp(centre.x - holeRadius, -halfWidth, halfWidth);
			float xMax = Mathf.Clamp(centre.x + holeRadius, -halfWidth, halfWidth);
			float yMin = Mathf.Clamp(centre.y - holeRadius, -halfHeight, halfHeight);
			float yMax = Mathf.Clamp(centre.y + holeRadius, -halfHeight, halfHeight);
			Shade(leftShade, -halfWidth, xMin, -halfHeight, halfHeight);
			Shade(rightShade, xMax, halfWidth, -halfHeight, halfHeight);
			Shade(topShade, xMin, xMax, yMax, halfHeight);
			Shade(bottomShade, xMin, xMax, -halfHeight, yMin);
		}

		private void ShadeEverything(Vector2 size) // [recovered]
		{
			float halfWidth = size.x * 0.5f;
			float halfHeight = size.y * 0.5f;
			hole.sizeDelta = Vector2.zero;
			Shade(leftShade, -halfWidth, halfWidth, -halfHeight, halfHeight);
			Shade(rightShade, 0f, 0f, 0f, 0f);
			Shade(topShade, 0f, 0f, 0f, 0f);
			Shade(bottomShade, 0f, 0f, 0f, 0f);
		}

		private static void Shade(RectTransform shade, float xMin, float xMax, float yMin, float yMax) // [recovered]
		{
			shade.anchoredPosition = new Vector2((xMin + xMax) * 0.5f, (yMin + yMax) * 0.5f);
			shade.sizeDelta = new Vector2(Mathf.Max(0f, xMax - xMin), Mathf.Max(0f, yMax - yMin));
		}

		private void PointAt(Vector3 cameraLocalPoint, Vector2 place, Vector2 size) // [recovered]
		{
			Vector2 direction = cameraLocalPoint.z > 0f
				? new Vector2(cameraLocalPoint.x, cameraLocalPoint.y)
				: new Vector2(cameraLocalPoint.x < 0f ? -1f : 1f, 0f);
			direction = direction.normalized;
			float reachX = size.x * 0.5f - pointerInset;
			float reachY = size.y * 0.5f - pointerInset;
			Quaternion edgeRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
			if (cameraLocalPoint.z > 0f)
			{
				float room = Mathf.Min(reachX - Mathf.Abs(place.x), reachY - Mathf.Abs(place.y));
				if (room > 0f)
				{
					float t = Mathf.Clamp01(room / pointerTurnDistance);
					pointer.anchoredPosition = place + Vector2.up * (t * pointerLift);
					pointer.localRotation = Quaternion.Slerp(edgeRotation, PointingDown, t);
					return;
				}
			}
			float scaleX = Mathf.Abs(direction.x) > 0.0001f ? reachX / Mathf.Abs(direction.x) : float.MaxValue;
			float scaleY = Mathf.Abs(direction.y) > 0.0001f ? reachY / Mathf.Abs(direction.y) : float.MaxValue;
			float scale = Mathf.Min(scaleX, scaleY);
			pointer.anchoredPosition = direction * scale;
			pointer.localRotation = edgeRotation;
		}

		private static Vector2 ToLocal(Vector3 viewportPoint, Vector2 size) // [recovered]
		{
			return new Vector2((viewportPoint.x - 0.5f) * size.x, (viewportPoint.y - 0.5f) * size.y);
		}

		private void PutPointerInPlace() // [recovered]
		{
			if (pointerFade != null)
			{
				pointerFade.Kill();
			}
			pointerFade = null;
			pointerGroup.alpha = isPointing ? 1f : 0f;
		}

		private void FadePointer() // [recovered]
		{
			if (pointerFade != null)
			{
				pointerFade.Kill();
			}
			pointerFade = pointerGroup.DOFade(isPointing ? 1f : 0f, pointerFadeDuration).SetUpdate(true).SetLink(gameObject);
		}

		private void PutPointerAway() // [recovered]
		{
			bool wasPointing = isPointing;
			isPointing = false;
			if (IsVisible)
			{
				if (wasPointing)
				{
					FadePointer();
				}
			}
			else
			{
				PutPointerInPlace();
			}
		}

		private void StartNudge() // [recovered]
		{
			if (pointerNudge == null)
			{
				pointerArrow.anchoredPosition = Vector2.zero;
				pointerNudge = pointerArrow.DOAnchorPosX(pointerNudgeDistance, pointerNudgeDuration)
					.SetEase(Ease.InOutSine)
					.SetLoops(-1, LoopType.Yoyo)
					.SetUpdate(true)
					.SetLink(gameObject, LinkBehaviour.PauseOnDisablePlayOnEnable);
			}
		}

		private void KillTweens() // [recovered]
		{
			if (lightTurn != null)
			{
				lightTurn.Kill();
			}
			lightTurn = null;
			if (pointerFade != null)
			{
				pointerFade.Kill();
			}
			pointerFade = null;
			if (pointerNudge != null)
			{
				pointerNudge.Kill();
			}
			pointerNudge = null;
		}
	}
}
