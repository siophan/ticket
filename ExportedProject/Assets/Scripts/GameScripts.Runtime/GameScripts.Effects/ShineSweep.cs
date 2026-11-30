using DG.Tweening;
using UnityEngine;

namespace GameScripts.Effects
{
	[RequireComponent(typeof(Renderer))]
	public class ShineSweep : MonoBehaviour
	{
		private static readonly int ShineLocationId = Shader.PropertyToID("_ShineLocation"); // [recovered]

		private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap"); // [recovered]

		[SerializeField]
		private Material shineMaterial;

		[SerializeField]
		private float duration = 0.9f; // [recovered]

		[SerializeField]
		private Ease ease = Ease.Linear; // [recovered]

		private Renderer shinyRenderer;

		private Material[] ownMaterials;

		private MaterialPropertyBlock shineProperties;

		private Tween sweep;

		public bool IsPlaying => ownMaterials != null; // [recovered]

		// [recovered]
		private Renderer ShinyRenderer
		{
			get
			{
				if ((bool)shinyRenderer)
				{
					return shinyRenderer;
				}
				return shinyRenderer = GetComponent<Renderer>();
			}
		}

		private int ShineMaterialIndex => ownMaterials.Length; // [recovered]

		// [recovered]
		private void OnDisable()
		{
			StopNow();
		}

		// [recovered] (ApplyShineLocation(0) inlined)
		public void Play()
		{
			StopNow();
			AddShineMaterial();
			ApplyShineLocation(0f);
			sweep = DOTween.To(() => 0f, ApplyShineLocation, 1f, duration).SetEase(ease).SetLink(gameObject).OnComplete(StopNow);
		}

		// [recovered] (the shine material is appended after the renderer's own materials)
		private void AddShineMaterial()
		{
			ownMaterials = ShinyRenderer.sharedMaterials;
			Material[] materials = new Material[ownMaterials.Length + 1];
			ownMaterials.CopyTo(materials, 0);
			materials[ownMaterials.Length] = shineMaterial;
			ShinyRenderer.sharedMaterials = materials;
			if (shineProperties == null)
			{
				shineProperties = new MaterialPropertyBlock();
			}
			shineProperties.Clear();
			shineProperties.SetTexture(BaseMapId, ownMaterials[0].GetTexture(BaseMapId));
		}

		// [recovered]
		private void ApplyShineLocation(float location)
		{
			shineProperties.SetFloat(ShineLocationId, location);
			ShinyRenderer.SetPropertyBlock(shineProperties, ShineMaterialIndex);
		}

		// [recovered]
		private void StopNow()
		{
			if (sweep != null)
			{
				sweep.Kill();
			}
			sweep = null;
			if (ownMaterials != null)
			{
				ShinyRenderer.SetPropertyBlock(null, ShineMaterialIndex);
				ShinyRenderer.sharedMaterials = ownMaterials;
				ownMaterials = null;
			}
		}
	}
}
