using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Common
{
	public class DevelopmentBuildOnly : MonoBehaviour
	{
		// [recovered]
		private void Awake()
		{
			if (!Debug.isDebugBuild)
			{
				base.gameObject.SetActive(false);
			}
		}
	}
}
