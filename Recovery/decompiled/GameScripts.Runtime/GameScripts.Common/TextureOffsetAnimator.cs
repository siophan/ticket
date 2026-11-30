using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.Common;

public class TextureOffsetAnimator : MonoBehaviour
{
	private Vector2 speed;

	private int materialIndex;

	private string textureName;

	private Material material;

	private void Awake()
	{
		//IL_00a7: Expected Obj, but got I
		//IL_0034: Expected I, but got Obj
		//IL_0068: Expected I, but got Obj
		if (!TryGetComponent<Renderer>(out var _))
		{
			if (TryGetComponent<Graphic>(out var component2))
			{
				nint num = (nint)component2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v164 @ rdx_v9 (Il2CppClass<UnityEngine.UI.Graphic>)+330] (should have been resolved before IL gen)");
				Material source = default;
				Material material = new Material(source);
				this.material = material;
				nint num2 = (nint)component2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v233 @ r8_v7 (Il2CppClass<UnityEngine.UI.Graphic>)+340] (should have been resolved before IL gen)");
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AA3120");
			int num3 = materialIndex;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v8+20+v227 @ rax_v9 (System.Int32)*8]");
			this.material = (Material)0;
		}
	}

	private void LateUpdate()
	{
		float unscaledTime = Time.unscaledTime;
		Vector2 value = default;
		material.SetTextureOffset(textureName, value);
	}

	public TextureOffsetAnimator()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392924D]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		textureName = "_MainTex";
		base._002Ector();
	}
}
