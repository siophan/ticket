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

			// [recovered]
			public ForegroundObject(Renderer[] renderers)
			{
				Sources = new HashSet<object>();
				Renderers = renderers;
			}
		}

		[SerializeField]
		private RenderingLayerMask layer;

		private readonly Dictionary<GameObject, ForegroundObject> foregroundObjects = new Dictionary<GameObject, ForegroundObject>();

		private readonly List<GameObject> targetsToHide = new List<GameObject>();

		// [recovered]
		public bool IsVisible => foregroundObjects.Count > 0;

		// [recovered]
		public uint Layer => layer;

		// [recovered] (PutOnLayer inlined in the original)
		public void Show(GameObject target, object source)
		{
			if (!foregroundObjects.TryGetValue(target, out ForegroundObject foregroundObject))
			{
				Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
				foregroundObject = new ForegroundObject(renderers);
				foregroundObjects.Add(target, foregroundObject);
				PutOnLayer(foregroundObject.Renderers);
			}
			foregroundObject.Sources.Add(source);
		}

		// [recovered] (TakeOffLayer inlined in the original)
		public void Hide(GameObject target, object source)
		{
			if (!foregroundObjects.TryGetValue(target, out ForegroundObject foregroundObject))
			{
				return;
			}
			if (!foregroundObject.Sources.Remove(source) || foregroundObject.Sources.Count > 0)
			{
				return;
			}
			foregroundObjects.Remove(target);
			TakeOffLayer(foregroundObject.Renderers);
		}

		// [recovered]
		public void HideAll(object source)
		{
			targetsToHide.Clear();
			targetsToHide.AddRange(foregroundObjects.Keys);
			for (int i = 0; i < targetsToHide.Count; i++)
			{
				Hide(targetsToHide[i], source);
			}
		}

		// [recovered]
		private void PutOnLayer(Renderer[] renderers)
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].renderingLayerMask = (uint)layer | renderers[i].renderingLayerMask;
			}
		}

		// [recovered]
		private void TakeOffLayer(Renderer[] renderers)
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
