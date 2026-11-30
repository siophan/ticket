using UnityEngine;

namespace GameScripts.UI.Buttons
{
	public class CubequadButtonLoading : CubequadButton
	{
		[Header("CubequadButtonLoading")]
		[SerializeField]
		private RectTransform loader;

		[SerializeField]
		private float loaderSpinSpeed = -300f; // [recovered] ctor

		private void LateUpdate()
		{
			// [recovered] (RotateLoader inlined)
			RotateLoader();
		}

		public void SetLoading()
		{
			// [recovered]
			loader.gameObject.SetActive(true);
			Text.gameObject.SetActive(false);
			Deactivate();
		}

		public void SetReady()
		{
			// [recovered]
			loader.gameObject.SetActive(false);
			Text.gameObject.SetActive(true);
			Activate();
		}

		private void RotateLoader()
		{
			// [recovered]
			if (loader.gameObject.activeSelf)
			{
				Vector3 euler = loader.transform.localRotation.eulerAngles;
				euler.z += loaderSpinSpeed * Time.unscaledDeltaTime;
				loader.transform.localRotation = Quaternion.Euler(euler);
			}
		}
	}
}
