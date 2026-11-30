using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Services.SteamService;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common
{
	public class OnScreenKeyboardField : MonoBehaviour, IInjectable
	{
		[SerializeField]
		private TMP_InputField field;

		private readonly Vector3[] fieldCorners = new Vector3[4];

		private ISteamService steamService;

		private IInputService inputService;

		private bool wasFieldFocused;

		private RectTransform FieldRect => (RectTransform)field.transform; // [recovered]

		[Inject]
		private void Construct(ISteamService steamService, IInputService inputService) // [recovered]
		{
			this.steamService = steamService;
			this.inputService = inputService;
		}

		private void Update() // [recovered]
		{
			FollowFieldFocus();
		}

		private void FollowFieldFocus() // [recovered]
		{
			bool isFocused = field.isFocused;
			if (isFocused == wasFieldFocused)
			{
				return;
			}
			wasFieldFocused = isFocused;
			if (!isFocused)
			{
				steamService.HideOnScreenKeyboard();
				return;
			}
			ShowKeyboard();
		}

		private void OnDisable() // [recovered]
		{
			wasFieldFocused = false;
			if (steamService != null)
			{
				steamService.HideOnScreenKeyboard();
			}
		}

		private void ShowKeyboard() // [recovered] (IInputService slot 1 = IsUsingGamepad)
		{
			if (inputService.IsUsingGamepad)
			{
				steamService.TryShowOnScreenKeyboard(GetScreenRect());
			}
		}

		private RectInt GetScreenRect() // [recovered]
		{
			Camera worldCamera = field.GetComponentInParent<Canvas>().rootCanvas.worldCamera;
			FieldRect.GetWorldCorners(fieldCorners);
			Vector2 min = RectTransformUtility.WorldToScreenPoint(worldCamera, fieldCorners[0]);
			Vector2 max = RectTransformUtility.WorldToScreenPoint(worldCamera, fieldCorners[2]);
			return new RectInt(Mathf.RoundToInt(min.x), Mathf.RoundToInt(min.y), Mathf.RoundToInt(max.x - min.x), Mathf.RoundToInt(max.y - min.y));
		}
	}
}
