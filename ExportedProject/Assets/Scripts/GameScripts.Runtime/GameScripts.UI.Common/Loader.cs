using DG.Tweening;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class Loader : MonoBehaviour
	{
		[SerializeField]
		private RectTransform rectTransform;

		[SerializeField]
		private float cycleDuration = 0.8f;

		public void Play() // [recovered]
		{
			DOTween.Kill(rectTransform);
			rectTransform.localRotation = Quaternion.identity;
			rectTransform.DOLocalRotate(new Vector3(0f, 0f, -360f), cycleDuration, RotateMode.FastBeyond360)
				.SetLoops(-1, LoopType.Restart)
				.SetEase(Ease.Linear);
		}

		public void Stop() // [recovered]
		{
			DOTween.Kill(rectTransform);
		}

		public void ShowAndPlay() // [recovered]
		{
			gameObject.SetActive(true);
			Play();
		}

		public void HideAndStop() // [recovered]
		{
			gameObject.SetActive(false);
			Stop();
		}
	}
}
