using UnityEngine;

namespace GameScripts.Utilities.Transform
{
	public class ChildrenRandomActivator : MonoBehaviour
	{
		// [recovered] activates exactly one random child, deactivates the rest
		public UnityEngine.Transform ActivateRandom()
		{
			int randomIndex = Random.Range(0, transform.childCount);
			for (int i = 0; i < transform.childCount; i++)
			{
				transform.GetChild(i).gameObject.SetActive(i == randomIndex);
			}
			return transform.GetChild(randomIndex);
		}
	}
}
