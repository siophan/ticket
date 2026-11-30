using UnityEngine;

namespace GameScripts.Common
{
	public class DontDestroyOnLoad : MonoBehaviour
	{
		// [recovered]
		private void Awake()
		{
			Object.DontDestroyOnLoad(gameObject);
		}
	}
}
