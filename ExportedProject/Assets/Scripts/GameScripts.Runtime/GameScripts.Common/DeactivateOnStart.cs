using System.Collections;
using UnityEngine;

namespace GameScripts.Common
{
	public class DeactivateOnStart : MonoBehaviour
	{
		[SerializeField]
		private bool skipOneFrame = true;

		// [recovered]
		private void Start()
		{
			if (!skipOneFrame)
			{
				gameObject.SetActive(false);
				return;
			}
			StartCoroutine(Delay());

			IEnumerator Delay()
			{
				yield return null;
				gameObject.SetActive(false);
			}
		}

		// [recovered]
		private void Deactivate()
		{
			gameObject.SetActive(false);
		}
	}
}
