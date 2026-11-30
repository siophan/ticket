using System;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.UI.Common;

public class SafeArea : MonoBehaviour
{
	public enum SimDevice
	{
		None,
		iPhoneX,
		iPhoneXsMax,
		Pixel3XL_LSL,
		Pixel3XL_LSR
	}

	public static SimDevice Sim;

	private Rect[] NSA_iPhoneX;

	private Rect[] NSA_iPhoneXsMax;

	private Rect[] NSA_Pixel3XL_LSL;

	private Rect[] NSA_Pixel3XL_LSR;

	private RectTransform Panel;

	private Rect LastSafeArea;

	private Vector2Int LastScreenSize;

	private ScreenOrientation LastOrientation;

	private bool ConformX;

	private bool ConformY;

	private bool Logging;

	private void Awake()
	{
		RectTransform component = GetComponent<RectTransform>();
		Panel = component;
		if (Panel == null)
		{
			string text = name;
			string message = "Cannot apply safe area - no RectTransform found on " + text;
			Debug.LogError(message);
			GameObject obj = gameObject;
			UnityEngine.Object.Destroy(obj);
		}
		Refresh();
	}

	private void Update()
	{
		Refresh();
	}

	private unsafe void Refresh()
	{
		//IL_001e: Invalid comparison between F4 and VT
		//IL_0144: Expected VT, but got I4
		//IL_0174: Expected VT, but got Ref
		//IL_00c3: Invalid comparison between I4 and VT
		Rect safeArea = GetSafeArea();
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018063DD5Ah\"");
		if ((object)safeArea.m_XMin == (object)LastSafeArea)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018063DD5Ah\"");
			object obj = default;
			if (obj == obj)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018063DD5Ah\"");
				if (obj == obj)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018063DD5Ah\"");
					if (obj == obj)
					{
						int width = Screen.width;
						if ((object)width == (object)LastScreenSize)
						{
							int height = Screen.height;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.UI.Common.SafeArea)+5C]");
							if ((nint)height == 0)
							{
								ScreenOrientation screenOrientation = Screen.GetScreenOrientation();
								if (screenOrientation == LastOrientation)
								{
									return;
								}
							}
						}
					}
				}
			}
		}
		int width2 = Screen.width;
		LastScreenSize = (Vector2Int)width2;
		int height2 = Screen.height;
		ScreenOrientation screenOrientation2 = Screen.GetScreenOrientation();
		LastOrientation = screenOrientation2;
		object obj2 = default;
		ApplySafeArea((Rect)(&obj2));
	}

	private unsafe Rect GetSafeArea()
	{
		//IL_03c0: Expected native int or pointer, but got VT
		//IL_03db: Expected native int or pointer, but got VT
		//IL_003a: Expected I, but got Obj
		//IL_004a: Expected Obj, but got I
		//IL_008c: Expected I, but got Obj
		//IL_00b6: Expected I, but got Obj
		//IL_00c6: Expected Obj, but got I
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		//IL_042c: Expected VT, but got Obj
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_0315: Expected VT, but got I
		//IL_013e: Expected VT, but got I4
		//IL_021a: Expected VT, but got I
		//IL_0274: Expected native int or pointer, but got VT
		//IL_0291: Expected native int or pointer, but got VT
		//IL_029e: Expected native int or pointer, but got VT
		//IL_02ab: Expected native int or pointer, but got VT
		//IL_01cb: Expected VT, but got I
		Rect rect = default;
		((Rect*)(nint)rect)->m_XMin = 0f;
		((Rect*)(nint)rect)->m_XMin = Screen.safeArea.m_XMin;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj = default;
		int num4;
		Rect rect2;
		int num5;
		int num6;
		int num7 = default;
		Rect[] array;
		Rect rect3;
		if (obj != null)
		{
			nint num = (nint)typeof(SafeArea);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v7 (Il2CppClass<GameScripts.UI.Common.SafeArea>)+98]");
			object obj2 = 0;
			if (obj2 != null)
			{
				int width = Screen.width;
				int height = Screen.height;
				nint num2 = (nint)typeof(Rect);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v227 @ rcx_v9 (Il2CppClass<UnityEngine.Rect>)+DC]");
				bool flag = (nint)0 == 0;
				nint num3 = (nint)typeof(SafeArea);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ rax_v11 (Il2CppClass<GameScripts.UI.Common.SafeArea>)+98]");
				object obj3 = 0;
				object obj4 = obj3 - 1;
				Rect[] array2;
				if (!flag)
				{
					object obj5 = obj4 - 1;
					int width3;
					int num8;
					if (!flag)
					{
						object obj6 = obj5 - 1;
						if (!flag)
						{
							bool flag2 = (nint)obj6 != 1;
							num4 = 0;
							rect2 = (Rect)0;
							num5 = height;
							num6 = width;
							if (!flag2)
							{
								int height2 = Screen.height;
								int width2 = Screen.width;
								array = NSA_Pixel3XL_LSR;
								if (height2 > width2)
								{
									goto IL_01e8;
								}
								if (array.Length <= 1)
								{
									goto IL_041e;
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v512 @ rcx_v23 (UnityEngine.Rect[])+30]");
								rect2 = (Rect)0;
								num4 = num7;
								num5 = num7;
								num6 = num7;
							}
							goto IL_03ea;
						}
						int height3 = Screen.height;
						width3 = Screen.width;
						num8 = height3;
						array2 = NSA_Pixel3XL_LSL;
					}
					else
					{
						int height4 = Screen.height;
						width3 = Screen.width;
						num8 = height4;
						array2 = NSA_iPhoneXsMax;
					}
					bool flag3 = num8 > width3;
					array = array2;
					if (flag3)
					{
						goto IL_01e8;
					}
				}
				else
				{
					int height5 = Screen.height;
					int width4 = Screen.width;
					array2 = NSA_iPhoneX;
					if (height5 > width4)
					{
						if (array2.Length > 0)
						{
							array = array2;
							goto IL_020a;
						}
						goto IL_041e;
					}
				}
				if (array2.Length <= 1)
				{
					goto IL_041e;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v359 @ rcx_v22 (UnityEngine.Rect[])+30]");
				rect3 = (Rect)0;
				goto IL_042c;
			}
		}
		goto IL_03e5;
		IL_042c:
		num4 = num7;
		rect2 = rect3;
		num5 = num7;
		num6 = num7;
		goto IL_03ea;
		IL_01e8:
		if (array.Length > 0)
		{
			goto IL_020a;
		}
		goto IL_041e;
		IL_020a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v512 @ rcx_v23 (UnityEngine.Rect[])+20]");
		rect3 = (Rect)0;
		goto IL_042c;
		IL_041e:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (Rect)ex;
		IL_03ea:
		int width5 = Screen.width;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm8,eax\"");
		int height6 = Screen.height;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm6,eax\"");
		int width6 = Screen.width;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm7,eax\"");
		int height7 = Screen.height;
		float width7 = 0f * (float)num6;
		float xMin = (float)rect2 * 0f;
		float yMin = (float)num4 * 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsi2ss xmm0,eax\"");
		((Rect*)(nint)rect)->m_Width = width7;
		float height8 = 0f * (float)num5;
		((Rect*)(nint)rect)->m_XMin = xMin;
		((Rect*)(nint)rect)->m_YMin = yMin;
		((Rect*)(nint)rect)->m_Height = height8;
		goto IL_03e5;
		IL_03e5:
		return rect;
	}

	private unsafe void ApplySafeArea(Rect r)
	{
		//IL_05cf: Expected VT, but got F4
		//IL_05ec: Expected Obj, but got I4
		//IL_0013: Expected native int or pointer, but got VT
		//IL_002e: Expected F4, but got I4
		//IL_0029: Expected native int or pointer, but got VT
		//IL_0037: Expected Obj, but got I4
		//IL_0603: Expected native int or pointer, but got VT
		//IL_061e: Expected F4, but got I4
		//IL_0619: Expected native int or pointer, but got VT
		//IL_009d: Expected Obj, but got I4
		//IL_0113: Expected I, but got Obj
		//IL_006a: Expected Obj, but got I4
		//IL_0219: Expected I4, but got F4
		//IL_0222: Expected F4, but got Obj
		//IL_0191: Expected I, but got Obj
		//IL_01a1: Expected VT, but got I
		//IL_01bf: Expected I, but got Obj
		//IL_02ae: Expected I4, but got F4
		//IL_02b7: Expected F4, but got Obj
		//IL_024b: Expected I, but got Obj
		//IL_025b: Expected Obj, but got I
		//IL_0279: Expected I, but got Obj
		//IL_0348: Expected I4, but got F4
		//IL_0351: Expected F4, but got Obj
		//IL_02e5: Expected I, but got Obj
		//IL_02f5: Expected Obj, but got I
		//IL_0313: Expected I, but got Obj
		//IL_03e2: Expected I4, but got F4
		//IL_03eb: Expected F4, but got Obj
		//IL_037f: Expected I, but got Obj
		//IL_038f: Expected Obj, but got I
		//IL_03ad: Expected I, but got Obj
		//IL_0486: Expected I4, but got Obj
		//IL_0419: Expected I, but got Obj
		//IL_0429: Expected Obj, but got I
		//IL_0447: Expected I, but got Obj
		//IL_051c: Expected I4, but got Obj
		//IL_04af: Expected I, but got Obj
		//IL_04bf: Expected Obj, but got I
		//IL_04dd: Expected I, but got Obj
		//IL_0545: Expected I, but got Obj
		//IL_0555: Expected Obj, but got I
		//IL_0573: Expected I, but got Obj
		LastSafeArea = (Rect)r.m_XMin;
		bool conformX = ConformX;
		object obj = 0;
		if (!conformX)
		{
			((Rect*)(nint)r)->m_XMin = 0f;
			int width = Screen.width;
			((Rect*)(nint)r)->m_Width = width;
			obj = 1;
		}
		if (!ConformY)
		{
			if (obj == null)
			{
				obj = 1;
			}
			((Rect*)(nint)r)->m_YMin = 0f;
			int height = Screen.height;
			((Rect*)(nint)r)->m_Height = height;
		}
		else if (obj == null)
		{
			obj = 1;
		}
		int width2 = Screen.width;
		int height2 = Screen.height;
		int width3 = Screen.width;
		int height3 = Screen.height;
		RectTransform panel = Panel;
		bool flag = (object)Panel == null;
		Rect rect = r;
		if (!flag)
		{
			Vector2 vector = default;
			Panel.anchorMin = vector;
			panel = Panel;
			bool flag2 = (object)Panel == null;
			rect = (Rect)vector;
			nint num = unchecked((nint)null);
			if (!flag2)
			{
				Panel.anchorMax = vector;
				if (!Logging)
				{
					return;
				}
				object[] array = new object[7];
				string text = name;
				if (text != null)
				{
					nint num2 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v571 @ rdx_v56 (Il2CppClass<System.Object[]>)+40]");
					rect = (Rect)0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj2 = default;
					bool flag3 = obj2 == null;
					num = unchecked((nint)null);
					panel = (RectTransform)(object)text;
					if (flag3)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj3 = default;
						throw obj3;
					}
				}
				array[0] = text;
				if (obj == null)
				{
				}
				int num3 = (int)r.m_XMin;
				object obj5 = default;
				object obj4 = (float)obj5;
				if (obj4 != null)
				{
					nint num4 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v861 @ rdx_v54 (Il2CppClass<System.Object[]>)+40]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj7 = default;
					bool flag4 = obj7 == null;
					num = unchecked((nint)null);
					object obj8 = obj4;
					if (flag4)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj9 = default;
						throw obj9;
					}
				}
				array[1] = obj4;
				num3 = (int)r.m_YMin;
				object obj11 = default;
				object obj10 = (float)obj11;
				if (obj10 != null)
				{
					nint num5 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v935 @ rdx_v52 (Il2CppClass<System.Object[]>)+40]");
					object obj12 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj13 = default;
					bool flag5 = obj13 == null;
					num = unchecked((nint)null);
					object obj14 = obj10;
					if (flag5)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj15 = default;
						throw obj15;
					}
				}
				array[2] = obj10;
				num3 = (int)r.m_Width;
				object obj17 = default;
				object obj16 = (float)obj17;
				if (obj16 != null)
				{
					nint num6 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1027 @ rdx_v50 (Il2CppClass<System.Object[]>)+40]");
					object obj18 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj19 = default;
					bool flag6 = obj19 == null;
					num = unchecked((nint)null);
					object obj20 = obj16;
					if (flag6)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj21 = default;
						throw obj21;
					}
				}
				array[3] = obj16;
				num3 = (int)r.m_Height;
				object obj23 = default;
				object obj22 = (float)obj23;
				if (obj22 != null)
				{
					nint num7 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1055 @ rdx_v48 (Il2CppClass<System.Object[]>)+40]");
					object obj24 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj25 = default;
					bool flag7 = obj25 == null;
					num = unchecked((nint)null);
					object obj26 = obj22;
					if (flag7)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj27 = default;
						throw obj27;
					}
				}
				array[4] = obj22;
				int width4 = Screen.width;
				object obj29 = default;
				object obj28 = (int)obj29;
				if (obj28 != null)
				{
					nint num8 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1085 @ rdx_v46 (Il2CppClass<System.Object[]>)+40]");
					object obj30 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj31 = default;
					bool flag8 = obj31 == null;
					num = unchecked((nint)null);
					object obj32 = obj28;
					if (flag8)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj33 = default;
						throw obj33;
					}
				}
				array[5] = obj28;
				int height4 = Screen.height;
				object obj35 = default;
				object obj34 = (int)obj35;
				if (obj34 != null)
				{
					nint num9 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1115 @ rdx_v44 (Il2CppClass<System.Object[]>)+40]");
					object obj36 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					object obj37 = default;
					bool flag9 = obj37 == null;
					num = unchecked((nint)null);
					object obj38 = obj34;
					if (flag9)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						object obj39 = default;
						throw obj39;
					}
				}
				array[6] = obj34;
				Debug.LogFormat("New safe area applied to {0}: x={1}, y={2}, w={3}, h={4} on full extents w={5}, h={6}", array);
				return;
			}
		}
		throw new NullReferenceException();
	}

	public SafeArea()
	{
		//IL_00f8: Expected VT, but got I4
		//IL_010e: Expected VT, but got I4
		Rect[] nSA_iPhoneX = new Rect[2];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F538B0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F538E0]");
		_ = 0;
		NSA_iPhoneX = nSA_iPhoneX;
		Rect[] nSA_iPhoneXsMax = new Rect[2];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F538C0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F538F0]");
		_ = 0;
		NSA_iPhoneXsMax = nSA_iPhoneXsMax;
		Rect[] nSA_Pixel3XL_LSL = new Rect[2];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F538D0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53940]");
		_ = 0;
		NSA_Pixel3XL_LSL = nSA_Pixel3XL_LSL;
		Rect[] nSA_Pixel3XL_LSR = new Rect[2];
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F538D0]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53950]");
		_ = 0;
		NSA_Pixel3XL_LSR = nSA_Pixel3XL_LSR;
		LastOrientation = ScreenOrientation.AutoRotation;
		LastScreenSize = (Vector2Int)0;
		ConformX = true;
		LastSafeArea = (Rect)0;
		base._002Ector();
	}
}
