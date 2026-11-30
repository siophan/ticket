using UnityEngine;

namespace GameScripts.Common
{
	[RequireComponent(typeof(Animator))]
	public class AnimatorRootMotionExtractor : MonoBehaviour
	{
		[SerializeField]
		private float deltaMultiplier = 1f;

		private Vector3 rootMotionDelta;

		private Animator animator;

		// [recovered:inferred] component layout garbled; returns delta with z zeroed
		public Vector3 RootMotionDelta => new Vector3(rootMotionDelta.x, rootMotionDelta.y, 0f);

		// [recovered]
		private void Awake()
		{
			animator = GetComponent<Animator>();
		}

		// [recovered:inferred] stores forward (z) root motion scaled by deltaMultiplier, keeps the model in place
		private void OnAnimatorMove()
		{
			animator.ApplyBuiltinRootMotion();
			Vector3 deltaPosition = animator.deltaPosition;
			rootMotionDelta = new Vector3(deltaPosition.x, deltaPosition.y, deltaMultiplier * deltaPosition.z);
			transform.localPosition = Vector3.zero;
		}
	}
}
