using UnityEngine;

namespace GameScripts.Common;

public class DontDestroyOnLoad : MonoBehaviour
{
	private void Awake()
	{
		GameObject target = gameObject;
		Object.DontDestroyOnLoad(target);
	}
}
