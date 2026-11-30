using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.Endings.ThePress;

public class ThePressConfig : ScriptableObject, IConfig
{
	public float LevelRiseSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float StartFlowShare
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float FullFlowTime
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public Ease FlowEase
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float HeapSlope
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float SpreadSlope
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float SpreadTime
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public Ease SpreadEase
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float LiftSpeed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public AnimationCurve WadingSpeedByDepth
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float JumpDepth
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float EyeCoverGap
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float CoverTime
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float BuriedVolumeShare
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public float BuriedFadeOutTime
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public unsafe ThePressConfig()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_0230: Expected VT, but got Ref
		//IL_0250: Expected native int or pointer, but got VT
		//IL_001b: Expected VT, but got Ref
		//IL_0062: Expected native int or pointer, but got VT
		//IL_007a: Expected VT, but got Ref
		//IL_00c1: Expected native int or pointer, but got VT
		//IL_00d9: Expected VT, but got Ref
		//IL_0120: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = (object)(&obj2);
		LevelRiseSpeed__BackingField = 0.105f;
		StartFlowShare__BackingField = 0.15f;
		FullFlowTime__BackingField = 5f;
		FlowEase__BackingField = Ease.InQuad;
		HeapSlope__BackingField = 30f;
		SpreadSlope__BackingField = 10f;
		SpreadTime__BackingField = 8f;
		SpreadEase__BackingField = Ease.InOutSine;
		LiftSpeed__BackingField = 0.05f;
		Keyframe[] keys = new Keyframe[4];
		Keyframe keyframe = (Keyframe)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 41));
		_ = 0;
		_ = 0;
		_ = 0;
		*(Keyframe*)(nint)keyframe = new Keyframe(0f, 1f);
		Keyframe keyframe2 = (Keyframe)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 9));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-29]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-19]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-11]");
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		*(Keyframe*)(nint)keyframe2 = new Keyframe(0.5f, 0.6f);
		Keyframe keyframe3 = (Keyframe)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 23));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1-9]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+7]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+F]");
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		*(Keyframe*)(nint)keyframe3 = new Keyframe(1f, 0.35f);
		Keyframe keyframe4 = (Keyframe)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 55));
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+17]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+27]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+2F]");
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		*(Keyframe*)(nint)keyframe4 = new Keyframe(1.25f, 0.2f);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+37]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+47]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rbp_v1+4F]");
		_ = 0;
		WadingSpeedByDepth__BackingField = new AnimationCurve(keys);
		JumpDepth__BackingField = 0.3f;
		EyeCoverGap__BackingField = 0.05f;
		CoverTime__BackingField = 0.35f;
		BuriedVolumeShare__BackingField = 0.4f;
		BuriedFadeOutTime__BackingField = 3f;
		base._002Ector();
	}
}
