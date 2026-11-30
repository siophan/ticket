using Cpp2ILInjected;
using GameScripts.UI.Common;

namespace GameScripts.UI.Windows.DebugMenu.Common;

public class DebugMenuPage : UIPanel
{
	public void Show()
	{
		//IL_000b: Expected I, but got Obj
		//IL_001b: Expected Obj, but got I
		//IL_002b: Expected Obj, but got I
		ShowRoot();
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.DebugMenuPage>)+180]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.DebugMenuPage>)+188]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v7 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void Hide()
	{
		//IL_000b: Expected I, but got Obj
		//IL_001b: Expected Obj, but got I
		//IL_002b: Expected Obj, but got I
		HideRoot();
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.DebugMenuPage>)+190]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rdx_v2 (Il2CppClass<GameScripts.UI.Windows.DebugMenu.Common.DebugMenuPage>)+198]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v7 @ rax_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void OnShown()
	{
	}

	protected virtual void OnHidden()
	{
	}
}
