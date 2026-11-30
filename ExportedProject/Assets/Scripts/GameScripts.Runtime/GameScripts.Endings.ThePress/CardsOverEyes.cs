using DG.Tweening;
using GameScripts.Players;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameScripts.Endings.ThePress
{
	public class CardsOverEyes : MonoBehaviour
	{
		[SerializeField]
		private Transform[] cards;

		[SerializeField]
		private GameObject darkness;

		[SerializeField]
		[Unit(Units.Meter)]
		private float rise = 0.35f;

		[SerializeField]
		private float stagger = 0.35f;

		private Vector3[] places;

		private Sequence slide;

		private Player watcher;

		public bool IsShown { get; private set; }

		// [recovered]
		private Vector3[] Places => places ?? (places = ReadPlaces());

		// [recovered]
		private void Awake()
		{
			_ = Places;
			if (!IsShown)
			{
				gameObject.SetActive(false);
			}
		}

		// [recovered]
		private void LateUpdate()
		{
			FollowEyes();
		}

		// [recovered]
		private void OnDestroy()
		{
			slide?.Kill();
		}

		// [recovered]
		public void Show(Player player, float coverTime)
		{
			watcher = player;
			IsShown = true;
			gameObject.SetActive(true);
			darkness.SetActive(false);
			FollowEyes();
			slide?.Kill();
			slide = DOTween.Sequence();
			float duration = coverTime / ((cards.Length - 1) * stagger + 1f);
			for (int i = 0; i < cards.Length; i++)
			{
				cards[i].localPosition = Places[i] + Vector3.down * rise;
				slide.Insert(i * stagger * duration, cards[i].DOLocalMove(Places[i], duration).SetEase(Ease.OutQuad));
			}
			slide.AppendCallback(() => darkness.SetActive(true));
		}

		// [recovered]
		public void Hide()
		{
			IsShown = false;
			watcher = null;
			slide?.Kill();
			gameObject.SetActive(false);
		}

		// [recovered]
		private void FollowEyes()
		{
			if (watcher)
			{
				transform.SetPositionAndRotation(watcher.Look.EyePosition, watcher.Look.EyeRotation);
			}
		}

		// [recovered]
		private Vector3[] ReadPlaces()
		{
			Vector3[] result = new Vector3[cards.Length];
			for (int i = 0; i < cards.Length; i++)
			{
				result[i] = cards[i].localPosition;
			}
			return result;
		}
	}
}
