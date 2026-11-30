using UnityEngine;

namespace GameScripts.Common
{
	public class DestroyOnLoad : MonoBehaviour
	{
		// [recovered]
		private void Awake()
		{
			Object.Destroy(gameObject);
		}
	}
}
