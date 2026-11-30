using UnityEngine;

namespace GameScripts.Common;

public class DestroyOnLoad : MonoBehaviour
{
	private void Awake()
	{
		GameObject obj = gameObject;
		Object.Destroy(obj);
	}
}
