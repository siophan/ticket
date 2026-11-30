using UnityEngine;

namespace GameScripts.UI.Windows.DebugMenu.Common;

public class DevelopmentBuildOnly : MonoBehaviour
{
	private void Awake()
	{
		if (!Debug.isDebugBuild)
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		}
	}
}
