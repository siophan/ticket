using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.BugReports;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.UI.Buttons;
using GameScripts.UI.Windows.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.DebugMenu.Report;

public class LogListView : MonoBehaviour
{
	[Serializable]
	private class FilterTab
	{
		public SettingsTab Tab
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}

		public LogFilter Filter
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		}
	}

	private LogRowView rowPrefab;

	private RectTransform rows;

	private ScrollRect scrollRect;

	private TMP_Text counts;

	private FilterTab[] filterTabs;

	private string countsFormat = "Errors {0}   Warnings {1}   Messages {2}";

	private int maxRows = 300;

	private float refreshInterval = 0.5f;

	private readonly List<LogEntry> entries;

	private readonly List<LogRowView> spawnedRows;

	private LogFilter filter;

	private LogEntry picked;

	private int shownVersion;

	private float nextRefreshTime;

	private Action<LogEntry> m_OnEntryPicked;

	public LogEntry PickedEntry => picked;

	public event Action<LogEntry> OnEntryPicked
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnEntryPicked;
			Action<LogEntry> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<LogEntry> onEntryPicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onEntryPicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<LogEntry>);
					onEntryPicked = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnEntryPicked;
				Delegate obj3;
				if ((object)obj == this.m_OnEntryPicked)
				{
					this.m_OnEntryPicked = onEntryPicked;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnEntryPicked;
				}
				object obj4 = this + 128;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnEntryPicked;
			Action<LogEntry> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<LogEntry> onEntryPicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onEntryPicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<LogEntry>);
					onEntryPicked = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnEntryPicked;
				Delegate obj3;
				if ((object)obj == this.m_OnEntryPicked)
				{
					this.m_OnEntryPicked = onEntryPicked;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnEntryPicked;
				}
				object obj4 = this + 128;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void OnEnable()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		FilterTab[] array = filterTabs;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		while ((nint)obj3 < array.Length)
		{
			FilterTab[] array2 = filterTabs;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rsi_v4+v75 @ rax_v10 (FilterTab[])]");
			object obj4 = 0;
			Action<SettingsTab> value = SelectFilter;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rcx_v8+10]");
			((SettingsTab)0).OnClicked += value;
			array = filterTabs;
			obj++;
			obj2 += 8;
			obj3 = obj;
		}
		ShowFilterTabs();
		Refresh();
	}

	private void OnDisable()
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0044: Expected Obj, but got I
		//IL_0074: Expected Obj, but got I
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		FilterTab[] array = filterTabs;
		object obj = 0;
		object obj2 = 32;
		object obj3 = 0;
		while ((nint)obj3 < array.Length)
		{
			FilterTab[] array2 = filterTabs;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rsi_v4+v75 @ rax_v8 (FilterTab[])]");
			object obj4 = 0;
			Action<SettingsTab> value = SelectFilter;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rcx_v6+10]");
			((SettingsTab)0).OnClicked -= value;
			array = filterTabs;
			obj++;
			obj2 += 8;
			obj3 = obj;
		}
	}

	private void Update()
	{
		int version = LogRecorder.Version;
		if (version != shownVersion)
		{
			float unscaledTime = Time.unscaledTime;
			if (!(unscaledTime < nextRefreshTime))
			{
				Refresh();
			}
		}
	}

	private void SelectFilter(SettingsTab tab)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_0029: Expected Obj, but got I4
		//IL_004d: Expected Obj, but got I
		//IL_0103: Expected Obj, but got I
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_0080: Expected Obj, but got I4
		//IL_00a4: Expected Obj, but got I
		FilterTab[] array = filterTabs;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 32;
		object obj4 = 0;
		while ((nint)obj4 < array.Length)
		{
			FilterTab[] array2 = filterTabs;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r14_v4+v72 @ rax_v10 (FilterTab[])]");
			object obj5 = 0;
			if (obj2 == null)
			{
				obj2 = 1;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rcx_v8+10]");
			if ((UnityEngine.Object)0 == tab)
			{
				FilterTab[] array3 = filterTabs;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v69 @ r14_v4+v73 @ rax_v15 (FilterTab[])]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v74 @ rax_v16+18]");
				filter = LogFilter.All;
			}
			array = filterTabs;
			obj++;
			obj3 += 8;
			obj4 = obj;
		}
		ShowFilterTabs();
		Refresh();
	}

	private unsafe void ShowFilterTabs()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I
		//IL_00cb: Expected Obj, but got I
		//IL_00e0: Expected Obj, but got I
		//IL_0089: Expected Obj, but got I
		//IL_0099: Expected Obj, but got I
		//IL_00b6: Expected F4, but got I4
		//IL_0121: Expected VT, but got Ref
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		FilterTab[] array = filterTabs;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		Color color = default;
		while ((nint)obj2 < array.Length)
		{
			FilterTab[] array2 = filterTabs;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rdi_v4+v130 @ rax_v7 (FilterTab[])]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rdx_v4+18]");
			SettingsTab settingsTab;
			float selectedLookAlpha;
			if ((nint)0 != (nint)filter)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rdi_v4+v130 @ rax_v7 (FilterTab[])]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ rax_v12+10]");
				settingsTab = (SettingsTab)0;
				settingsTab.IsSelected__BackingField = false;
				selectedLookAlpha = 0f;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rdi_v4+v130 @ rax_v7 (FilterTab[])]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v137 @ rcx_v8+10]");
				settingsTab = (SettingsTab)0;
				settingsTab.IsSelected__BackingField = true;
				selectedLookAlpha = 1f;
			}
			settingsTab.TweenLook(selectedLookAlpha, (Color)(&color));
			array = filterTabs;
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
	}

	private void Refresh()
	{
		//IL_006d: Expected I4, but got Obj
		//IL_0088: Expected I4, but got Obj
		//IL_00a3: Expected I4, but got Obj
		//IL_00cf: Expected I, but got Obj
		//IL_00df: Expected Obj, but got I
		//IL_01b7: Expected Obj, but got I4
		//IL_01cf: Expected Obj, but got I4
		//IL_0148: Expected Obj, but got I4
		//IL_0258: Expected Obj, but got I4
		//IL_02ff: Expected Obj, but got I4
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_033b: Expected Obj, but got I4
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected Obj, but got Unknown
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Expected Obj, but got Unknown
		//IL_0569: Expected Obj, but got I4
		//IL_0432: Expected Obj, but got I4
		int version = LogRecorder.Version;
		shownVersion = version;
		float unscaledTime = Time.unscaledTime;
		float num = unscaledTime + refreshInterval;
		nextRefreshTime = num;
		LogRecorder.CopyEntries(entries);
		TMP_Text tMP_Text = counts;
		int errorCount = LogRecorder.ErrorCount;
		object obj = default;
		object arg = (int)obj;
		int warningCount = LogRecorder.WarningCount;
		object obj2 = default;
		object arg2 = (int)obj2;
		int messageCount = LogRecorder.MessageCount;
		object obj3 = default;
		object arg3 = (int)obj3;
		string text = string.Format(countsFormat, arg, arg2, arg3);
		nint num2 = (nint)tMP_Text;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v103 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		object obj7;
		if (LogRecorder.HasUnseenErrors)
		{
			LogRecorder.MarkErrorsSeen();
			List<LogEntry> list = entries;
			bool flag = (nint)entries < 0;
			object obj5 = list._size - 1;
			if (!flag)
			{
				LogEntry logEntry = default;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					bool isError = logEntry.IsError;
					if (isError)
					{
						break;
					}
					obj5--;
					if ((isError ? 1 : 0) >= (false ? 1 : 0))
					{
						continue;
					}
					goto IL_01ae;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				LogEntry logEntry2 = default;
				picked = logEntry2;
				object obj6 = filter - 2;
				if ((nint)obj6 <= 1)
				{
					filter = LogFilter.All;
					ShowFilterTabs();
				}
				obj7 = 1;
				goto IL_0530;
			}
		}
		goto IL_01ae;
		IL_0530:
		List<LogEntry> list2 = entries;
		bool flag2 = (nint)entries < 0;
		object obj8 = list2._size - 1;
		int num3 = 0;
		object obj9 = obj4;
		int num4 = 0;
		if (!flag2)
		{
			LogEntry logEntry3 = default;
			object obj12;
			object obj14 = default;
			LogEntry entry = default;
			do
			{
				bool flag3 = num3 >= maxRows;
				obj9 = obj4;
				num4 = num3;
				if (flag3)
				{
					break;
				}
				bool flag4 = entries == null;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				object obj10 = filter - 1;
				bool flag5;
				if (!flag4)
				{
					object obj11 = obj10 - 1;
					if (!flag4)
					{
						if ((nint)obj11 != 1)
						{
							goto IL_03ac;
						}
						if (logEntry3.IsError)
						{
							flag5 = false;
						}
						else
						{
							bool isWarning = logEntry3.IsWarning;
							flag5 = (byte)((isWarning ? 1u : 0u) ^ 1u) != 0;
						}
					}
					else
					{
						flag5 = logEntry3.IsWarning;
					}
				}
				else
				{
					flag5 = logEntry3.IsError;
				}
				bool flag6 = (flag5 ? 1 : 0) < (false ? 1 : 0);
				if (flag5)
				{
					goto IL_03ac;
				}
				goto IL_0550;
				IL_0550:
				obj8--;
				obj12 = !flag6;
				obj9 = obj4;
				num4 = num3;
				continue;
				IL_03ac:
				LogRowView row = GetRow(num3);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				object obj13 = obj14 - (object)picked;
				flag6 = (nint)obj13 < 0;
				bool isSelected = obj13 == null;
				row.Show(entry, isSelected);
				num3++;
				obj4 = 0;
				goto IL_0550;
			}
			while (obj12 != null);
		}
		List<LogRowView> list3 = spawnedRows;
		Component component = default;
		for (int num5 = num4; num5 < list3._size; num5 = num4)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			_ = 0;
			GameObject gameObject = component.gameObject;
			gameObject.SetActive(value: false);
			list3 = spawnedRows;
			num4++;
		}
		if (obj7 != null)
		{
			Action<LogEntry> onEntryPicked = this.m_OnEntryPicked;
			if (this.m_OnEntryPicked != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v650 @ rcx_v24 (System.Action`1<GameScripts.BugReports.LogEntry>)+18] (should have been resolved before IL gen)");
			}
		}
		return;
		IL_01ae:
		obj7 = 0;
		goto IL_0530;
	}

	private bool TryPickNewestUnseenError()
	{
		//IL_01ab: Expected I4, but got Obj
		//IL_0079: Expected Obj, but got I4
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_0164: Expected Obj, but got I4
		if (LogRecorder.HasUnseenErrors)
		{
			LogRecorder.MarkErrorsSeen();
			List<LogEntry> list = entries;
			bool flag = (nint)entries < 0;
			if (entries != null)
			{
				object obj = list._size - 1;
				if (flag)
				{
					goto IL_0116;
				}
				LogEntry logEntry = default;
				LogEntry logEntry2 = default;
				while (entries != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (logEntry == null)
					{
						break;
					}
					bool isError = logEntry.IsError;
					if (!isError)
					{
						obj--;
						if ((isError ? 1 : 0) >= (false ? 1 : 0))
						{
							continue;
						}
						goto IL_0116;
					}
					if (entries == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					picked = logEntry2;
					object obj2 = filter - 2;
					if ((nint)obj2 <= 1)
					{
						filter = LogFilter.All;
						ShowFilterTabs();
					}
					return true;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		goto IL_0116;
		IL_0116:
		return false;
	}

	private bool IsShown(LogEntry entry)
	{
		//IL_0010: Expected Obj, but got I4
		//IL_0132: Expected I4, but got Obj
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		object obj = filter - 1;
		object obj2 = default;
		if (obj2 == null)
		{
			object obj3 = obj - 1;
			if (obj2 == null)
			{
				if ((nint)obj3 != 1)
				{
					return true;
				}
				if (entry != null)
				{
					if (entry.IsError)
					{
						return false;
					}
					bool isWarning = entry.IsWarning;
					return (byte)((isWarning ? 1u : 0u) ^ 1u) != 0;
				}
			}
			else if (entry != null)
			{
				return entry.IsWarning;
			}
		}
		else if (entry != null)
		{
			return entry.IsError;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private LogRowView GetRow(int index)
	{
		//IL_0125: Expected I, but got Obj
		//IL_013b: Expected I, but got Obj
		//IL_014d: Expected I4, but got Obj
		//IL_0405: Expected Obj, but got I
		//IL_0405: Expected Obj, but got I4
		//IL_00e2: Expected I, but got Obj
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Expected Obj, but got Unknown
		//IL_01f3: Expected Obj, but got I
		//IL_0220: Expected I, but got Obj
		//IL_0232: Expected I4, but got Obj
		//IL_01d0: Expected Obj, but got I
		//IL_026e: Expected I4, but got Obj
		//IL_0290: Expected I, but got Obj
		//IL_0299: Expected I4, but got Obj
		//IL_033e: Expected I, but got Obj
		//IL_0347: Expected I4, but got Obj
		List<LogRowView> list = spawnedRows;
		bool flag = spawnedRows == null;
		IntPtr intPtr = default;
		InjectionMethod injectionMethod = (InjectionMethod)(nint)intPtr;
		int num = index;
		LogRowView logRowView = default;
		if (!flag)
		{
			if (index >= list._size)
			{
				logRowView = AssetsProvider.Instantiate(rowPrefab, rows);
				bool flag2 = (object)logRowView == null;
				injectionMethod = InjectionMethod.GameObjectHierarchy;
				num = index;
				if (!flag2)
				{
					BaseButton button = logRowView.button;
					bool flag3 = (object)logRowView.button == null;
					injectionMethod = InjectionMethod.GameObjectHierarchy;
					num = index;
					if (!flag3)
					{
						button.parentScrollRect = scrollRect;
						Action<LogRowView> action = Pick;
						Delegate obj = logRowView.OnClicked;
						Delegate obj2;
						nint num2;
						LogRowView original;
						nint num3;
						while (true)
						{
							obj2 = Delegate.Combine(obj, action);
							LogRowView onClicked;
							if ((object)obj2 == null)
							{
								num2 = (nint)action;
								onClicked = null;
							}
							else
							{
								LogRowView logRowView2 = AssetsProvider.Instantiate((LogRowView)(object)obj2, (Transform)(object)typeof(Action<LogRowView>), InjectionMethod.None);
								bool flag4 = (object)logRowView2 == null;
								num2 = (nint)typeof(Action<LogRowView>);
								onClicked = logRowView2;
								num3 = (nint)typeof(Action<LogRowView>);
								injectionMethod = InjectionMethod.None;
								num = (int)obj2;
								if (flag4)
								{
									return AssetsProvider.Instantiate((LogRowView)num, (Transform)num3, injectionMethod);
								}
							}
							bool flag5 = (object)obj == logRowView.OnClicked;
							Delegate obj3;
							if ((object)obj == logRowView.OnClicked)
							{
								logRowView.OnClicked = (Action<LogRowView>)(object)onClicked;
								obj3 = obj;
							}
							else
							{
								obj3 = logRowView.OnClicked;
							}
							original = (LogRowView)(logRowView + 160);
							if (flag5)
							{
								break;
							}
							LogRowView logRowView3 = AssetsProvider.Instantiate(original, (Transform)num2, InjectionMethod.None);
							obj = obj3;
						}
						LogRowView logRowView4 = AssetsProvider.Instantiate(original, (Transform)num2, InjectionMethod.None);
						List<System.__Canon> list2 = (List<System.__Canon>)(object)spawnedRows;
						bool flag6 = spawnedRows == null;
						num3 = (nint)typeof(Action<LogRowView>);
						injectionMethod = InjectionMethod.None;
						num = (int)obj2;
						if (!flag6)
						{
							int version = list2._version + 1;
							list2._version = version;
							injectionMethod = (InjectionMethod)list2._items;
							bool flag7 = list2._items == null;
							num3 = (nint)typeof(Action<LogRowView>);
							num = (int)obj2;
							if (!flag7)
							{
								int size = list2._size;
								int size2 = list2._size;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r8_v2 (GameScripts.Core.Services.InjectionMethod)+18]");
								if ((nint)size2 >= (nint)0)
								{
									((List<System.__Canon>)(object)spawnedRows).AddWithResize((System.__Canon)(object)logRowView);
								}
								else
								{
									int size3 = list2._size + 1;
									list2._size = size3;
									int size4 = list2._size;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ r8_v2 (GameScripts.Core.Services.InjectionMethod)+18]");
									bool flag8 = (nint)size4 >= (nint)0;
									num3 = (nint)typeof(Action<LogRowView>);
									num = (int)obj2;
									if (flag8)
									{
										throw new IndexOutOfRangeException();
									}
								}
								goto IL_0467;
							}
						}
					}
				}
			}
			else
			{
				bool flag9 = spawnedRows == null;
				injectionMethod = (InjectionMethod)(nint)intPtr;
				num = index;
				if (!flag9)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					goto IL_0467;
				}
			}
		}
		throw new NullReferenceException();
		IL_0467:
		return logRowView;
	}

	private void Pick(LogRowView row)
	{
		//IL_0022: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		picked = row.Entry__BackingField;
		List<LogRowView> list = spawnedRows;
		object obj = 0;
		object obj2 = 0;
		Component component = default;
		LogRowView logRowView = default;
		LogRowView logRowView2 = default;
		while ((nint)obj2 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			GameObject gameObject = component.gameObject;
			if (gameObject.activeSelf)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v14+98]");
				if (0 != (nint)picked)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					logRowView.HideSelected();
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					logRowView2.ShowSelected();
				}
			}
			list = spawnedRows;
			obj++;
			obj2 = obj;
		}
		Action<LogEntry> onEntryPicked = this.m_OnEntryPicked;
		if (this.m_OnEntryPicked != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v231 @ rcx_v5 (System.Action`1<GameScripts.BugReports.LogEntry>)+18] (should have been resolved before IL gen)");
		}
	}

	public LogListView()
	{
		//IL_003c: Expected I4, but got I8
		List<LogEntry> list = new List<LogEntry>();
		entries = list;
		spawnedRows = new List<LogRowView>();
		shownVersion = -1;
		base._002Ector();
	}
}
