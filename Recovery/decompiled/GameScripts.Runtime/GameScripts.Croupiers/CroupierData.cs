using System;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Croupiers;

[Serializable]
public class CroupierData
{
	public int Number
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

	public unsafe Vector3 Position
	{
		get
		{
			//IL_000f: Expected F4, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			//IL_0024: Expected F4, but got I
			//IL_001f: Expected native int or pointer, but got VT
			Vector3 vector = default;
			((Vector3*)(nint)vector)->x = (float)field;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Croupiers.CroupierData)+1C]");
			((Vector3*)(nint)vector)->z = 0f;
			return vector;
		}
		private set
		{
			//IL_000f: Expected VT, but got F4
			field = (Vector3)value.x;
			_ = value.z;
		}
	}

	public float Yaw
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

	public CroupierData(int number, Vector3 position, float yaw)
	{
		//IL_0015: Expected VT, but got F4
		Position__BackingField = (Vector3)position.x;
		Yaw__BackingField = yaw;
		Number__BackingField = number;
		_ = position.z;
	}
}
