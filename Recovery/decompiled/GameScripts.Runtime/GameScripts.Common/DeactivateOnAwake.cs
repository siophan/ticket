using UnityEngine;

namespace GameScripts.Common;

public class DeactivateOnAwake : MonoBehaviour
{
	private void Awake()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}
}
