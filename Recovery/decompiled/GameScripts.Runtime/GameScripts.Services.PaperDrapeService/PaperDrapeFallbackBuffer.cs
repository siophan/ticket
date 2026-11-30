using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Services.PaperDrapeService;

public static class PaperDrapeFallbackBuffer
{
	public static readonly int NodesId;

	private static GraphicsBuffer buffer;

	public static void Bind()
	{
		//IL_0067: Expected I, but got Obj
		//IL_00a2: Expected Obj, but got I
		//IL_007c: Expected Obj, but got I
		//IL_0091: Expected Obj, but got I
		//IL_0091: Expected I4, but got Obj
		//IL_0031: Expected I, but got Obj
		//IL_0041: Expected Obj, but got I
		//IL_0054: Expected I, but got Obj
		nint num = (nint)typeof(PaperDrapeFallbackBuffer);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rcx_v3 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeFallbackBuffer>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v3+8]");
		bool flag = (nint)0 != 0;
		nint num2 = num;
		if (!flag)
		{
			GraphicsBuffer graphicsBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 210, 4);
			nint num3 = (nint)typeof(PaperDrapeFallbackBuffer);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v83 @ rcx_v8 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeFallbackBuffer>)+98]");
			object obj2 = 0;
			num2 = (nint)typeof(PaperDrapeFallbackBuffer);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rcx_v4 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeFallbackBuffer>)+98]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rdx_v2+8]");
		Shader.SetGlobalGraphicsBufferImpl((int)obj3, (GraphicsBuffer)0);
	}

	static PaperDrapeFallbackBuffer()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		int num = Shader.PropertyToID("_PaperDrapeNodes");
		nint num2 = (nint)typeof(PaperDrapeFallbackBuffer);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeFallbackBuffer>)+98]");
		object obj = 0;
		obj = num;
	}
}
