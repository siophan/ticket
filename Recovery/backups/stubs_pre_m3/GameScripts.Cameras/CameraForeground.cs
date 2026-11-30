using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Cameras
{
	public class CameraForeground : MonoBehaviour
	{
		private class ForegroundObject
		{
			public readonly Renderer[] Renderers;

			public readonly HashSet<object> Sources;

			public ForegroundObject(Renderer[] renderers)
			{
			}
		}

		[SerializeField]
		private RenderingLayerMask layer;

		private readonly Dictionary<GameObject, ForegroundObject> foregroundObjects;

		private readonly List<GameObject> targetsToHide;

		public bool IsVisible => false;

		public uint Layer => 0u;

		public void Show(GameObject target, object source)
		{
		}

		public void Hide(GameObject target, object source)
		{
		}

		public void HideAll(object source)
		{
		}

		private void PutOnLayer(Renderer[] renderers)
		{
		}

		private void TakeOffLayer(Renderer[] renderers)
		{
		}
	}
}
