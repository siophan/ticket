using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using GameScripts.Services.SteamService;
using TMPro;
using UnityEngine;

namespace GameScripts.UI.Common;

public class OnScreenKeyboardField : MonoBehaviour, IInjectable
{
	private TMP_InputField field;

	private readonly Vector3[] fieldCorners = new Vector3[4];

	private ISteamService steamService;

	private IInputService inputService;

	private bool wasFieldFocused;

	private RectTransform FieldRect
	{
		get
		{
			Transform transform = this.field.transform;
			bool flag = (object)transform != null;
			RectTransform rectTransform = (RectTransform)transform;
			if (flag)
			{
				bool flag2 = (object)transform.GetType() != typeof(RectTransform);
				rectTransform = null;
				if (!flag2)
				{
					rectTransform = (RectTransform)transform;
				}
				if ((object)rectTransform == null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
					RectTransform result = default;
					return result;
				}
			}
			return rectTransform;
		}
	}

	private void Construct(ISteamService steamService, IInputService inputService)
	{
		this.steamService = steamService;
		this.inputService = inputService;
	}

	private void Update()
	{
		//IL_00a7: Expected I, but got Obj
		//IL_00df: Expected Obj, but got I
		//IL_00e8: Expected Obj, but got I4
		//IL_015c: Expected Obj, but got I
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		TMP_InputField tMP_InputField = field;
		if (tMP_InputField.m_AllowInput == wasFieldFocused)
		{
			return;
		}
		wasFieldFocused = tMP_InputField.m_AllowInput;
		if (!tMP_InputField.m_AllowInput)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			return;
		}
		ISteamService steamService = this.steamService;
		RectInt screenRect = GetScreenRect();
		nint num = (nint)steamService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ r10_v1 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_011f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ r10_v1 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r9_v3+v233 @ rax_v15*8]");
			if (0 == (nint)typeof(ISteamService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ r10_v1 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_011f;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r9_v3+8+v290 @ rcx_v16*8]");
		object obj7 = (nint)0 + (nint)11;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num;
		goto IL_012e;
		IL_012e:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v287 @ rax_v9] (should have been resolved before IL gen)");
		return;
		IL_011f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_012e;
	}

	private void FollowFieldFocus()
	{
		//IL_00a7: Expected I, but got Obj
		//IL_00df: Expected Obj, but got I
		//IL_00e8: Expected Obj, but got I4
		//IL_015c: Expected Obj, but got I
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		TMP_InputField tMP_InputField = field;
		if (tMP_InputField.m_AllowInput == wasFieldFocused)
		{
			return;
		}
		wasFieldFocused = tMP_InputField.m_AllowInput;
		if (!tMP_InputField.m_AllowInput)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			return;
		}
		ISteamService steamService = this.steamService;
		RectInt screenRect = GetScreenRect();
		nint num = (nint)steamService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ r10_v1 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_011f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ r10_v1 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r9_v3+v233 @ rax_v15*8]");
			if (0 == (nint)typeof(ISteamService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v176 @ r10_v1 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_011f;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ r9_v3+8+v290 @ rcx_v16*8]");
		object obj7 = (nint)0 + (nint)11;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num;
		goto IL_012e;
		IL_012e:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v287 @ rax_v9] (should have been resolved before IL gen)");
		return;
		IL_011f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_012e;
	}

	private void OnDisable()
	{
		wasFieldFocused = false;
		if (steamService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void ShowKeyboard()
	{
		//IL_004d: Expected I, but got Obj
		//IL_0085: Expected Obj, but got I
		//IL_008e: Expected Obj, but got I4
		//IL_0106: Expected Obj, but got I
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj == null)
		{
			return;
		}
		ISteamService steamService = this.steamService;
		RectInt screenRect = GetScreenRect();
		nint num = (nint)steamService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ r10_v2 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00c5;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ r10_v2 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ r9_v4+v173 @ rax_v13*8]");
			if (0 == (nint)typeof(ISteamService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ r10_v2 (Il2CppClass<GameScripts.Services.SteamService.ISteamService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_00c5;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ r9_v4+8+v230 @ rcx_v13*8]");
		object obj7 = (nint)0 + (nint)11;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num;
		goto IL_00d4;
		IL_00d4:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v227 @ rax_v7] (should have been resolved before IL gen)");
		return;
		IL_00c5:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00d4;
	}

	private unsafe RectInt GetScreenRect()
	{
		//IL_029a: Expected I, but got Obj
		//IL_0058: Expected I, but got Obj
		//IL_02be: Expected I, but got Obj
		//IL_00a4: Expected I, but got Obj
		//IL_02e9: Expected I, but got Obj
		//IL_011d: Expected I, but got Obj
		//IL_0127: Expected I, but got Obj
		//IL_014e: Expected I, but got Obj
		//IL_0158: Expected I, but got Obj
		//IL_0179: Expected VT, but got Ref
		//IL_019d: Expected I, but got Obj
		//IL_01cc: Expected I, but got Obj
		//IL_01ef: Expected VT, but got Ref
		//IL_0219: Expected Obj, but got VT
		//IL_0247: Expected native int or pointer, but got VT
		//IL_0254: Expected native int or pointer, but got VT
		//IL_0261: Expected native int or pointer, but got VT
		//IL_026e: Expected native int or pointer, but got VT
		bool flag = (object)field == null;
		nint num = (nint)this;
		if (!flag)
		{
			Canvas componentInParent = field.GetComponentInParent<Canvas>();
			bool flag2 = (object)componentInParent == null;
			num = 0;
			if (!flag2)
			{
				Canvas rootCanvas = componentInParent.rootCanvas;
				bool flag3 = (object)rootCanvas == null;
				num = unchecked((nint)null);
				if (!flag3)
				{
					Camera worldCamera = rootCanvas.worldCamera;
					bool flag4 = (object)field == null;
					num = unchecked((nint)null);
					if (!flag4)
					{
						Transform transform = field.transform;
						bool flag5 = (object)transform == null;
						num = (nint)typeof(RectTransform);
						if (!flag5)
						{
							bool flag6 = (object)transform.GetType() != typeof(RectTransform);
							RectTransform rectTransform = null;
							if (!flag6)
							{
								rectTransform = (RectTransform)transform;
							}
							bool flag7 = (object)rectTransform == null;
							num = (nint)typeof(RectTransform);
							IndexOutOfRangeException ex = (IndexOutOfRangeException)(object)transform;
							if (!flag7)
							{
								rectTransform.GetWorldCorners(fieldCorners);
								Vector3[] array = fieldCorners;
								bool flag8 = fieldCorners == null;
								nint num2 = unchecked((nint)null);
								num = (nint)fieldCorners;
								if (flag8)
								{
									goto IL_0278;
								}
								bool flag9 = array.Length <= 0;
								num2 = unchecked((nint)null);
								num = (nint)fieldCorners;
								if (!flag9)
								{
									Vector3 vector2 = default;
									Vector2 vector = RectTransformUtility.WorldToScreenPoint(worldCamera, (Vector3)(&vector2));
									Vector3[] array2 = fieldCorners;
									bool flag10 = fieldCorners == null;
									num2 = unchecked((nint)null);
									num = (nint)(&vector2);
									if (flag10)
									{
										goto IL_0278;
									}
									bool flag11 = array2.Length <= 2;
									num2 = unchecked((nint)null);
									num = (nint)(&vector2);
									if (!flag11)
									{
										Vector2 vector3 = RectTransformUtility.WorldToScreenPoint(worldCamera, (Vector3)(&vector2));
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
										object obj = vector3 - vector;
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
										object obj3 = default;
										object obj4 = default;
										object obj2 = obj3 - obj4;
										Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
										RectInt rectInt = default;
										int height = default;
										((RectInt*)(nint)rectInt)->m_Height = height;
										int xMin = default;
										((RectInt*)(nint)rectInt)->m_XMin = xMin;
										int yMin = default;
										((RectInt*)(nint)rectInt)->m_YMin = yMin;
										int width = default;
										((RectInt*)(nint)rectInt)->m_Width = width;
										return rectInt;
									}
								}
								ex = new IndexOutOfRangeException();
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
							RectInt result = default;
							return result;
						}
					}
				}
			}
		}
		goto IL_0278;
		IL_0278:
		throw new NullReferenceException();
	}
}
