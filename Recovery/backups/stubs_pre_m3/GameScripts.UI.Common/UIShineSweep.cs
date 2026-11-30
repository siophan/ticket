using Coffee.UIExtensions;
using DG.Tweening;
using GameScripts.Core.Common;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class UIShineSweep : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private UIShiny[] layers;

		[SerializeField]
		private float width;

		[SerializeField]
		private float softness;

		[SerializeField]
		private float brightness;

		[SerializeField]
		private float gloss;

		[SerializeField]
		private float angle;

		[SerializeField]
		private float sweepDuration;

		[SerializeField]
		private float restDuration;

		[SerializeField]
		private Ease ease;

		private Sequence sweeps;

		public bool IsSweeping => false;

		[Inject]
		private void Construct()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void StartSweeping()
		{
		}

		public void StopSweeping()
		{
		}

		private void PrepareLayers()
		{
		}

		private void ApplyLocation(float location)
		{
		}
	}
}
