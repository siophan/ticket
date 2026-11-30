using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons;

public class CubequadButtonScrollRectDetector : MonoBehaviour
{
	private void Start()
	{
		TweenCallback callback = () =>
		{
			CubequadButton component = GetComponent<CubequadButton>();
			ScrollRect componentInParent = GetComponentInParent<ScrollRect>();
			if ((bool)componentInParent)
			{
				component.parentScrollRect = componentInParent;
			}
		};
		Tween tween = DOVirtual.DelayedCall(0.1f, callback);
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string text = entityId2.ToString();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
	}

	private void OnDestroy()
	{
		EntityId entityId = GetEntityId();
		EntityId entityId2 = default;
		string targetOrId = entityId2.ToString();
		int num = DOTween.Kill(targetOrId);
	}

	private void _003CStart_003Eb__0_0()
	{
		CubequadButton component = GetComponent<CubequadButton>();
		ScrollRect componentInParent = GetComponentInParent<ScrollRect>();
		if ((bool)componentInParent)
		{
			component.parentScrollRect = componentInParent;
		}
	}
}
