using DG.Tweening;
using TMPro;
using UnityEngine;

namespace GameScripts.Vaults
{
	public class VaultKeypadDisplay : MonoBehaviour
	{
		private static readonly int EmissionColorId;

		[SerializeField]
		private TMP_Text code;

		[SerializeField]
		private Renderer screen;

		[SerializeField]
		[ColorUsage(false, true)]
		private Color acceptedBacklight;

		[SerializeField]
		[ColorUsage(false, true)]
		private Color rejectedBacklight;

		[SerializeField]
		private float backlightFadeDuration;

		private Color idleBacklight;

		private Material screenMaterial;

		private Tween backlightFade;

		private Material ScreenMaterial => null;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void ShowCode(string typedCode)
		{
		}

		public void ShowIdle()
		{
		}

		public void ShowOff()
		{
		}

		public void ShowAccepted()
		{
		}

		public void ShowRejected()
		{
		}

		private void FadeBacklightTo(Color backlight)
		{
		}
	}
}
