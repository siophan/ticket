using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.UI.Common;
using TMPro;
using UnityEngine;

namespace GameScripts.StoryNotes;

public class NotesPageView : UIPanel, IInjectable
{
	private NoteSlotView slotPrefab;

	private RectTransform slotsRoot;

	private RectTransform reader;

	private float readerMaxScale = 0.667f;

	private readonly List<NoteSlotView> slots;

	private IPlayerProgressService playerProgressService;

	private StoryNotesConfig config;

	private StoryNotePaper shownPaper;

	private int pickedIndex;

	private StoryNotesData Notes
	{
		get
		{
			//IL_0039: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+50]");
					return (StoryNotesData)0;
				}
			}
			return (StoryNotesData)(object)new NullReferenceException();
		}
	}

	private int SlotCount
	{
		get
		{
			//IL_00bb: Expected I4, but got Obj
			StoryNotesConfig storyNotesConfig = config;
			if ((object)config != null)
			{
				List<StoryNoteConfig> list = storyNotesConfig.Notes__BackingField;
				if (storyNotesConfig.Notes__BackingField != null)
				{
					StoryNotesConfig storyNotesConfig2 = config;
					List<StoryNoteConfig> list2 = storyNotesConfig2.ExtraNotes__BackingField;
					if (storyNotesConfig2.ExtraNotes__BackingField != null)
					{
						return list2._size + list._size;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private int LastReadSlot
	{
		get
		{
			//IL_026f: Expected I4, but got Obj
			//IL_003c: Expected Obj, but got I
			//IL_0221: Expected Obj, but got I
			//IL_015f: Expected Obj, but got I4
			//IL_01e5: Expected I4, but got I8
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4+50]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v4+50]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rax_v5+14]");
						if ((nint)0 <= (nint)0)
						{
							StoryNotesConfig storyNotesConfig = config;
							if ((object)config != null)
							{
								List<StoryNoteConfig> list = storyNotesConfig.Notes__BackingField;
								if (storyNotesConfig.Notes__BackingField != null)
								{
									int num = list._size;
									do
									{
										List<StoryNoteConfig> list2 = storyNotesConfig.Notes__BackingField;
										if (storyNotesConfig.Notes__BackingField == null)
										{
											break;
										}
										StoryNotesConfig storyNotesConfig2 = config;
										if ((object)config == null)
										{
											break;
										}
										List<StoryNoteConfig> list3 = storyNotesConfig2.ExtraNotes__BackingField;
										if (storyNotesConfig2.ExtraNotes__BackingField == null)
										{
											break;
										}
										object obj3 = list3._size + list2._size;
										if (num < (nint)obj3)
										{
											if (!IsRead(num))
											{
												storyNotesConfig = config;
												num++;
												continue;
											}
											return num;
										}
										return -1;
									}
									while ((object)config != null);
								}
							}
						}
						else if (playerProgressService != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							object obj4 = default;
							if (obj4 != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rax_v7+50]");
								object obj5 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rax_v7+50]");
								if ((nint)0 != 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rax_v8+14]");
									return (int)(-1);
								}
							}
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
	{
		this.playerProgressService = playerProgressService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		StoryNotesConfig storyNotesConfig = default;
		config = storyNotesConfig;
	}

	private void OnDestroy()
	{
		//IL_0241: Expected Obj, but got I4
		//IL_0262: Expected Obj, but got I4
		//IL_0280: Expected Obj, but got I
		//IL_00da: Expected I, but got Obj
		//IL_00f8: Expected I, but got Obj
		//IL_00fd: Expected I, but got Obj
		//IL_0292: Expected Obj, but got I
		//IL_009c: Expected I, but got Obj
		//IL_00a5: Expected Obj, but got I4
		//IL_016a: Expected Obj, but got I
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected Obj, but got Unknown
		//IL_0196: Expected Obj, but got I
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01d5: Expected I, but got Obj
		//IL_01da: Expected I, but got Obj
		//IL_017c: Expected Obj, but got I
		//IL_01fe: Expected I, but got Obj
		//IL_0203: Expected I, but got Obj
		List<NoteSlotView> list = slots;
		bool flag = slots == null;
		object obj = 0;
		Delegate obj3 = default;
		Delegate obj2 = obj3;
		nint num2 = default;
		nint num = num2;
		nint num4 = default;
		nint num3 = num4;
		object obj4 = 0;
		if (!flag)
		{
			object obj5 = default;
			object obj9 = default;
			while (true)
			{
				if ((nint)obj4 >= list._size)
				{
					return;
				}
				bool flag2 = slots == null;
				obj3 = obj2;
				num2 = num;
				num4 = num3;
				if (flag2)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Action<NoteSlotView> action = Pick;
				bool flag3 = obj5 == null;
				obj3 = obj2;
				num2 = num;
				num4 = 0;
				if (flag3)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ rax_v4+58]");
				Delegate obj6 = (Delegate)0;
				Delegate obj7;
				nint num5;
				NotesPageView notesPageView;
				while (true)
				{
					obj7 = Delegate.Remove(obj6, action);
					if ((object)obj7 == null)
					{
						num5 = (nint)action;
						object obj8 = 0;
					}
					else
					{
						((NotesPageView)(object)obj7).Pick((NoteSlotView)(object)typeof(Action<NoteSlotView>));
						bool flag4 = obj9 == null;
						num5 = (nint)typeof(Action<NoteSlotView>);
						object obj8 = obj9;
						obj3 = obj7;
						num2 = (nint)typeof(Action<NoteSlotView>);
						num4 = unchecked((nint)null);
						if (flag4)
						{
							((NotesPageView)(object)obj3).Pick((NoteSlotView)num2);
							return;
						}
					}
					Delegate obj10 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ rax_v4+58]");
					bool flag5 = (object)obj10 == null;
					Delegate obj11 = obj6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ rax_v4+58]");
					Delegate obj12;
					if ((object)obj11 == null)
					{
						obj12 = obj6;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ rax_v4+58]");
						obj12 = (Delegate)0;
					}
					notesPageView = (NotesPageView)(obj5 + 88);
					if (flag5)
					{
						break;
					}
					notesPageView.Pick((NoteSlotView)num5);
					obj6 = obj12;
				}
				notesPageView.Pick((NoteSlotView)num5);
				list = slots;
				obj++;
				bool flag6 = slots == null;
				obj3 = obj7;
				num2 = (nint)typeof(Action<NoteSlotView>);
				num4 = unchecked((nint)null);
				if (flag6)
				{
					break;
				}
				obj2 = obj7;
				num = (nint)typeof(Action<NoteSlotView>);
				num3 = unchecked((nint)null);
				obj4 = obj;
			}
		}
		throw new NullReferenceException();
	}

	public void Show()
	{
		//IL_0142: Expected Obj, but got I
		//IL_010a: Expected I4, but got I8
		//IL_0287: Expected Obj, but got I
		//IL_01d7: Expected Obj, but got I4
		//IL_025e: Expected I4, but got I8
		MakeSlots();
		List<NoteSlotView> list = slots;
		int num = 0;
		int num2 = 0;
		NoteSlotView noteSlotView = default;
		NoteSlotView noteSlotView2 = default;
		while (num < list._size)
		{
			if (!IsRead(num2))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				noteSlotView.ShowBlank();
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				StoryNoteConfig note = GetNote(num2);
				noteSlotView2.ShowNote(note);
			}
			list = slots;
			num2++;
			num = num2;
		}
		int num3;
		if (pickedIndex >= 0)
		{
			if (!IsRead(pickedIndex))
			{
				pickedIndex = -1;
			}
			if (pickedIndex >= 0)
			{
				num3 = pickedIndex;
				goto IL_02f1;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v237 @ rax_v9+50]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rax_v10+14]");
		if ((nint)0 <= (nint)0)
		{
			StoryNotesConfig storyNotesConfig = config;
			List<StoryNoteConfig> list2 = storyNotesConfig.Notes__BackingField;
			num3 = list2._size;
			while (true)
			{
				List<StoryNoteConfig> list3 = storyNotesConfig.Notes__BackingField;
				StoryNotesConfig storyNotesConfig2 = config;
				List<StoryNoteConfig> list4 = storyNotesConfig2.ExtraNotes__BackingField;
				object obj2 = list4._size + list3._size;
				if (num3 < (nint)obj2)
				{
					if (IsRead(num3))
					{
						break;
					}
					storyNotesConfig = config;
					num3++;
					if ((object)config == null)
					{
						throw new NullReferenceException();
					}
					continue;
				}
				num3 = -1;
				break;
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ rax_v12+50]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ rdi_v5+14]");
			num3 = (int)(-1);
		}
		goto IL_02f1;
		IL_02f1:
		Pick(num3);
		ShowRoot();
	}

	public void Hide()
	{
		HideRoot();
	}

	private void MakeSlots()
	{
		//IL_010a: Expected Obj, but got I4
		//IL_01b4: Expected I, but got Obj
		//IL_0224: Expected I, but got Obj
		//IL_023a: Expected I, but got Obj
		//IL_0250: Expected I, but got Obj
		//IL_057e: Expected Obj, but got I
		//IL_01e1: Expected I, but got Obj
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Expected Obj, but got Unknown
		//IL_02f6: Expected Obj, but got I
		//IL_0323: Expected I, but got Obj
		//IL_0339: Expected I, but got Obj
		//IL_02d3: Expected Obj, but got I
		//IL_037a: Expected I4, but got Obj
		//IL_039c: Expected I, but got Obj
		//IL_046e: Expected I, but got Obj
		//IL_03fe: Expected Obj, but got I
		//IL_04d9: Expected I, but got Obj
		//IL_0503: Expected I, but got Obj
		List<NoteSlotView> list = slots;
		if (slots != null)
		{
			int num = list._size;
			StoryNotesConfig storyNotesConfig = config;
			bool flag = (object)config == null;
			nint num3 = default;
			nint num2 = num3;
			Delegate obj2 = default;
			Delegate obj = obj2;
			InjectionMethod injectionMethod2 = default;
			InjectionMethod injectionMethod = injectionMethod2;
			nint num5 = default;
			nint num4 = num5;
			if (!flag)
			{
				int num6 = default;
				while (true)
				{
					List<StoryNoteConfig> list2 = storyNotesConfig.Notes__BackingField;
					bool flag2 = storyNotesConfig.Notes__BackingField == null;
					num3 = num2;
					obj2 = obj;
					injectionMethod2 = injectionMethod;
					num5 = num4;
					if (flag2)
					{
						break;
					}
					StoryNotesConfig storyNotesConfig2 = config;
					bool flag3 = (object)config == null;
					num3 = num2;
					obj2 = obj;
					injectionMethod2 = injectionMethod;
					num5 = num4;
					if (flag3)
					{
						break;
					}
					List<StoryNoteConfig> list3 = storyNotesConfig2.ExtraNotes__BackingField;
					bool flag4 = storyNotesConfig2.ExtraNotes__BackingField == null;
					num3 = num2;
					obj2 = obj;
					injectionMethod2 = injectionMethod;
					num5 = num4;
					if (flag4)
					{
						break;
					}
					object obj3 = list3._size + list2._size;
					if (num >= (nint)obj3)
					{
						return;
					}
					NoteSlotView noteSlotView = AssetsProvider.Instantiate(slotPrefab, slotsRoot);
					bool flag5 = (object)noteSlotView == null;
					num3 = num2;
					obj2 = obj;
					injectionMethod2 = InjectionMethod.GameObjectHierarchy;
					num5 = 0;
					if (flag5)
					{
						break;
					}
					TMP_Text number = noteSlotView.number;
					noteSlotView.Index__BackingField = num;
					string text = num6.ToString();
					nint num7 = (nint)number;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v379 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
					Action<NoteSlotView> action = Pick;
					Delegate obj4 = noteSlotView.OnPicked;
					Delegate obj5;
					nint num8;
					NoteSlotView original;
					while (true)
					{
						obj5 = Delegate.Combine(obj4, action);
						NoteSlotView onPicked;
						if ((object)obj5 == null)
						{
							num8 = (nint)action;
							onPicked = null;
						}
						else
						{
							NoteSlotView noteSlotView2 = AssetsProvider.Instantiate((NoteSlotView)(object)obj5, (Transform)(object)typeof(Action<NoteSlotView>), InjectionMethod.None);
							bool flag6 = (object)noteSlotView2 == null;
							num8 = (nint)typeof(Action<NoteSlotView>);
							onPicked = noteSlotView2;
							num3 = (nint)typeof(Action<NoteSlotView>);
							obj2 = obj5;
							injectionMethod2 = InjectionMethod.None;
							num5 = unchecked((nint)null);
							if (flag6)
							{
								NoteSlotView noteSlotView3 = AssetsProvider.Instantiate((NoteSlotView)(object)obj2, (Transform)num3, injectionMethod2);
								throw new NullReferenceException();
							}
						}
						bool flag7 = (object)obj4 == noteSlotView.OnPicked;
						Delegate obj6;
						if ((object)obj4 == noteSlotView.OnPicked)
						{
							noteSlotView.OnPicked = (Action<NoteSlotView>)(object)onPicked;
							obj6 = obj4;
						}
						else
						{
							obj6 = noteSlotView.OnPicked;
						}
						original = (NoteSlotView)(noteSlotView + 88);
						if (flag7)
						{
							break;
						}
						NoteSlotView noteSlotView4 = AssetsProvider.Instantiate(original, (Transform)num8, InjectionMethod.None);
						obj4 = obj6;
					}
					NoteSlotView noteSlotView5 = AssetsProvider.Instantiate(original, (Transform)num8, InjectionMethod.None);
					List<System.__Canon> list4 = (List<System.__Canon>)(object)slots;
					bool flag8 = slots == null;
					num3 = (nint)typeof(Action<NoteSlotView>);
					obj2 = obj5;
					injectionMethod2 = InjectionMethod.None;
					num5 = unchecked((nint)null);
					if (flag8)
					{
						break;
					}
					nint num9 = 0;
					int version = list4._version + 1;
					list4._version = version;
					injectionMethod2 = (InjectionMethod)list4._items;
					bool flag9 = list4._items == null;
					num3 = (nint)typeof(Action<NoteSlotView>);
					obj2 = obj5;
					num5 = 0;
					if (flag9)
					{
						break;
					}
					int size = list4._size;
					int size2 = list4._size;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v275 @ r8_v2 (GameScripts.Core.Services.InjectionMethod)+18]");
					if ((nint)size2 >= (nint)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ r9_v9 (Il2CppMethodInfo)+38]");
						object obj7 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ r8_v15+58]");
						injectionMethod2 = InjectionMethod.None;
						((List<System.__Canon>)(object)slots).AddWithResize((System.__Canon)(object)noteSlotView);
					}
					else
					{
						int size3 = list4._size + 1;
						list4._size = size3;
						int size4 = list4._size;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v275 @ r8_v2 (GameScripts.Core.Services.InjectionMethod)+18]");
						bool flag10 = (nint)size4 >= (nint)0;
						num3 = (nint)typeof(Action<NoteSlotView>);
						obj2 = obj5;
						num5 = 0;
						if (flag10)
						{
							throw new IndexOutOfRangeException();
						}
						injectionMethod2 += 32;
					}
					storyNotesConfig = config;
					num++;
					bool flag11 = (object)config == null;
					num3 = (nint)typeof(Action<NoteSlotView>);
					obj2 = obj5;
					num5 = 0;
					if (flag11)
					{
						break;
					}
					num2 = (nint)typeof(Action<NoteSlotView>);
					obj = obj5;
					injectionMethod = injectionMethod2;
					num4 = 0;
				}
			}
		}
		throw new NullReferenceException();
	}

	private void FillSlots()
	{
		List<NoteSlotView> list = slots;
		int num = 0;
		int num2 = 0;
		NoteSlotView noteSlotView = default;
		NoteSlotView noteSlotView2 = default;
		while (num < list._size)
		{
			if (!IsRead(num2))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				noteSlotView.ShowBlank();
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				StoryNoteConfig note = GetNote(num2);
				noteSlotView2.ShowNote(note);
			}
			list = slots;
			num2++;
			num = num2;
		}
	}

	private StoryNoteConfig GetNote(int slot)
	{
		//IL_0117: Expected Obj, but got I4
		StoryNotesConfig storyNotesConfig = config;
		if ((object)config != null)
		{
			List<StoryNoteConfig> list = storyNotesConfig.Notes__BackingField;
			if (storyNotesConfig.Notes__BackingField != null)
			{
				StoryNotesConfig storyNotesConfig2 = config;
				if (slot < list._size)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					StoryNoteConfig result = default;
					return result;
				}
				if ((object)config != null)
				{
					List<StoryNoteConfig> list2 = storyNotesConfig2.Notes__BackingField;
					if (storyNotesConfig2.Notes__BackingField != null && storyNotesConfig2.ExtraNotes__BackingField != null)
					{
						object obj = slot - list2._size;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						StoryNoteConfig result2 = default;
						return result2;
					}
				}
			}
		}
		return (StoryNoteConfig)(object)new NullReferenceException();
	}

	private bool IsRead(int slot)
	{
		//IL_0251: Expected I4, but got Obj
		//IL_00b8: Expected Obj, but got I
		//IL_00f2: Expected Obj, but got I
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected I4, but got Unknown
		//IL_01e9: Expected Obj, but got I
		//IL_023a: Expected Obj, but got I
		StoryNotesConfig storyNotesConfig = config;
		if ((object)config != null)
		{
			List<StoryNoteConfig> list = storyNotesConfig.Notes__BackingField;
			if (storyNotesConfig.Notes__BackingField != null)
			{
				if (slot < list._size)
				{
					if (playerProgressService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						object obj = default;
						if (obj != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rax_v12+50]");
							object obj2 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ rax_v12+50]");
							if ((nint)0 != 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ rax_v13+14]");
								object obj3 = (nint)slot - (nint)0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v156 @ rax_v13+14]");
								int num = (int)((nint)slot ^ (nint)0);
								int num2 = slot ^ obj3;
								int num3 = num & num2;
								bool flag = num3 < 0;
								bool flag2 = (nint)obj3 < 0;
								return flag2 != flag;
							}
						}
					}
				}
				else if (playerProgressService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj4 = default;
					if (obj4 != null)
					{
						StoryNotesConfig storyNotesConfig2 = config;
						if ((object)config != null)
						{
							List<StoryNoteConfig> list2 = storyNotesConfig2.Notes__BackingField;
							if (storyNotesConfig2.Notes__BackingField != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rax_v6+50]");
								object obj5 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ rax_v6+50]");
								if ((nint)0 != 0)
								{
									int item = slot - list2._size;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rdi_v3+20]");
									if ((nint)0 != 0)
									{
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rdi_v3+20]");
										return ((List<int>)0).Contains(item);
									}
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void Pick(NoteSlotView slot)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 15 Invalid \"Jump target not found in method: 0x180680F20\"");
		throw new NullReferenceException();
	}

	private void Pick(int index)
	{
		//IL_001d: Expected Obj, but got I4
		//IL_0026: Expected Obj, but got I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		pickedIndex = index;
		List<NoteSlotView> list = slots;
		object obj = 0;
		object obj2 = 0;
		NoteSlotView noteSlotView = default;
		while ((nint)obj < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if ((nint)obj2 != index)
			{
				noteSlotView.HidePicked();
			}
			else
			{
				noteSlotView.ShowPicked();
			}
			list = slots;
			obj2++;
			obj = obj2;
		}
		if (index >= 0)
		{
			StoryNotesConfig storyNotesConfig = config;
			List<StoryNoteConfig> list2 = storyNotesConfig.Notes__BackingField;
			bool flag = index < list2._size;
			int num = index;
			if (!flag)
			{
				num = index - list2._size;
				list2 = storyNotesConfig.ExtraNotes__BackingField;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 181 Invalid \"Jump target not found in method: 0x180681010\"");
		throw new NullReferenceException();
	}

	private unsafe void ShowPaper(StoryNoteConfig note)
	{
		//IL_0112: Expected I, but got Obj
		//IL_0151: Expected I, but got Obj
		//IL_0450: Expected I, but got Obj
		//IL_01d7: Expected I, but got Obj
		//IL_022d: Expected I, but got Obj
		//IL_023c: Expected Obj, but got I4
		//IL_0263: Expected I, but got Obj
		//IL_0272: Expected Obj, but got I4
		//IL_02ad: Expected I, but got Obj
		//IL_02bc: Expected Obj, but got I4
		//IL_0304: Expected I, but got Obj
		//IL_0313: Expected Obj, but got I4
		//IL_0340: Expected F4, but got Obj
		//IL_0496: Expected VT, but got Ref
		//IL_0378: Expected I, but got Obj
		//IL_0388: Expected Obj, but got I4
		//IL_03a8: Expected Obj, but got F4
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Expected Obj, but got Unknown
		//IL_03eb: Expected Obj, but got I4
		//IL_03f4: Expected Obj, but got I4
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Expected Obj, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Expected Obj, but got Unknown
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Expected Obj, but got Unknown
		StoryNoteConfig storyNoteConfig;
		if ((bool)shownPaper)
		{
			bool flag = (object)shownPaper == null;
			storyNoteConfig = null;
			if (flag)
			{
				goto IL_042b;
			}
			GameObject obj = shownPaper.gameObject;
			UnityEngine.Object.Destroy(obj);
		}
		if (note == null)
		{
			return;
		}
		StoryNotePaper storyNotePaper = (shownPaper = AssetsProvider.Instantiate(note.Paper__BackingField, reader));
		bool flag2 = (object)shownPaper == null;
		nint num = 5;
		nint num2 = 0;
		storyNoteConfig = (StoryNoteConfig)(object)storyNotePaper;
		Transform transform2;
		IndexOutOfRangeException original;
		if (!flag2)
		{
			shownPaper.Show(note);
			bool flag3 = (object)shownPaper == null;
			num = unchecked((nint)null);
			num2 = 0;
			storyNoteConfig = note;
			if (!flag3)
			{
				Transform transform = shownPaper.transform;
				bool flag4 = (object)transform == null;
				num = unchecked((nint)null);
				num2 = 0;
				storyNoteConfig = (StoryNoteConfig)(object)typeof(RectTransform);
				if (!flag4)
				{
					bool flag5 = (object)transform.GetType() != typeof(RectTransform);
					transform2 = null;
					if (!flag5)
					{
						transform2 = transform;
					}
					bool flag6 = (object)transform2 == null;
					num = unchecked((nint)null);
					num2 = 0;
					storyNoteConfig = (StoryNoteConfig)(object)typeof(RectTransform);
					original = (IndexOutOfRangeException)(object)transform;
					if (flag6)
					{
						goto IL_04e3;
					}
					Rect rect = ((RectTransform)transform2).rect;
					bool flag7 = (object)reader == null;
					num = unchecked((nint)null);
					num2 = 0;
					storyNoteConfig = (StoryNoteConfig)(object)reader;
					if (!flag7)
					{
						Rect rect2 = reader.rect;
						float[] array = new float[3];
						bool flag8 = array == null;
						num = unchecked((nint)null);
						num2 = 0;
						storyNoteConfig = (StoryNoteConfig)3;
						if (!flag8)
						{
							bool flag9 = array.Length <= 0;
							num = unchecked((nint)null);
							num2 = 0;
							storyNoteConfig = (StoryNoteConfig)3;
							if (!flag9)
							{
								array[0] = readerMaxScale;
								bool flag10 = array.Length <= 1;
								num = unchecked((nint)null);
								num2 = 0;
								storyNoteConfig = (StoryNoteConfig)3;
								if (!flag10)
								{
									object obj2 = default;
									float num3 = (float)obj2 / (float)obj2;
									array[1] = num3;
									bool flag11 = array.Length <= 2;
									num = unchecked((nint)null);
									num2 = 0;
									storyNoteConfig = (StoryNoteConfig)3;
									if (!flag11)
									{
										object obj3 = obj2 / obj2;
										array[2] = (float)obj3;
										if (array.Length == 0)
										{
											goto IL_0489;
										}
										bool flag12 = array.Length <= 0;
										num = unchecked((nint)null);
										num2 = 0;
										storyNoteConfig = (StoryNoteConfig)array.Length;
										if (!flag12)
										{
											object obj4 = array[0];
											if (array.Length <= 1)
											{
												goto IL_0489;
											}
											num2 = array.Length;
											object obj5 = array + 36;
											storyNoteConfig = (StoryNoteConfig)1;
											StoryNoteConfig storyNoteConfig2 = (StoryNoteConfig)1;
											while (true)
											{
												bool flag13 = (nint)storyNoteConfig2 >= num2;
												num = array.Length;
												if (flag13)
												{
													break;
												}
												if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
												{
													obj4 = obj5;
												}
												storyNoteConfig2 = (StoryNoteConfig)(storyNoteConfig2 + 1);
												storyNoteConfig = (StoryNoteConfig)(storyNoteConfig + 1);
												obj5 += 4;
												if ((nint)storyNoteConfig < array.Length)
												{
													continue;
												}
												goto IL_0489;
											}
										}
									}
								}
							}
							original = new IndexOutOfRangeException();
							goto IL_04e3;
						}
					}
				}
			}
		}
		goto IL_042b;
		IL_042b:
		throw new NullReferenceException();
		IL_0489:
		object obj6 = default;
		transform2.localScale = (Vector3)(&obj6);
		return;
		IL_04e3:
		StoryNotePaper storyNotePaper2 = AssetsProvider.Instantiate((StoryNotePaper)(object)original, (Transform)(object)storyNoteConfig, (InjectionMethod)num);
	}

	public NotesPageView()
	{
		//IL_0014: Expected I4, but got I8
		List<NoteSlotView> list = new List<NoteSlotView>();
		slots = list;
		pickedIndex = -1;
		base._002Ector();
	}
}
