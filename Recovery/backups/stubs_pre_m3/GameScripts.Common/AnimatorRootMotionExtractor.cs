using UnityEngine;

namespace GameScripts.Common
{
	[RequireComponent(typeof(Animator))]
	public class AnimatorRootMotionExtractor : MonoBehaviour
	{
		[SerializeField]
		private float deltaMultiplier;

		private Vector3 rootMotionDelta;

		private Animator animator;

		public Vector3 RootMotionDelta => default;

		private void Awake()
		{
		}

		private void OnAnimatorMove()
		{
		}
	}
}
