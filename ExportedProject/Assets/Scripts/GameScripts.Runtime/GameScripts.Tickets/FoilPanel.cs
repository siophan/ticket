using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(BoxCollider))]
	public class FoilPanel : MonoBehaviour
	{
		[SerializeField]
		private ScratchSurface surface;

		private bool isScratchingEnabled;

		// [recovered]
		public ScratchSurface Surface => surface;

		public float BrushRadius { get; private set; }

		// [recovered]
		public bool IsScratchable
		{
			get
			{
				if (!isScratchingEnabled)
				{
					return false;
				}
				return !surface.IsRevealed;
			}
		}

		// [recovered]
		public bool IsScratchedOpen => surface.IsRevealed;

		// [recovered]
		public void EnableScratching(float strokeWidth)
		{
			isScratchingEnabled = true;
			BrushRadius = strokeWidth * 0.5f;
		}

		// [recovered]
		public void DisableScratching()
		{
			isScratchingEnabled = false;
		}
	}
}
