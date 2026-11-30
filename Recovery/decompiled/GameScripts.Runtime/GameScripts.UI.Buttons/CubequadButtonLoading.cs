using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.UI.Buttons;

public class CubequadButtonLoading : CubequadButton
{
	private RectTransform loader;

	private float loaderSpinSpeed = -300f;

	private unsafe void LateUpdate()
	{
		//IL_0077: Expected VT, but got Ref
		//IL_00b8: Expected VT, but got Ref
		GameObject gameObject = loader.gameObject;
		if (gameObject.activeSelf)
		{
			Transform transform = loader.transform;
			Quaternion localRotation = transform.localRotation;
			Quaternion rotation = default;
			Vector3 vector = Quaternion.Internal_ToEulerRad(ref rotation);
			Vector3 euler = default;
			Vector3 vector2 = Quaternion.Internal_MakePositive((Vector3)(&euler));
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			Transform transform2 = loader.transform;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
			float num = default;
			transform2.localRotation = (Quaternion)(&num);
		}
	}

	public void SetLoading()
	{
		//IL_004e: Expected I, but got Obj
		//IL_005e: Expected Obj, but got I
		//IL_006e: Expected Obj, but got I
		GameObject gameObject = loader.gameObject;
		gameObject.SetActive(value: true);
		GameObject gameObject2 = base.Text__BackingField.gameObject;
		gameObject2.SetActive(value: false);
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rdx_v6 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonLoading>)+480]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rdx_v6 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonLoading>)+488]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v80 @ rax_v7 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void SetReady()
	{
		//IL_004e: Expected I, but got Obj
		//IL_005e: Expected Obj, but got I
		//IL_006e: Expected Obj, but got I
		GameObject gameObject = loader.gameObject;
		gameObject.SetActive(value: false);
		GameObject gameObject2 = base.Text__BackingField.gameObject;
		gameObject2.SetActive(value: true);
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rdx_v6 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonLoading>)+470]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rdx_v6 (Il2CppClass<GameScripts.UI.Buttons.CubequadButtonLoading>)+478]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v80 @ rax_v7 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void RotateLoader()
	{
		//IL_0077: Expected VT, but got Ref
		//IL_00b8: Expected VT, but got Ref
		GameObject gameObject = loader.gameObject;
		if (gameObject.activeSelf)
		{
			Transform transform = loader.transform;
			Quaternion localRotation = transform.localRotation;
			Quaternion rotation = default;
			Vector3 vector = Quaternion.Internal_ToEulerRad(ref rotation);
			Vector3 euler = default;
			Vector3 vector2 = Quaternion.Internal_MakePositive((Vector3)(&euler));
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			Transform transform2 = loader.transform;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
			float num = default;
			transform2.localRotation = (Quaternion)(&num);
		}
	}
}
