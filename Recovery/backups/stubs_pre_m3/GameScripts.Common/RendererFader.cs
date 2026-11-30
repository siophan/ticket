using System;
using UnityEngine;

namespace GameScripts.Common
{
	public class RendererFader : ShowerHider
	{
		[SerializeField]
		protected Renderer renderer;

		private Material initialMaterial;

		public Renderer Renderer => null;

		protected override void Initialize()
		{
		}

		public override void Show(float duration)
		{
		}

		public void Show(Color color, float duration, Action onComplete = null)
		{
		}

		public void Show(Color color)
		{
		}

		public void Show(Color color, Action onComplete)
		{
		}

		public void Show(Action onComplete)
		{
		}

		public override void ShowNow()
		{
		}

		public override void Hide(float duration)
		{
		}

		public void Hide(float duration, Action onComplete = null)
		{
		}

		public void Hide(Action onComplete)
		{
		}

		public override void HideNow()
		{
		}

		private void ResetMaterial()
		{
		}

		public void SetColor(Color color)
		{
		}

		public void SetColor(string id, Color color)
		{
		}

		public void SetColor(int id, Color color)
		{
		}

		public void SetInitialMaterial(Material material)
		{
		}
	}
}
