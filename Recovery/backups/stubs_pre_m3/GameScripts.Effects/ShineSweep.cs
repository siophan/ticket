using DG.Tweening;
using UnityEngine;

namespace GameScripts.Effects
{
	[RequireComponent(typeof(Renderer))]
	public class ShineSweep : MonoBehaviour
	{
		private static readonly int ShineLocationId;

		private static readonly int BaseMapId;

		[SerializeField]
		private Material shineMaterial;

		[SerializeField]
		private float duration;

		[SerializeField]
		private Ease ease;

		private Renderer shinyRenderer;

		private Material[] ownMaterials;

		private MaterialPropertyBlock shineProperties;

		private Tween sweep;

		public bool IsPlaying => false;

		private Renderer ShinyRenderer => null;

		private int ShineMaterialIndex => 0;

		private void OnDisable()
		{
		}

		public void Play()
		{
		}

		private void AddShineMaterial()
		{
		}

		private void ApplyShineLocation(float location)
		{
		}

		private void StopNow()
		{
		}
	}
}
