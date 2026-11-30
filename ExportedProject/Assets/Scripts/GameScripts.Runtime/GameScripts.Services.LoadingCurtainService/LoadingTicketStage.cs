using DG.Tweening;
using UnityEngine;

namespace GameScripts.Services.LoadingCurtainService
{
	public class LoadingTicketStage : MonoBehaviour
	{
		[SerializeField]
		private Transform turntable;

		// [recovered] ctor initial value
		[SerializeField]
		private float turnDuration = 10f;

		private Tween turn;

		public bool IsVisible { get; private set; }

		// [recovered]
		private void Awake()
		{
			if (!IsVisible)
			{
				gameObject.SetActive(false);
			}
		}

		// [recovered]
		private void OnDisable()
		{
			StopTurning();
		}

		// [recovered]
		public void Show()
		{
			if (!IsVisible)
			{
				IsVisible = true;
				gameObject.SetActive(true);
				StartTurning();
			}
		}

		// [recovered]
		public void Hide()
		{
			IsVisible = false;
			gameObject.SetActive(false);
		}

		// [recovered] endless unscaled 360 deg spin
		private void StartTurning()
		{
			turntable.localRotation = Quaternion.identity;
			turn = turntable.DOLocalRotate(new Vector3(0f, 360f, 0f), turnDuration, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Restart).SetEase(Ease.Linear).SetUpdate(true);
		}

		// [recovered]
		private void StopTurning()
		{
			turn?.Kill();
			turn = null;
		}
	}
}
