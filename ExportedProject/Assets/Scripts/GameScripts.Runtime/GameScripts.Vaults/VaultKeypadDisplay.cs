using DG.Tweening;
using TMPro;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class VaultKeypadDisplay : MonoBehaviour
	{
		private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor"); // [recovered]

		[SerializeField]
		private TMP_Text code;

		[SerializeField]
		private Renderer screen;

		[SerializeField]
		[ColorUsage(false, true)]
		private Color acceptedBacklight = new Color(0.25f, 1f, 0.35f, 1f);

		[SerializeField]
		[ColorUsage(false, true)]
		private Color rejectedBacklight = new Color(1.2f, 0.12f, 0.08f, 1f);

		[SerializeField]
		private float backlightFadeDuration = 0.08f;

		private Color idleBacklight;

		private Material screenMaterial;

		private Tween backlightFade;

		// [recovered]
		private Material ScreenMaterial
		{
			get
			{
				if ((bool)screenMaterial)
				{
					return screenMaterial;
				}
				return screenMaterial = screen.material;
			}
		}

		// [recovered]
		private void Awake()
		{
			idleBacklight = screen.sharedMaterial.GetColor(EmissionColorId);
		}

		// [recovered]
		private void OnDestroy()
		{
			backlightFade?.Kill();
			if ((bool)screenMaterial)
			{
				Object.Destroy(screenMaterial);
			}
		}

		// [recovered]
		public void ShowCode(string typedCode)
		{
			code.text = typedCode;
		}

		// [recovered]
		public void ShowIdle()
		{
			FadeBacklightTo(idleBacklight);
		}

		// [recovered]
		public void ShowOff()
		{
			FadeBacklightTo(Color.black);
		}

		// [recovered]
		public void ShowAccepted()
		{
			FadeBacklightTo(acceptedBacklight);
		}

		// [recovered]
		public void ShowRejected()
		{
			FadeBacklightTo(rejectedBacklight);
		}

		// [recovered]
		private void FadeBacklightTo(Color backlight)
		{
			backlightFade?.Kill();
			backlightFade = ScreenMaterial.DOColor(backlight, EmissionColorId, backlightFadeDuration).SetLink(gameObject);
		}
	}
}
