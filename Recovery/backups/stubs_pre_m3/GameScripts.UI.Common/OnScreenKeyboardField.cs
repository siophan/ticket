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

		private readonly Vector3[] fieldCorners;

		private ISteamService steamService;

		private IInputService inputService;

		private bool wasFieldFocused;

		private RectTransform FieldRect => null;

		[Inject]
		private void Construct(ISteamService steamService, IInputService inputService)
		{
		}

		private void Update()
		{
		}

		private void FollowFieldFocus()
		{
		}

		private void OnDisable()
		{
		}

		private void ShowKeyboard()
		{
		}

		private RectInt GetScreenRect()
		{
			return default;
		}
	}
}
