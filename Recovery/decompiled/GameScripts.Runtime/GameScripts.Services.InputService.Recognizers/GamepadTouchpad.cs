using System;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

namespace GameScripts.Services.InputService.Recognizers;

public class GamepadTouchpad : IDisposable
{
	private class ReportControls
	{
		public readonly IntegerControl SampleCount;

		public readonly IntegerControl[] Contacts;

		public readonly IntegerControl[] Across;

		public readonly IntegerControl[] Down;

		public ReportControls(InputDevice reader, string report)
		{
			//IL_0061: Expected I, but got Obj
			//IL_0097: Expected I, but got Obj
			//IL_00ce: Expected I, but got Obj
			//IL_00de: Expected Obj, but got I
			//IL_0112: Expected I, but got Obj
			//IL_0130: Expected Obj, but got I
			//IL_0165: Expected I, but got Obj
			//IL_0251: Expected Obj, but got I4
			//IL_018b: Expected I, but got Obj
			//IL_0193: Expected I, but got Obj
			//IL_01a3: Expected Obj, but got I
			//IL_01df: Expected I, but got Obj
			//IL_0274: Expected I, but got Obj
			//IL_0279: Expected I, but got Obj
			//IL_01fd: Expected Obj, but got I
			//IL_023a: Expected I, but got Obj
			//IL_029d: Expected I, but got Obj
			//IL_02b1: Expected I, but got Obj
			//IL_02bf: Expected I, but got Obj
			//IL_04f3: Expected I, but got Obj
			//IL_02d5: Expected I, but got Obj
			//IL_02e5: Expected Obj, but got I
			//IL_0310: Expected I, but got Obj
			//IL_0318: Expected Obj, but got I
			//IL_0326: Expected I, but got Obj
			//IL_0344: Expected Obj, but got I
			//IL_0370: Expected I, but got Obj
			//IL_0378: Expected Obj, but got I
			//IL_0386: Expected I, but got Obj
			//IL_0588: Expected I, but got Obj
			//IL_058d: Expected I, but got Obj
			//IL_039c: Expected I, but got Obj
			//IL_03d2: Expected I, but got Obj
			//IL_03da: Expected Obj, but got I
			//IL_05b1: Expected I, but got Obj
			//IL_05c5: Expected I, but got Obj
			//IL_05d3: Expected I, but got Obj
			//IL_080f: Expected I, but got Obj
			//IL_03fe: Expected I, but got Obj
			//IL_0406: Expected I, but got Obj
			//IL_0416: Expected Obj, but got I
			//IL_0441: Expected I, but got Obj
			//IL_0449: Expected Obj, but got I
			//IL_0457: Expected I, but got Obj
			//IL_05e9: Expected I, but got Obj
			//IL_05f9: Expected Obj, but got I
			//IL_0624: Expected I, but got Obj
			//IL_063a: Expected I, but got Obj
			//IL_0475: Expected Obj, but got I
			//IL_04a2: Expected I, but got Obj
			//IL_04af: Expected I, but got Obj
			//IL_04b7: Expected Obj, but got I
			//IL_04c5: Expected I, but got Obj
			//IL_0658: Expected Obj, but got I
			//IL_0684: Expected I, but got Obj
			//IL_069a: Expected I, but got Obj
			//IL_089c: Expected I, but got Obj
			//IL_08a1: Expected I, but got Obj
			//IL_06b0: Expected I, but got Obj
			//IL_06e6: Expected I, but got Obj
			//IL_08c5: Expected I, but got Obj
			//IL_08d9: Expected I, but got Obj
			//IL_08e7: Expected I, but got Obj
			//IL_0b13: Expected I, but got Obj
			//IL_0712: Expected I, but got Obj
			//IL_071a: Expected I, but got Obj
			//IL_072a: Expected Obj, but got I
			//IL_0755: Expected I, but got Obj
			//IL_076b: Expected I, but got Obj
			//IL_08fd: Expected I, but got Obj
			//IL_090d: Expected Obj, but got I
			//IL_0938: Expected I, but got Obj
			//IL_094e: Expected I, but got Obj
			//IL_0b48: Expected Obj, but got I4
			//IL_0789: Expected Obj, but got I
			//IL_07be: Expected I, but got Obj
			//IL_07cb: Expected I, but got Obj
			//IL_07e1: Expected I, but got Obj
			//IL_096c: Expected Obj, but got I
			//IL_0998: Expected I, but got Obj
			//IL_09ae: Expected I, but got Obj
			//IL_09c4: Expected I, but got Obj
			//IL_09d4: Expected Obj, but got I
			//IL_09fa: Expected I, but got Obj
			//IL_0a26: Expected I, but got Obj
			//IL_0a2e: Expected I, but got Obj
			//IL_0a3e: Expected Obj, but got I
			//IL_0a69: Expected I, but got Obj
			//IL_0a95: Expected Obj, but got I
			//IL_0aca: Expected I, but got Obj
			//IL_0ad7: Expected I, but got Obj
			IntegerControl[] contacts = new IntegerControl[2];
			Contacts = contacts;
			IntegerControl[] across = new IntegerControl[2];
			Across = across;
			IntegerControl[] down = new IntegerControl[2];
			Down = down;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			string path = report + "SampleCount";
			bool flag = reader == null;
			nint num = unchecked((nint)null);
			string text = "SampleCount";
			if (flag)
			{
				goto IL_0b66;
			}
			InputControl inputControl = ((InputControl)reader).get_Item(path);
			nint num2 = (nint)typeof(IntegerControl);
			if (inputControl == null)
			{
				SampleCount = (IntegerControl)inputControl;
				goto IL_0248;
			}
			nint num3 = (nint)inputControl;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ rdx_v26 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ r9_v12 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v167 @ rdx_v26 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
			bool flag2 = num4 < 0;
			InputControl inputControl2 = inputControl;
			nint num5 = (nint)typeof(IntegerControl);
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ r9_v12 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v277 @ rax_v78+FFFFFFF8+v181 @ rax_v77*8]");
				bool flag3 = 0 != (nint)typeof(IntegerControl);
				inputControl2 = inputControl;
				num5 = (nint)typeof(IntegerControl);
				if (!flag3)
				{
					SampleCount = (IntegerControl)inputControl;
					nint num6 = (nint)typeof(IntegerControl);
					nint num7 = (nint)inputControl;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rdx_v57 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r9_v20 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
					nint num8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rdx_v57 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
					bool flag4 = num8 < 0;
					num3 = num7;
					inputControl2 = inputControl;
					num5 = (nint)typeof(IntegerControl);
					if (!flag4)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v245 @ r9_v20 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
						object obj4 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rax_v80+FFFFFFF8+v333 @ rax_v79*8]");
						bool flag5 = 0 != (nint)typeof(IntegerControl);
						num3 = num7;
						inputControl2 = inputControl;
						num5 = (nint)typeof(IntegerControl);
						if (!flag5)
						{
							goto IL_0248;
						}
					}
					goto IL_0ba8;
				}
			}
			goto IL_0b9d;
			IL_0248:
			object obj5 = 0;
			int num9 = default;
			object obj8 = default;
			object obj11 = default;
			object obj14 = default;
			object obj19 = default;
			object obj22 = default;
			object obj23 = default;
			while (true)
			{
				IntegerControl[] contacts2 = Contacts;
				string text2 = num9.ToString();
				string text3 = report + "Contacts" + text2;
				InputControl inputControl3 = ((InputControl)reader).get_Item(text3);
				bool flag6 = Contacts == null;
				InputControl inputControl4 = inputControl3;
				nint num10 = unchecked((nint)null);
				num = unchecked((nint)null);
				text = text3;
				if (flag6)
				{
					break;
				}
				nint num11 = (nint)typeof(IntegerControl);
				bool flag7 = inputControl3 == null;
				nint num12 = unchecked((nint)null);
				nint num13 = (nint)typeof(IntegerControl);
				if (flag7)
				{
					goto IL_04d3;
				}
				nint num14 = (nint)inputControl3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v525 @ rdx_v33 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v586 @ r8_v31 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
				nint num15 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v525 @ rdx_v33 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
				bool flag8 = num15 < 0;
				inputControl4 = inputControl3;
				num3 = unchecked((nint)null);
				inputControl2 = (InputControl)num14;
				num5 = (nint)typeof(IntegerControl);
				nint num17;
				if (!flag8)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v586 @ r8_v31 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v642 @ rax_v73+FFFFFFF8+v587 @ rax_v72*8]");
					bool flag9 = 0 != (nint)typeof(IntegerControl);
					inputControl4 = inputControl3;
					num3 = unchecked((nint)null);
					inputControl2 = (InputControl)num14;
					num5 = (nint)typeof(IntegerControl);
					if (!flag9)
					{
						nint num16 = (nint)contacts2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v786 @ rdx_v54 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl[]>)+40]");
						num17 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag10 = obj8 == null;
						inputControl4 = inputControl3;
						num3 = unchecked((nint)null);
						inputControl2 = (InputControl)num14;
						InputControl inputControl5 = inputControl3;
						if (!flag10)
						{
							nint num18 = (nint)typeof(IntegerControl);
							num12 = (nint)inputControl3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v603 @ rdx_v56 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
							object obj9 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ r8_v20 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
							nint num19 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v603 @ rdx_v56 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
							bool flag11 = num19 < 0;
							inputControl4 = inputControl3;
							num10 = unchecked((nint)null);
							inputControl2 = (InputControl)num12;
							num17 = (nint)typeof(IntegerControl);
							if (!flag11)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v600 @ r8_v20 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
								object obj10 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v605 @ rax_v76+FFFFFFF8+v818 @ rax_v75*8]");
								bool flag12 = 0 != (nint)typeof(IntegerControl);
								num13 = (nint)typeof(IntegerControl);
								inputControl4 = inputControl3;
								num10 = unchecked((nint)null);
								inputControl2 = (InputControl)num12;
								num17 = (nint)typeof(IntegerControl);
								if (!flag12)
								{
									goto IL_04d3;
								}
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
							num3 = num10;
							inputControl5 = inputControl4;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						throw obj11;
					}
				}
				goto IL_0bb8;
				IL_0af3:
				IntegerControl[] down2;
				bool flag13 = num9 >= down2.Length;
				InputControl inputControl6;
				inputControl4 = inputControl6;
				num10 = unchecked((nint)null);
				nint num20;
				num = num20;
				if (!flag13)
				{
					down2[num9] = (IntegerControl)inputControl6;
					obj5 = num9 + 1;
					if ((nint)obj5 >= 2)
					{
						return;
					}
					continue;
				}
				goto IL_0c02;
				IL_0c40:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				InputControl inputControl7 = inputControl4;
				goto IL_0c26;
				IL_04d3:
				bool flag14 = (nint)obj5 >= contacts2.Length;
				inputControl4 = inputControl3;
				num10 = unchecked((nint)null);
				num = num12;
				num17 = num13;
				IntegerControl[] across2;
				InputControl inputControl8;
				nint num22;
				nint num26;
				if (!flag14)
				{
					contacts2[obj5] = (IntegerControl)inputControl3;
					across2 = Across;
					string text4 = num9.ToString();
					string text5 = report + "Across" + text4;
					inputControl8 = ((InputControl)reader).get_Item(text5);
					bool flag15 = Across == null;
					inputControl4 = inputControl8;
					num10 = unchecked((nint)null);
					num = unchecked((nint)null);
					text = text5;
					if (flag15)
					{
						break;
					}
					nint num21 = (nint)typeof(IntegerControl);
					bool flag16 = inputControl8 == null;
					num22 = unchecked((nint)null);
					num17 = (nint)typeof(IntegerControl);
					if (flag16)
					{
						goto IL_07ef;
					}
					nint num23 = (nint)inputControl8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v849 @ rdx_v39 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
					object obj12 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v757 @ r8_v29 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
					nint num24 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v849 @ rdx_v39 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
					bool flag17 = num24 < 0;
					inputControl4 = inputControl8;
					num10 = unchecked((nint)null);
					num = num23;
					num17 = (nint)typeof(IntegerControl);
					if (!flag17)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v757 @ r8_v29 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
						object obj13 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v852 @ rax_v68+FFFFFFF8+v851 @ rax_v67*8]");
						bool flag18 = 0 != (nint)typeof(IntegerControl);
						inputControl4 = inputControl8;
						num10 = unchecked((nint)null);
						num = num23;
						num17 = (nint)typeof(IntegerControl);
						if (!flag18)
						{
							nint num25 = (nint)across2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v901 @ rdx_v51 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl[]>)+40]");
							num26 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							bool flag19 = obj14 == null;
							inputControl4 = inputControl8;
							num10 = unchecked((nint)null);
							num = num23;
							inputControl7 = inputControl8;
							if (flag19)
							{
								goto IL_0c26;
							}
							nint num27 = (nint)typeof(IntegerControl);
							nint num28 = (nint)inputControl8;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v544 @ rdx_v53 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
							object obj15 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v542 @ r8_v30 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
							nint num29 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v544 @ rdx_v53 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
							bool flag20 = num29 < 0;
							inputControl4 = inputControl8;
							num10 = unchecked((nint)null);
							num = num28;
							num26 = (nint)typeof(IntegerControl);
							if (!flag20)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v542 @ r8_v30 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
								object obj16 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v547 @ rax_v71+FFFFFFF8+v546 @ rax_v70*8]");
								bool flag21 = 0 != (nint)typeof(IntegerControl);
								num22 = num28;
								num17 = (nint)typeof(IntegerControl);
								inputControl4 = inputControl8;
								num10 = unchecked((nint)null);
								num = num28;
								num26 = (nint)typeof(IntegerControl);
								if (!flag21)
								{
									goto IL_07ef;
								}
							}
							goto IL_0c40;
						}
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				}
				goto IL_0c02;
				IL_0c02:
				throw new IndexOutOfRangeException();
				IL_07ef:
				bool flag22 = num9 >= across2.Length;
				inputControl4 = inputControl8;
				num10 = unchecked((nint)null);
				num = num22;
				if (flag22)
				{
					goto IL_0c02;
				}
				across2[num9] = (IntegerControl)inputControl8;
				down2 = Down;
				string text6 = num9.ToString();
				string text7 = report + "Down" + text6;
				inputControl6 = ((InputControl)reader).get_Item(text7);
				bool flag23 = Down == null;
				inputControl4 = inputControl6;
				num10 = unchecked((nint)null);
				num = unchecked((nint)null);
				text = text7;
				if (flag23)
				{
					break;
				}
				nint num30 = (nint)typeof(IntegerControl);
				bool flag24 = inputControl6 == null;
				num20 = unchecked((nint)null);
				num17 = (nint)typeof(IntegerControl);
				if (flag24)
				{
					goto IL_0af3;
				}
				nint num31 = (nint)inputControl6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v485 @ rdx_v45 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
				object obj17 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v352 @ r8_v27 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
				nint num32 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v485 @ rdx_v45 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
				bool flag25 = num32 < 0;
				inputControl4 = inputControl6;
				num10 = unchecked((nint)null);
				num = num31;
				num26 = (nint)typeof(IntegerControl);
				if (!flag25)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v352 @ r8_v27 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
					object obj18 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ rax_v63+FFFFFFF8+v487 @ rax_v62*8]");
					bool flag26 = 0 != (nint)typeof(IntegerControl);
					inputControl4 = inputControl6;
					num10 = unchecked((nint)null);
					num = num31;
					num26 = (nint)typeof(IntegerControl);
					if (!flag26)
					{
						nint num33 = (nint)down2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v934 @ rdx_v48 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl[]>)+40]");
						text = (string)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						bool flag27 = obj19 == null;
						inputControl4 = inputControl6;
						num10 = unchecked((nint)null);
						num = num31;
						InputControl inputControl9 = inputControl6;
						if (!flag27)
						{
							nint num34 = (nint)typeof(IntegerControl);
							num = (nint)inputControl6;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ rdx_v50 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
							object obj20 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v691 @ r8_v8 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
							nint num35 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ rdx_v50 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
							bool flag28 = num35 < 0;
							inputControl4 = inputControl6;
							num10 = unchecked((nint)null);
							text = (string)(object)typeof(IntegerControl);
							if (!flag28)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v691 @ r8_v8 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
								object obj21 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ rax_v66+FFFFFFF8+v204 @ rax_v65*8]");
								bool flag29 = 0 != (nint)typeof(IntegerControl);
								num20 = num;
								num17 = (nint)typeof(IntegerControl);
								inputControl4 = inputControl6;
								num10 = unchecked((nint)null);
								text = (string)(object)typeof(IntegerControl);
								if (!flag29)
								{
									goto IL_0af3;
								}
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
							inputControl9 = inputControl4;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
						throw obj22;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				goto IL_0c40;
				IL_0c26:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
				throw obj23;
			}
			goto IL_0b66;
			IL_0bb8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			goto IL_0ba8;
			IL_0b9d:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			return;
			IL_0ba8:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			goto IL_0b9d;
			IL_0b66:
			throw new NullReferenceException();
		}
	}

	private const string ReportLayout = "DualShock4TouchReport";

	private const uint UsbSampleCountOffset = 33u;

	private const uint BluetoothSampleCountOffset = 35u;

	private const uint BluetoothOnlyOffset = 77u;

	private const uint BytesFromSampleCountToFinger = 2u;

	private const uint BytesPerFinger = 4u;

	private const uint BitsPerAxis = 12u;

	private const int MaxSampleCount = 4;

	private const int FingerCount = 2;

	private const int LiftedBit = 128;

	private const float TouchpadWidth = 1920f;

	private static readonly FourCC ReportFormat;

	private readonly ReportControls usbReport;

	private readonly ReportControls bluetoothReport;

	private readonly IntegerControl bluetoothOnlyByte;

	private InputDevice touchedPad;

	private Vector2 fingerPosition;

	private Vector2 movement;

	private int fingerId;

	private bool isFingerDown;

	private bool hasTouchStarted;

	private bool IsTouched__BackingField;

	private bool WasTouchedThisFrame__BackingField;

	private Vector2 Delta__BackingField;

	public bool IsTouched
	{
		get
		{
			return IsTouched__BackingField;
		}
		private set
		{
			IsTouched__BackingField = value;
		}
	}

	public bool WasTouchedThisFrame
	{
		get
		{
			return WasTouchedThisFrame__BackingField;
		}
		private set
		{
			WasTouchedThisFrame__BackingField = value;
		}
	}

	public Vector2 Delta
	{
		get
		{
			Vector2 result = default;
			return result;
		}
		private set
		{
			Delta__BackingField = value;
		}
	}

	public unsafe GamepadTouchpad()
	{
		//IL_001d: Expected VT, but got Ref
		//IL_00a9: Expected I, but got Obj
		//IL_00e7: Expected I, but got Obj
		//IL_00f7: Expected Obj, but got I
		//IL_0123: Expected I, but got Obj
		//IL_00da: Expected I, but got Obj
		//IL_0149: Expected Obj, but got I
		//IL_0176: Expected I, but got Obj
		//IL_01a4: Expected I, but got Obj
		//IL_01ac: Expected I, but got Obj
		//IL_01bc: Expected Obj, but got I
		//IL_01e2: Expected I, but got Obj
		//IL_01e7: Expected I, but got Obj
		//IL_020e: Expected Obj, but got I
		//IL_023b: Expected I, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		Func<InputControlLayout> buildMethod = BuildReportLayout;
		object obj = default;
		InputSystem.RegisterLayoutBuilder(buildMethod, "DualShock4TouchReport", null, (InputDeviceMatcher?)(object)(&obj));
		InputDevice inputDevice = InputSystem.AddDevice("DualShock4TouchReport");
		InputSystem.RemoveDevice(inputDevice);
		usbReport = new ReportControls(inputDevice, "usbReport");
		ReportControls reportControls = (bluetoothReport = new ReportControls(inputDevice, "bluetoothReport"));
		InputControl inputControl = ((InputControl)inputDevice).get_Item("bluetoothOnlyByte");
		nint num = (nint)typeof(IntegerControl);
		if (inputControl == null)
		{
			bluetoothOnlyByte = null;
			InputControl inputControl2 = null;
			nint num2 = unchecked((nint)null);
			goto IL_02db;
		}
		nint num3 = (nint)inputControl;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v13 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r9_v7 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v134 @ rdx_v13 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
		bool flag = num4 < 0;
		nint num5 = (nint)typeof(IntegerControl);
		InputControl inputControl3 = inputControl;
		if (!flag)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v239 @ r9_v7 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ rax_v32+FFFFFFF8+v148 @ rax_v31*8]");
			bool flag2 = 0 != (nint)typeof(IntegerControl);
			num5 = (nint)typeof(IntegerControl);
			inputControl3 = inputControl;
			if (!flag2)
			{
				bluetoothOnlyByte = (IntegerControl)inputControl;
				nint num6 = (nint)typeof(IntegerControl);
				nint num2 = (nint)inputControl;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ rdx_v21 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r9_v8 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+128]");
				nint num7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v162 @ rdx_v21 (Il2CppClass<UnityEngine.InputSystem.Controls.IntegerControl>)+128]");
				bool flag3 = num7 < 0;
				num5 = (nint)reportControls;
				num3 = unchecked((nint)null);
				inputControl3 = (InputControl)(object)"bluetoothReport";
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v210 @ r9_v8 (Il2CppClass<UnityEngine.InputSystem.InputControl>)+A8]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ rax_v34+FFFFFFF8+v167 @ rax_v33*8]");
					bool flag4 = 0 != (nint)typeof(IntegerControl);
					num5 = (nint)typeof(IntegerControl);
					num3 = num2;
					inputControl3 = inputControl;
					if (!flag4)
					{
						InputControl inputControl2 = inputControl;
						goto IL_02db;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_02db:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		Action<InputEventPtr, InputDevice> action = ReadReport;
		action._002Ector((object)this, (IntPtr)(nint)__ldftn(GamepadTouchpad.ReadReport));
		InputEventListener inputEventListener2 = default;
		InputEventListener inputEventListener = inputEventListener2 + action;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		Action<InputDevice, InputDeviceChange> value = ForgetFingerOfLostPad;
		InputSystem.onDeviceChange += value;
	}

	public void Dispose()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		Action<InputEventPtr, InputDevice> action = ReadReport;
		InputEventListener inputEventListener2 = default;
		InputEventListener inputEventListener = inputEventListener2 - action;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		Action<InputDevice, InputDeviceChange> value = ForgetFingerOfLostPad;
		InputSystem.onDeviceChange -= value;
		InputSystem.RemoveLayout("DualShock4TouchReport");
	}

	public void Update()
	{
		//IL_004a: Expected I, but got Obj
		//IL_005a: Expected Obj, but got I
		//IL_0064: Expected VT, but got Obj
		IsTouched__BackingField = isFingerDown;
		WasTouchedThisFrame__BackingField = hasTouchStarted;
		Delta__BackingField = movement;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.GamepadTouchpad)+3C]");
		_ = 0;
		hasTouchStarted = false;
		nint num = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ rax_v3 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj = 0;
		movement = (Vector2)obj;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rdx_v1+4]");
		_ = 0;
	}

	private static InputControlLayout BuildReportLayout()
	{
		//IL_0025: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_0047: Expected VT, but got Obj
		InputControlLayout.Builder builder = new InputControlLayout.Builder();
		if (builder != null)
		{
			InputControlLayout.Builder builder2 = builder.WithName("DualShock4TouchReport");
			nint num = (nint)typeof(GamepadTouchpad);
			if (builder2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rdx_v5 (Il2CppClass<GameScripts.Services.InputService.Recognizers.GamepadTouchpad>)+98]");
				object obj = 0;
				InputControlLayout.Builder builder3 = builder2.WithFormat((FourCC)obj);
				AddReportControls(builder3, "usbReport", 33u);
				AddReportControls(builder3, "bluetoothReport", 35u);
				AddByte(builder3, "bluetoothOnlyByte", 77u);
				if (builder3 != null)
				{
					return builder3.Build();
				}
			}
		}
		return (InputControlLayout)(object)new NullReferenceException();
	}

	private static void AddReportControls(InputControlLayout.Builder builder, string report, uint sampleCountOffset)
	{
		//IL_001f: Expected Obj, but got I4
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected I4, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected I4, but got Unknown
		//IL_00cf: Expected Obj, but got I4
		string name = report + "SampleCount";
		AddByte(builder, name, sampleCountOffset);
		object obj = 0;
		uint num = default;
		do
		{
			object obj2 = obj * 4;
			object obj3 = obj2 + sampleCountOffset;
			string text = num.ToString();
			string name2 = report + "Contacts" + text;
			uint byteOffset = (uint)(obj3 + 2);
			AddByte(builder, name2, byteOffset);
			string text2 = num.ToString();
			string name3 = report + "Across" + text2;
			uint byteOffset2 = (uint)(obj3 + 3);
			AddAxis(builder, name3, byteOffset2, 0u);
			string text3 = num.ToString();
			string name4 = report + "Down" + text3;
			uint byteOffset3 = (uint)(obj3 + 4);
			AddAxis(builder, name4, byteOffset3, 4u);
			obj = num + 1;
		}
		while ((nint)obj < 2);
	}

	private static void AddByte(InputControlLayout.Builder builder, string name, uint byteOffset)
	{
		//IL_003c: Expected I, but got Obj
		//IL_0051: Expected Obj, but got I
		//IL_0066: Expected VT, but got I
		InputControlLayout.Builder.ControlBuilder controlBuilder = builder.AddControl(name);
		InputControlLayout.Builder.ControlBuilder controlBuilder3 = default;
		InputControlLayout.Builder.ControlBuilder controlBuilder2 = controlBuilder3.WithLayout("Integer");
		nint num = (nint)typeof(InputStateBlock);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v108 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.LowLevel.InputStateBlock>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ r8_v5+1C]");
		InputControlLayout.Builder.ControlBuilder controlBuilder4 = controlBuilder3.WithFormat((FourCC)0);
		InputControlLayout.Builder.ControlBuilder controlBuilder5 = controlBuilder3.WithByteOffset(byteOffset);
	}

	private static void AddAxis(InputControlLayout.Builder builder, string name, uint byteOffset, uint bitOffset)
	{
		//IL_003c: Expected I, but got Obj
		//IL_0064: Expected Obj, but got I
		//IL_0079: Expected VT, but got I
		InputControlLayout.Builder.ControlBuilder controlBuilder = builder.AddControl(name);
		InputControlLayout.Builder.ControlBuilder controlBuilder3 = default;
		InputControlLayout.Builder.ControlBuilder controlBuilder2 = controlBuilder3.WithLayout("Integer");
		nint num = (nint)typeof(InputStateBlock);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ r8_v4 (Il2CppClass<UnityEngine.InputSystem.LowLevel.InputStateBlock>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ r8_v5+4]");
		InputControlLayout.Builder.ControlBuilder controlBuilder4 = controlBuilder3.WithFormat((FourCC)0);
		InputControlLayout.Builder.ControlBuilder controlBuilder5 = controlBuilder3.WithByteOffset(byteOffset);
		InputControlLayout.Builder.ControlBuilder controlBuilder6 = controlBuilder3.WithBitOffset(bitOffset);
		InputControlLayout.Builder.ControlBuilder controlBuilder7 = controlBuilder3.WithSizeInBits(12u);
	}

	private unsafe void ReadReport(InputEventPtr eventPtr, InputDevice pad)
	{
		//IL_0013: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		//IL_0147: Expected Obj, but got I
		//IL_0199: Expected Obj, but got I4
		//IL_02b1: Expected Obj, but got I4
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_04a4: Expected Obj, but got I4
		//IL_04bb: Expected Obj, but got I4
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Expected Ref, but got Unknown
		//IL_0206: Expected Obj, but got I4
		//IL_01ba: Expected Obj, but got I4
		//IL_0315: Expected Obj, but got I4
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected Obj, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected Obj, but got Unknown
		//IL_0299: Expected VT, but got F4
		//IL_0361: Expected Obj, but got I4
		if (pad == null)
		{
			return;
		}
		nint num = (nint)typeof(DualShockGamepad);
		nint num2 = (nint)pad;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rdx_v2 (Il2CppClass<UnityEngine.InputSystem.DualShock.DualShockGamepad>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r8_v2 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rdx_v2 (Il2CppClass<UnityEngine.InputSystem.DualShock.DualShockGamepad>)+128]");
		if (num3 < 0)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r8_v2 (Il2CppClass<UnityEngine.InputSystem.InputDevice>)+A8]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v5+FFFFFFF8+v57 @ rax_v4*8]");
		InputEventPtr inputEventPtr = default;
		if (0 != (nint)typeof(DualShockGamepad) || !pad.enabled || !inputEventPtr.IsA<StateEvent>() || (isFingerDown && pad != touchedPad))
		{
			return;
		}
		bool flag = InputControlExtensions.ReadValueFromEvent(bluetoothOnlyByte, inputEventPtr, out var _);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.GamepadTouchpad)+10+v320 @ rax_v8 (System.Boolean)*8]");
		ReportControls reportControls = (ReportControls)0;
		if (!InputControlExtensions.ReadValueFromEvent(reportControls.SampleCount, inputEventPtr, out var value2))
		{
			return;
		}
		bool flag2 = !isFingerDown;
		object obj3 = 0;
		ref Vector2 position = default;
		if (!flag2)
		{
			int num4 = 0;
			object obj4 = 0;
			bool flag3;
			object obj6 = default;
			object obj8 = default;
			Vector2 vector = default;
			do
			{
				if (obj4 == null)
				{
					obj4 = 1;
				}
				if (!TryReadFinger(inputEventPtr, reportControls, num4, out var id, out position) || id != fingerId)
				{
					num4++;
					flag3 = num4 >= 2;
					obj3 = 1;
					continue;
				}
				object obj5 = obj6 - fingerPosition;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.GamepadTouchpad)+34]");
				object obj7 = 0 - obj8;
				fingerPosition = vector;
				float num5 = (float)obj5 / 1920f;
				float num6 = (float)obj7 / 1920f;
				float num7 = num5 + (float)movement;
				float num8 = num6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.InputService.Recognizers.GamepadTouchpad)+3C]");
				float num9 = num8 + 0f;
				movement = (Vector2)num7;
				return;
			}
			while (!flag3);
		}
		object obj9 = value2 - 1;
		bool flag4 = (nint)obj9 > 3;
		int num10 = 0;
		if (!flag4)
		{
			object obj10 = this + 48;
			if (obj3 == null)
			{
			}
			int num11 = 0;
			object obj11 = 0;
			while (true)
			{
				if (obj11 == null)
				{
					obj11 = 1;
				}
				if (!TryReadFinger(inputEventPtr, reportControls, num11, out *(int*)(this + 64), out position))
				{
					num11++;
					if (num11 < 2)
					{
						continue;
					}
					fingerId = 0;
					obj10 = 0;
					num10 = 0;
					break;
				}
				num10 = 1;
				break;
			}
		}
		isFingerDown = (byte)num10 != 0;
		if (num10 != 0)
		{
			touchedPad = pad;
			hasTouchStarted = true;
		}
	}

	private unsafe static bool TryFindFinger(InputEventPtr eventPtr, ReportControls report, int id, out Vector2 position)
	{
		//IL_0096: Expected Obj, but got I4
		//IL_0013: Expected Obj, but got I4
		int num = 0;
		object obj = 0;
		ref Vector2 position2 = default;
		while (true)
		{
			if (obj == null)
			{
				obj = 1;
			}
			if (TryReadFinger(eventPtr, report, num, out var id2, out position2) && id2 == id)
			{
				break;
			}
			num++;
			if (num >= 2)
			{
				ref Vector2 reference = ref *(Vector2*)null;
				return false;
			}
		}
		return true;
	}

	private unsafe static bool TryFindAnyFinger(InputEventPtr eventPtr, ReportControls report, out int id, out Vector2 position)
	{
		//IL_0083: Expected Obj, but got I4
		//IL_0013: Expected Obj, but got I4
		int num = 0;
		object obj = 0;
		ref Vector2 position2 = default;
		while (true)
		{
			if (obj == null)
			{
				obj = 1;
			}
			if (TryReadFinger(eventPtr, report, num, out id, out position2))
			{
				break;
			}
			num++;
			if (num >= 2)
			{
				ref int reference = ref *(int*)null;
				ref Vector2 reference2 = ref *(Vector2*)null;
				return false;
			}
		}
		return true;
	}

	private unsafe static bool TryReadFinger(InputEventPtr eventPtr, ReportControls report, int finger, out int id, out Vector2 position)
	{
		//IL_01c5: Expected Obj, but got I4
		//IL_01d8: Expected I4, but got Obj
		//IL_0097: Expected Obj, but got I4
		ref int reference = ref *(int*)null;
		object obj = 0;
		IntegerControl[] contacts = report.Contacts;
		if (finger < contacts.Length)
		{
			if (InputControlExtensions.ReadValueFromEvent(contacts[finger], eventPtr, out var value))
			{
				int num = value & 0x80;
				bool flag = num == 0;
				object obj2 = !flag;
				if (obj2 == null)
				{
					IntegerControl[] across = report.Across;
					if (finger >= across.Length)
					{
						goto IL_01ca;
					}
					if (InputControlExtensions.ReadValueFromEvent(across[finger], eventPtr, out var _))
					{
						IntegerControl[] down = report.Down;
						if (finger >= down.Length)
						{
							goto IL_01ca;
						}
						if (InputControlExtensions.ReadValueFromEvent(down[finger], eventPtr, out var _))
						{
							int num2 = value & -129;
							reference = ref *(int*)num2;
							object obj3 = default;
							obj = obj3;
							return true;
						}
					}
				}
			}
			return false;
		}
		goto IL_01ca;
		IL_01ca:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	private void ForgetFingerOfLostPad(InputDevice device, InputDeviceChange change)
	{
		//IL_002f: Expected Obj, but got I4
		//IL_005a: Expected Obj, but got I4
		//IL_0067: Expected Obj, but got I8
		//IL_0081: Expected Obj, but got I8
		if (device == touchedPad)
		{
			object obj = change - 1;
			if ((nint)obj <= 8)
			{
				object obj2 = change - 1;
				object obj3 = 6442450944L;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r8_v1+69E024+v41 @ rax_v3*4]");
				object obj4 = 0 + 6442450944L;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v45 @ rax_v5 (should have been resolved before IL gen)");
			}
		}
	}

	static GamepadTouchpad()
	{
		//IL_002f: Expected I, but got Obj
		//IL_003f: Expected Obj, but got I
		//IL_0047: Expected Obj, but got VT
		char d = default;
		FourCC fourCC = new FourCC('D', '4', 'V', d);
		nint num = (nint)typeof(GamepadTouchpad);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v3 (Il2CppClass<GameScripts.Services.InputService.Recognizers.GamepadTouchpad>)+98]");
		object obj = 0;
		obj = fourCC;
	}
}
