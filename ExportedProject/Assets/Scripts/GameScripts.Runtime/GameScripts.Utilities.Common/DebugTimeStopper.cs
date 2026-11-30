using UnityEngine;
using UnityEngine.InputSystem;

namespace GameScripts.Utilities.Common
{
	public class DebugTimeStopper : MonoBehaviour
	{
		// [recovered]
		private void Update()
		{
			if (Keyboard.current == null)
			{
				return;
			}
			if (Keyboard.current.tKey.wasPressedThisFrame)
			{
				ToggleTime();
			}
		}

		// [recovered]
		public void ToggleTime()
		{
			Time.timeScale = Mathf.Approximately(Time.timeScale, 1f) ? 0f : 1f;
		}
	}
}
