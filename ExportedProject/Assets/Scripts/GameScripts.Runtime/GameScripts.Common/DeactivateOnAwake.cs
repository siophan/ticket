using UnityEngine;

namespace GameScripts.Common
{
	public class DeactivateOnAwake : MonoBehaviour
	{
		// [recovered]
		private void Awake()
		{
			gameObject.SetActive(false);
		}
	}
}
