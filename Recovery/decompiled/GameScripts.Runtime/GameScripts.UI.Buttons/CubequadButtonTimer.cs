using Cpp2ILInjected;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons;

public class CubequadButtonTimer : CubequadButton
{
	private Image lockIcon;

	private Image fill;

	private bool? isFillActive;

	public void UpdateFill(float progress01, float currentTime)
	{
		//IL_0140: Invalid comparison between F4 and I4
		//IL_0068: Invalid comparison between VT and I4
		//IL_0010: Invalid comparison between VT and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_010a: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180635A29h\"");
		if (progress01 == 0f)
		{
			if (isFillActive != (object)0)
			{
				object obj = this + 448;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5E140");
				object obj2 = default;
				if (obj2 == null)
				{
					return;
				}
			}
			DeactivateFill();
			return;
		}
		if (isFillActive != (object)0)
		{
			object obj3 = this + 448;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5E140");
			object obj4 = default;
			if (obj4 != null)
			{
				goto IL_00bd;
			}
		}
		ActivateFill();
		goto IL_00bd;
		IL_00bd:
		if (base.Text__BackingField != null)
		{
			TextMeshProUGUI textMeshProUGUI = base.Text__BackingField;
			string text = DateTimeExtensions.SecondsToTimeString(currentTime);
			nint num = (nint)textMeshProUGUI;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v290 @ r8_v6 (Il2CppClass<TMPro.TextMeshProUGUI>)+530] (should have been resolved before IL gen)");
		}
		fill.fillAmount = progress01;
	}

	public void TryDeactivateFill()
	{
		//IL_000b: Invalid comparison between VT and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		if (isFillActive != (object)0)
		{
			object obj = this + 448;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5E140");
			object obj2 = default;
			if (obj2 == null)
			{
				return;
			}
		}
		DeactivateFill();
	}

	private void DeactivateFill()
	{
		//IL_000f: Expected I, but got Obj
		//IL_001a: Expected VT, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DC90");
		nint num = (nint)this;
		isFillActive = (bool?)(object)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v10 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonTimer>)+470] (should have been resolved before IL gen)");
		GameObject gameObject = fill.gameObject;
		gameObject.SetActive(value: false);
		if ((object)base.Text__BackingField != null)
		{
			GameObject gameObject2 = base.Text__BackingField.gameObject;
			gameObject2.SetActive(value: false);
		}
	}

	public void TryActivateFill()
	{
		//IL_000b: Invalid comparison between VT and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		if (isFillActive != (object)0)
		{
			object obj = this + 448;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5E140");
			object obj2 = default;
			if (obj2 != null)
			{
				return;
			}
		}
		ActivateFill();
	}

	private void ActivateFill()
	{
		//IL_000f: Expected I, but got Obj
		//IL_001a: Expected VT, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DC90");
		nint num = (nint)this;
		isFillActive = (bool?)(object)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v10 @ rdx_v2 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonTimer>)+480] (should have been resolved before IL gen)");
		GameObject gameObject = fill.gameObject;
		gameObject.SetActive(value: true);
		if ((object)base.Text__BackingField != null)
		{
			GameObject gameObject2 = base.Text__BackingField.gameObject;
			gameObject2.SetActive(value: true);
		}
	}

	public void Hide()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	public void Show()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
	}

	public void ShowLockIcon()
	{
		GameObject gameObject = lockIcon.gameObject;
		gameObject.SetActive(value: true);
	}

	public void HideLockIcon()
	{
		GameObject gameObject = lockIcon.gameObject;
		gameObject.SetActive(value: false);
	}
}
