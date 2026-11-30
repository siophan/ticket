using System.Collections.Generic;
using System.Collections.ObjectModel;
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
		private float fadeInDuration = 0.35f;

		[SerializeField]
		private float fadeOutDuration = 0.3f;

		private readonly HashSet<object> sources = new HashSet<object>();

		private DepthOfField settings;

		private DepthOfField blur;

		private Tween fade;

		private float blurShare;

		// [recovered]
		public bool IsVisible => sources.Count > 0;

		// [recovered]
		private void Awake()
		{
			Volume volume = GetComponent<Volume>();
			volume.sharedProfile.TryGet(out settings);
			volume.profile.TryGet(out blur);
			blur.active = false;
		}

		// [recovered]
		private void LateUpdate()
		{
			if (blur.active)
			{
				ApplyBlur();
			}
		}

		// [recovered]
		private void OnDestroy()
		{
			if (fade != null)
			{
				fade.Kill();
			}
		}

		// [recovered]
		public void Show(object source)
		{
			if (sources.Add(source) && sources.Count <= 1)
			{
				FadeTo(1f, fadeInDuration);
			}
		}

		// [recovered]
		public void Hide(object source)
		{
			if (sources.Remove(source) && sources.Count <= 0)
			{
				FadeTo(0f, fadeOutDuration);
			}
		}

		// [recovered] (SwitchOff inlined in the original)
		public void HideNow(object source)
		{
			if (!sources.Remove(source) || sources.Count > 0)
			{
				return;
			}
			if (fade != null)
			{
				fade.Kill();
			}
			SwitchOff();
		}

		// [recovered:inferred] SetEase/SetUpdate calls are unresolved; ease type unknown (OutQuad assumed), SetUpdate(true) assumed
		private void FadeTo(float targetShare, float duration)
		{
			if (fade != null)
			{
				fade.Kill();
			}
			blur.active = true;
			ApplyBlur();
			fade = DOVirtual.Float(blurShare, targetShare, duration, share => blurShare = share)
				.SetEase(Ease.OutQuad)
				.SetUpdate(true)
				.SetLink(gameObject)
				.OnComplete(SwitchOffIfHidden);
		}

		// [recovered]
		private void SwitchOffIfHidden()
		{
			if (sources.Count <= 0)
			{
				SwitchOff();
			}
		}

		// [recovered]
		private void SwitchOff()
		{
			blurShare = 0f;
			blur.active = false;
		}

		// [recovered:inferred] (CopySettings inlined) focal length lerps from the parameter minimum to the authored value; the base value read is a guess (ClampedFloatParameter.min)
		private void ApplyBlur()
		{
			CopySettings();
			ClampedFloatParameter focalLength = blur.focalLength;
			focalLength.Override(Mathf.Lerp(focalLength.min, settings.focalLength.value, Mathf.Clamp01(blurShare)));
		}

		// [recovered]
		private void CopySettings()
		{
			ReadOnlyCollection<VolumeParameter> source = settings.parameters;
			ReadOnlyCollection<VolumeParameter> target = blur.parameters;
			for (int i = 0; i < source.Count; i++)
			{
				target[i].overrideState = source[i].overrideState;
				target[i].SetValue(source[i]);
			}
		}
	}
}
