using Cpp2ILInjected;
using UnityEngine;

namespace LayerLab.SuperCasual;

public class PanelSuperCasual : MonoBehaviour
{
	private GameObject[] otherPanels;

	public void OnEnable()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		GameObject[] array = otherPanels;
		object obj = 32;
		GameObject[] array2 = otherPanels;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v4+v35 @ rax_v6 (UnityEngine.GameObject[])]");
			((GameObject)0).SetActive(value: true);
			obj3++;
			obj += 8;
			obj2 = obj3;
			array = otherPanels;
		}
	}

	public void OnDisable()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0034: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		GameObject[] array = otherPanels;
		object obj = 32;
		GameObject[] array2 = otherPanels;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < array.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rdi_v4+v35 @ rax_v6 (UnityEngine.GameObject[])]");
			((GameObject)0).SetActive(value: false);
			obj3++;
			obj += 8;
			obj2 = obj3;
			array = otherPanels;
		}
	}
}
