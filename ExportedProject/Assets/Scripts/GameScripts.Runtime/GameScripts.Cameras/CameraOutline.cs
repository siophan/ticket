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

			// [recovered]
			public OutlinedObject(MeshRenderer[] renderers)
			{
				Sources = new HashSet<object>();
				Renderers = renderers;
			}
		}

		[SerializeField]
		private RenderingLayerMask layer;

		[SerializeField]
		private float boundsPadding = 0.1f;

		private readonly Dictionary<GameObject, OutlinedObject> outlinedObjects = new Dictionary<GameObject, OutlinedObject>();

		// [recovered:inferred] default colour comes from an unreadable static (Color.white assumed); serialized anyway
		[field: SerializeField]
		public Color Color { get; private set; } = Color.white;

		[field: SerializeField]
		public Color FillColor { get; private set; } = Color.white;

		[field: SerializeField]
		public float Width { get; private set; } = 2f;

		// [recovered]
		public bool IsVisible => outlinedObjects.Count > 0;

		// [recovered]
		public uint Layer => layer;

		public float Opacity { get; set; } = 1f;

		public float FillOpacity { get; set; } = 1f;

		// [recovered]
		public Color DrawnColor => FadeBy(Color, Opacity);

		// [recovered]
		public Color DrawnFillColor => FadeBy(FillColor, FillOpacity);

		// [recovered] (PutOnLayer inlined in the original)
		public void Show(GameObject target, object source)
		{
			if (!outlinedObjects.TryGetValue(target, out OutlinedObject outlinedObject))
			{
				MeshRenderer[] renderers = target.GetComponentsInChildren<MeshRenderer>(true);
				outlinedObject = new OutlinedObject(renderers);
				outlinedObjects.Add(target, outlinedObject);
				PutOnLayer(outlinedObject.Renderers);
			}
			outlinedObject.Sources.Add(source);
		}

		// [recovered] (TakeOffLayer inlined in the original)
		public void Hide(GameObject target, object source)
		{
			if (!outlinedObjects.TryGetValue(target, out OutlinedObject outlinedObject))
			{
				return;
			}
			if (!outlinedObject.Sources.Remove(source) || outlinedObject.Sources.Count > 0)
			{
				return;
			}
			outlinedObjects.Remove(target);
			TakeOffLayer(outlinedObject.Renderers);
		}

		// [recovered] (fallback rect is an unreadable static, full viewport (0,0,1,1) assumed)
		public Rect GetViewportArea(Camera viewer)
		{
			Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
			Vector2 max = new Vector2(float.MinValue, float.MinValue);
			foreach (OutlinedObject outlinedObject in outlinedObjects.Values)
			{
				MeshRenderer[] renderers = outlinedObject.Renderers;
				for (int i = 0; i < renderers.Length; i++)
				{
					if (renderers[i] == null)
					{
						continue;
					}
					Bounds bounds = renderers[i].bounds;
					bounds.Expand(boundsPadding + boundsPadding);
					if (!TryEncloseInViewport(viewer, bounds, ref min, ref max))
					{
						return new Rect(0f, 0f, 1f, 1f);
					}
				}
			}
			return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
		}

		// [recovered]
		private static Color FadeBy(Color color, float opacity)
		{
			return new Color(color.r, color.g, color.b, opacity * color.a);
		}

		// [recovered]
		private static bool TryEncloseInViewport(Camera viewer, Bounds bounds, ref Vector2 min, ref Vector2 max)
		{
			Vector3 center = bounds.center;
			Vector3 extents = bounds.extents;
			for (int i = 0; i < 8; i++)
			{
				Vector3 corner = center + new Vector3(
					(i & 1) != 0 ? extents.x : -extents.x,
					(i & 2) != 0 ? extents.y : -extents.y,
					(i & 4) != 0 ? extents.z : -extents.z);
				Vector3 viewport = viewer.WorldToViewportPoint(corner);
				if (!(viewport.z > 0f))
				{
					return false;
				}
				min = new Vector2(Mathf.Min(min.x, viewport.x), Mathf.Min(min.y, viewport.y));
				max = new Vector2(Mathf.Max(max.x, viewport.x), Mathf.Max(max.y, viewport.y));
			}
			return true;
		}

		// [recovered]
		private void PutOnLayer(MeshRenderer[] renderers)
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].renderingLayerMask = (uint)layer | renderers[i].renderingLayerMask;
			}
		}

		// [recovered]
		private void TakeOffLayer(MeshRenderer[] renderers)
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				if (renderers[i] != null)
				{
					renderers[i].renderingLayerMask = ~(uint)layer & renderers[i].renderingLayerMask;
				}
			}
		}
	}
}
