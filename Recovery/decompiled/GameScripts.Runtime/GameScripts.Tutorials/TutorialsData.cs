using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Services.TutorialService;
using Unity.IL2CPP.Metadata;

namespace GameScripts.Tutorials;

[Serializable]
public class TutorialsData
{
	private List<TutorialId> CompletedTutorials__BackingField;

	public List<TutorialId> CompletedTutorials
	{
		get
		{
			return CompletedTutorials__BackingField;
		}
		private set
		{
			CompletedTutorials__BackingField = value;
		}
	}

	public bool IsTutorialCompleted(TutorialId id)
	{
		//IL_002b: Expected I4, but got Obj
		if (CompletedTutorials__BackingField != null)
		{
			return ((List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)CompletedTutorials__BackingField).Contains((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id);
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public bool AreTutorialsCompleted(TutorialId[] ids)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_00ca: Expected I4, but got Obj
		//IL_005a: Expected I4, but got Obj
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		object obj = ids + 32;
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			if ((nint)obj2 < ids.Length)
			{
				if ((nint)obj3 >= ids.Length)
				{
					break;
				}
				if (((List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)CompletedTutorials__BackingField).Contains((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)obj))
				{
					obj3++;
					obj += 4;
					obj2 = obj3;
					continue;
				}
				return false;
			}
			return true;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	public TutorialsData()
	{
		List<TutorialId> list = new List<TutorialId>();
		CompletedTutorials__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
