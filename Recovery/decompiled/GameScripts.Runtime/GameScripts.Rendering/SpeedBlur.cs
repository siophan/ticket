using System;
using Cpp2ILInjected;
using UnityEngine.Rendering;

namespace GameScripts.Rendering;

[Serializable]
public class SpeedBlur : VolumeComponent, IPostProcessComponent
{
	public ClampedFloatParameter intensity;

	public ClampedFloatParameter length;

	public ClampedFloatParameter clearRadius;

	public ClampedFloatParameter clearFalloff;

	public bool IsActive()
	{
		//IL_00ed: Expected I4, but got Obj
		//IL_0031: Expected I, but got Obj
		//IL_008f: Expected I, but got Obj
		ClampedFloatParameter clampedFloatParameter = intensity;
		if (intensity != null)
		{
			nint num = (nint)clampedFloatParameter;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v17 @ rdx_v2 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
			object obj = default;
			if ((nint)obj <= 0)
			{
				return false;
			}
			ClampedFloatParameter clampedFloatParameter2 = length;
			if (length != null)
			{
				nint num2 = (nint)clampedFloatParameter2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v105 @ rdx_v4 (Il2CppClass<UnityEngine.Rendering.ClampedFloatParameter>)+210] (should have been resolved before IL gen)");
				bool flag = (nint)obj < 0;
				bool flag2 = obj == null;
				bool flag3 = !flag;
				bool flag4 = !flag2;
				return flag4 & flag3;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public SpeedBlur()
	{
		bool overrideState = default;
		ClampedFloatParameter clampedFloatParameter = new ClampedFloatParameter(0f, 0f, 1f, overrideState);
		intensity = clampedFloatParameter;
		length = new ClampedFloatParameter(0.5f, 0f, 1f, overrideState);
		clearRadius = new ClampedFloatParameter(0.05f, 0f, 1f, overrideState);
		clearFalloff = new ClampedFloatParameter(0.3f, 0f, 1f, overrideState);
		base._002Ector();
	}
}
