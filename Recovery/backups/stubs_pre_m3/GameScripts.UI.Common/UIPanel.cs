using DG.Tweening;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public abstract class UIPanel : MonoBehaviour
	{
		[SerializeField]
		private GameObject root;

		[SerializeField]
		private CanvasGroup canvasGroup;

		[SerializeField]
		private float fadeDuration;

		private Tween fade;

		public bool IsVisible { get; private set; }

		protected CanvasGroup CanvasGroup => null;

		protected float FadeDuration => 0f;

		private GameObject Root => null;

		private bool CanFade => false;

		protected virtual void Awake()
		{
		}

		protected void ShowRoot()
		{
		}

		protected void HideRoot()
		{
		}

		protected void HideRootNow()
		{
		}

		private void DeactivateRoot()
		{
		}

		private void KillFade()
		{
		}

		private void HideUnlessVisible()
		{
		}
	}
}
