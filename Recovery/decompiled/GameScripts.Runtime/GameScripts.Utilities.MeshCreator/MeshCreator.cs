using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.MeshCreator;

public static class MeshCreator
{
	private static readonly List<Vector3> vertices;

	private static readonly List<int> triangles;

	private static readonly List<Vector2> rawUVs;

	private static readonly List<Vector2> normalizedUVs;

	static MeshCreator()
	{
		//IL_00b9: Expected I, but got Obj
		//IL_00c9: Expected Obj, but got I
		//IL_0022: Expected I, but got Obj
		//IL_0032: Expected Obj, but got I
		//IL_0054: Expected I, but got Obj
		//IL_0064: Expected Obj, but got I
		//IL_008b: Expected I, but got Obj
		//IL_009b: Expected Obj, but got I
		List<Vector3> list = new List<Vector3>();
		nint num = (nint)typeof(MeshCreator);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rcx_v4 (Il2CppClass<GameScripts.Utilities.MeshCreator.MeshCreator>)+98]");
		object obj = 0;
		obj = list;
		List<int> list2 = new List<int>();
		nint num2 = (nint)typeof(MeshCreator);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rcx_v9 (Il2CppClass<GameScripts.Utilities.MeshCreator.MeshCreator>)+98]");
		object obj2 = 0;
		List<Vector2> list3 = new List<Vector2>();
		nint num3 = (nint)typeof(MeshCreator);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rcx_v15 (Il2CppClass<GameScripts.Utilities.MeshCreator.MeshCreator>)+98]");
		object obj3 = 0;
		List<Vector2> list4 = new List<Vector2>();
		nint num4 = (nint)typeof(MeshCreator);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rcx_v21 (Il2CppClass<GameScripts.Utilities.MeshCreator.MeshCreator>)+98]");
		object obj4 = 0;
	}
}
