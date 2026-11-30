using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameScripts.Utilities.LevelBasedValues;

[Serializable]
public class LevelsRange
{
	private Vector2Int Range__BackingField = (Vector2Int)1;

	public Vector2Int Range
	{
		get
		{
			return Range__BackingField;
		}
		private set
		{
			Range__BackingField = value;
		}
	}

	public int LastLevel
	{
		get
		{
			//IL_0010: Expected I4, but got VT
			return Range__BackingField >> 32;
		}
	}

	public bool IsLastLevel(int level)
	{
		//IL_0010: Expected Obj, but got VT
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected I4, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected I4, but got Unknown
		object obj = Range__BackingField >> 32;
		object obj2 = level - obj;
		int num = level ^ obj;
		int num2 = level ^ obj2;
		int num3 = num & num2;
		bool flag = num3 < 0;
		bool flag2 = (nint)obj2 < 0;
		return flag2 == flag;
	}

	public bool Contains(int level)
	{
		//IL_000a: Invalid comparison between I4 and VT
		//IL_0037: Expected Obj, but got VT
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected I4, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected I4, but got Unknown
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)level) < System.Runtime.CompilerServices.Unsafe.As<Vector2Int, UIntPtr>(ref Range__BackingField))
		{
			return false;
		}
		object obj = Range__BackingField >> 32;
		object obj2 = level - obj;
		int num = level ^ obj;
		int num2 = level ^ obj2;
		int num3 = num & num2;
		bool flag = num3 < 0;
		bool flag2 = (nint)obj2 < 0;
		bool flag3 = obj2 == null;
		bool flag4 = flag2 != flag;
		return flag4 | flag3;
	}

	public int LevelUp(int level)
	{
		//IL_001e: Expected Obj, but got VT
		//IL_004a: Expected I4, but got VT
		int num = level + 1;
		object obj = Range__BackingField >> 32;
		if (num >= (nint)obj)
		{
			return Range__BackingField >> 32;
		}
		return num;
	}

	public float GetNormalizedLevel(int level)
	{
		//IL_0010: Expected Obj, but got VT
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		object obj = Range__BackingField >> 32;
		object obj2 = level - Range__BackingField;
		object obj3 = obj - Range__BackingField;
		return (float)obj2 / (float)obj3;
	}

	public LevelsRange()
	{
		//IL_000b: Expected VT, but got I4
	}
}
