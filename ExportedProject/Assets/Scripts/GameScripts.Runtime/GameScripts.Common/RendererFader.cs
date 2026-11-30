using System;
using DG.Tweening;
using GameScripts.Utilities.Extensions;
using UnityEngine;

namespace GameScripts.Common
{
	public class RendererFader : ShowerHider
	{
		[SerializeField]
		protected Renderer renderer;

		private Material initialMaterial;

		public Renderer Renderer => renderer;

		// [recovered]
		protected override void Initialize()
		{
			if (!renderer)
			{
				renderer = GetComponent<Renderer>();
			}
			initialMaterial = renderer.sharedMaterial;
			base.Initialize();
		}

		// [recovered]
		public override void Show(float duration)
		{
			base.Show(duration);
			if (showAlwaysFromInitialValue)
			{
				renderer.material = initialMaterial;
			}
			renderer.enabled = true;
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(renderer.material.DOFade(initialMaterial.color.a, duration))
				.AppendCallback(ResetMaterial);
		}

		// [recovered]
		public void Show(Color color, float duration, Action onComplete = null)
		{
			base.Show(duration);
			if (showAlwaysFromInitialValue)
			{
				renderer.material = initialMaterial;
			}
			renderer.enabled = true;
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(renderer.material.DOColor(color, duration))
				.AppendCallback(() =>
				{
					renderer.material = initialMaterial;
					onComplete?.Invoke();
				});
		}

		// [recovered]
		public void Show(Color color)
		{
			Show(color, defaultDuration);
		}

		// [recovered]
		public void Show(Color color, Action onComplete)
		{
			Show(color, defaultDuration, onComplete);
		}

		// [recovered]
		public void Show(Action onComplete)
		{
			Show(initialMaterial.color, defaultDuration, onComplete);
		}

		// [recovered]
		public override void ShowNow()
		{
			base.ShowNow();
			DOTween.Kill(tweenId);
			renderer.material.color = initialMaterial.color;
			renderer.enabled = true;
		}

		// [recovered]
		public override void Hide(float duration)
		{
			base.Hide(duration);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(renderer.material.DOFade(0f, duration))
				.AppendCallback(() => renderer.enabled = false);
		}

		// [recovered]
		public void Hide(float duration, Action onComplete = null)
		{
			base.Hide(duration);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(renderer.material.DOFade(0f, duration))
				.AppendCallback(() =>
				{
					renderer.enabled = false;
					onComplete?.Invoke();
				});
		}

		// [recovered]
		public void Hide(Action onComplete)
		{
			base.Hide(defaultDuration);
			DOTween.Kill(tweenId);
			DOTween.Sequence().SetId(tweenId)
				.Append(renderer.material.DOFade(0f, defaultDuration))
				.AppendCallback(() =>
				{
					renderer.enabled = false;
					onComplete?.Invoke();
				});
		}

		// [recovered]
		public override void HideNow()
		{
			base.HideNow();
			DOTween.Kill(tweenId);
			renderer.material.color = initialMaterial.color.SetA(0f);
			renderer.enabled = false;
		}

		// [recovered]
		private void ResetMaterial()
		{
			renderer.material = initialMaterial;
		}

		// [recovered]
		public void SetColor(Color color)
		{
			initialMaterial.color = color;
		}

		// [recovered]
		public void SetColor(string id, Color color)
		{
			initialMaterial.SetColor(id, color);
		}

		// [recovered]
		public void SetColor(int id, Color color)
		{
			initialMaterial.SetColor(id, color);
		}

		// [recovered]
		public void SetInitialMaterial(Material material)
		{
			initialMaterial = material;
		}
	}
}
