using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Cameras
{
	[RequireComponent(typeof(Volume))]
	public class CameraDepthOfField : MonoBehaviour
	{
		[SerializeField]
		private float fadeInDuration;

		[SerializeField]
		private float fadeOutDuration;

		private readonly HashSet<object> sources;

		private DepthOfField settings;

		private DepthOfField blur;

		private Tween fade;

		private float blurShare;

		public bool IsVisible => false;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDestroy()
		{
		}

		public void Show(object source)
		{
		}

		public void Hide(object source)
		{
		}

		public void HideNow(object source)
		{
		}

		private void FadeTo(float targetShare, float duration)
		{
		}

		private void SwitchOffIfHidden()
		{
		}

		private void SwitchOff()
		{
		}

		private void ApplyBlur()
		{
		}

		private void CopySettings()
		{
		}
	}
}
