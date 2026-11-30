using UnityEngine;

namespace GameScripts.Tickets
{
	[RequireComponent(typeof(BoxCollider))]
	public class FoilPanel : MonoBehaviour
	{
		[SerializeField]
		private ScratchSurface surface;

		private bool isScratchingEnabled;

		public ScratchSurface Surface => null;

		public float BrushRadius { get; private set; }

		public bool IsScratchable => false;

		public bool IsScratchedOpen => false;

		public void EnableScratching(float strokeWidth)
		{
		}

		public void DisableScratching()
		{
		}
	}
}
