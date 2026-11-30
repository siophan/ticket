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
		private float rise;

		[SerializeField]
		private float stagger;

		private Vector3[] places;

		private Sequence slide;

		private Player watcher;

		public bool IsShown { get; private set; }

		private Vector3[] Places => null;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDestroy()
		{
		}

		public void Show(Player player, float coverTime)
		{
		}

		public void Hide()
		{
		}

		private void FollowEyes()
		{
		}

		private Vector3[] ReadPlaces()
		{
			return null;
		}
	}
}
