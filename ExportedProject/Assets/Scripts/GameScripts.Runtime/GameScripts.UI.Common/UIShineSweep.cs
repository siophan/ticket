using Coffee.UIExtensions;
using DG.Tweening;
using GameScripts.Core.Common;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class UIShineSweep : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private UIShiny[] layers = new UIShiny[0];

		[SerializeField]
		private float width = 0.22f;

		[SerializeField]
		private float softness = 0.9f;

		[SerializeField]
		private float brightness = 0.85f;

		[SerializeField]
		private float gloss = 1f;

		[SerializeField]
		private float angle = 120f;

		[SerializeField]
		private float sweepDuration = 1.4f;

		[SerializeField]
		private float restDuration = 1.6f;

		[SerializeField]
		private Ease ease = Ease.InOutSine;

		private Sequence sweeps;

		public bool IsSweeping => sweeps != null; // [recovered]

		[Inject]
		private void Construct() // [recovered]
		{
			enabled = true;
		}

		private void OnEnable() // [recovered]
		{
			StartSweeping();
		}

		private void OnDisable() // [recovered]
		{
			StopSweeping();
		}

		public void StartSweeping() // [recovered]
		{
			StopSweeping();
			PrepareLayers();
			sweeps = DOTween.Sequence()
				.AppendInterval(restDuration)
				.Append(DOTween.To(() => 0f, ApplyLocation, 1f, sweepDuration).SetEase(ease))
				.SetLoops(-1)
				.SetUpdate(true);
		}

		public void StopSweeping() // [recovered]
		{
			if (sweeps != null)
			{
				sweeps.Kill();
			}
			sweeps = null;
			for (int i = 0; i < layers.Length; i++)
			{
				layers[i].effectFactor = 0f;
			}
		}

		// [recovered] (width / brightness / location setters are ICF-folded addresses @1803F6610 / @1803FB720 / @1803F6340, mapped by argument)
		private void PrepareLayers()
		{
			for (int i = 0; i < layers.Length; i++)
			{
				layers[i].enabled = true;
				layers[i].width = width;
				layers[i].softness = softness;
				layers[i].brightness = brightness;
				layers[i].highlight = gloss;
				layers[i].rotation = angle;
			}
		}

		private void ApplyLocation(float location) // [recovered]
		{
			for (int i = 0; i < layers.Length; i++)
			{
				layers[i].effectFactor = location;
			}
		}
	}
}
