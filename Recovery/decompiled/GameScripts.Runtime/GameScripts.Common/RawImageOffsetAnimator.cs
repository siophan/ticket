using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common;

public class RawImageOffsetAnimator : MonoBehaviour
{
	private Vector2 speed;

	private RawImage rawImage;

	private void Awake()
	{
		RawImage component = GetComponent<RawImage>();
		rawImage = component;
	}

	private unsafe void LateUpdate()
	{
		//IL_0032: Expected VT, but got Ref
		float deltaTime = Time.deltaTime;
		float deltaTime2 = Time.deltaTime;
		float num = default;
		rawImage.uvRect = (Rect)(&num);
	}
}
