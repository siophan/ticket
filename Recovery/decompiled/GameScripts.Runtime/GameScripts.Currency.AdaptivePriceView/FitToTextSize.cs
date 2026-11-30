using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

namespace GameScripts.Currency.AdaptivePriceView;

public class FitToTextSize : MonoBehaviour
{
	private enum OrientationType
	{
		Both,
		Horizontal,
		Vertical
	}

	private OrientationType orientation;

	private bool autoUpdate;

	private bool isInitialized;

	private TMP_Text textMeshPro;

	private RectTransform rectTransform;

	private string lastText;

	private float lastFontSize;

	private const float Error = 0.001f;

	private void Awake()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (!isInitialized)
		{
			isInitialized = true;
			TMP_Text component = GetComponent<TMP_Text>();
			textMeshPro = component;
			RectTransform component2 = GetComponent<RectTransform>();
			rectTransform = component2;
		}
	}

	private void Update()
	{
		//IL_0036: Expected I, but got Obj
		//IL_00ba: Expected I, but got Obj
		if (!autoUpdate)
		{
			return;
		}
		TMP_Text tMP_Text = textMeshPro;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v77 @ rdx_v3 (Il2CppClass<TMPro.TMP_Text>)+520] (should have been resolved before IL gen)");
		string text = default;
		if (text == lastText)
		{
			TMP_Text tMP_Text2 = textMeshPro;
			bool flag = tMP_Text2.m_fontSize == lastFontSize;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 00000001805DD2FFh\"");
			if (flag)
			{
				return;
			}
		}
		UpdateSize();
		TMP_Text tMP_Text3 = textMeshPro;
		nint num2 = (nint)tMP_Text3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v166 @ rdx_v7 (Il2CppClass<TMPro.TMP_Text>)+520] (should have been resolved before IL gen)");
		string text2 = default;
		lastText = text2;
		TMP_Text tMP_Text4 = textMeshPro;
		lastFontSize = tMP_Text4.m_fontSize;
	}

	public void UpdateSize()
	{
		//IL_001d: Expected I, but got Obj
		//IL_0052: Expected Obj, but got VT
		//IL_006f: Expected Obj, but got I
		//IL_0078: Invalid comparison between F4 and Obj
		//IL_0098: Invalid comparison between F4 and Obj
		//IL_00c6: Expected I, but got Obj
		//IL_0113: Expected Obj, but got I4
		Initialize();
		TMP_Text tMP_Text = textMeshPro;
		nint num = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v24 @ r9_v2 (Il2CppClass<TMPro.TMP_Text>)+7D0] (should have been resolved before IL gen)");
		Bounds textBounds = textMeshPro.textBounds;
		object obj = textBounds.m_Extents + textBounds.m_Extents;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rax_v6 (UnityEngine.Bounds)+10]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rax_v6 (UnityEngine.Bounds)+10]");
		object obj2 = num2 + 0;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
		{
			return;
		}
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0.001f) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
		{
			return;
		}
		TMP_Text tMP_Text2 = textMeshPro;
		nint num3 = (nint)tMP_Text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v230 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+5A0] (should have been resolved before IL gen)");
		Vector2 sizeDelta = rectTransform.sizeDelta;
		bool flag = orientation == OrientationType.Both;
		if (!flag)
		{
			object obj3 = orientation - 1;
			if (!flag && (nint)obj3 != 1)
			{
			}
		}
		Vector2 sizeDelta2 = default;
		rectTransform.sizeDelta = sizeDelta2;
	}
}
