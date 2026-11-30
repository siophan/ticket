using GameScripts.UI.Common;
using UnityEngine;

namespace GameScripts.UI.Buttons
{
	public class LockedButtonInfoShower : MonoBehaviour
	{
		[SerializeField]
		private InfoPopup infoPopup;

		[SerializeField]
		private CubequadButton button;

		public bool IsActive { get; private set; }

		public void Deactivate()
		{
		}

		public void Activate()
		{
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void ShowInfoPopup()
		{
		}
	}
}
