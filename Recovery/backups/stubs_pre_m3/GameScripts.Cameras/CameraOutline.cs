using System.Collections.Generic;
using UnityEngine;

namespace GameScripts.Cameras
{
	public class CameraOutline : MonoBehaviour
	{
		private class OutlinedObject
		{
			public readonly HashSet<object> Sources;

			public readonly MeshRenderer[] Renderers;

			public OutlinedObject(MeshRenderer[] renderers)
			{
			}
		}

		[SerializeField]
		private RenderingLayerMask layer;

		[SerializeField]
		private float boundsPadding;

		private readonly Dictionary<GameObject, OutlinedObject> outlinedObjects;

		[field: SerializeField]
		public Color Color { get; private set; }

		[field: SerializeField]
		public Color FillColor { get; private set; }

		[field: SerializeField]
		public float Width { get; private set; }

		public bool IsVisible => false;

		public uint Layer => 0u;

		public float Opacity { get; set; }

		public float FillOpacity { get; set; }

		public Color DrawnColor => default;

		public Color DrawnFillColor => default;

		public void Show(GameObject target, object source)
		{
		}

		public void Hide(GameObject target, object source)
		{
		}

		public Rect GetViewportArea(Camera viewer)
		{
			return default;
		}

		private static Color FadeBy(Color color, float opacity)
		{
			return default;
		}

		private static bool TryEncloseInViewport(Camera viewer, Bounds bounds, ref Vector2 min, ref Vector2 max)
		{
			return false;
		}

		private void PutOnLayer(MeshRenderer[] renderers)
		{
		}

		private void TakeOffLayer(MeshRenderer[] renderers)
		{
		}
	}
}
