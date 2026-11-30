using UnityEngine;

namespace GameScripts.UI.Buttons
{
	public class CubequadButtonLoading : CubequadButton
	{
		[Header("CubequadButtonLoading")]
		[SerializeField]
		private RectTransform loader;

		[SerializeField]
		private float loaderSpinSpeed;

		private void LateUpdate()
		{
		}

		public void SetLoading()
		{
		}

		public void SetReady()
		{
		}

		private void RotateLoader()
		{
		}
	}
}
