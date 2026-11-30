using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SaveGameService;
using UnityEngine;

namespace GameScripts.Services.SettingsService;

public class SettingsService : ISettingsService, IService, IInjectable, ISaveable
{
	private const string ComputerSettingsFile = "ComputerSettings.es3";

	private const string ComputerSettingsKey = "settings";

	private IPlayerProgressService playerProgressService;

	private GameScripts.Services.SaveGameService.SaveGameService saveGameService;

	private SettingsConfig config;

	private SettingsData computerSettings;

	private Action<SettingId> m_OnSettingChanged;

	private Action m_OnKeyBindingsChanged;

	public string KeyBindings
	{
		get
		{
			//IL_003c: Expected Obj, but got I
			//IL_006e: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+40]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+40]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v5+18]");
						return (string)0;
					}
				}
			}
			return (string)(object)new NullReferenceException();
		}
	}

	private SettingsData PlayerSettings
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
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+40]");
					return (SettingsData)0;
				}
			}
			return (SettingsData)(object)new NullReferenceException();
		}
	}

	private static bool CanSwitchHdrOutput
	{
		get
		{
			//IL_005d: Expected Obj, but got I4
			//IL_0077: Expected Obj, but got I4
			//IL_0019: Expected I, but got Obj
			//IL_009a: Expected Obj, but got I
			//IL_0046: Expected I4, but got Obj
			//IL_002f: Expected Obj, but got I
			HDRDisplaySupportFlags hdrDisplaySupportFlags = SystemInfo.hdrDisplaySupportFlags;
			object obj = hdrDisplaySupportFlags & HDRDisplaySupportFlags.RuntimeSwitchable;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				return false;
			}
			nint num = (nint)typeof(HDROutputSettings);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v6 (Il2CppClass<UnityEngine.HDROutputSettings>)+98]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v7+8]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rax_v7+8]");
				return ((HDROutputSettings)0).available;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public event Action<SettingId> OnSettingChanged
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSettingChanged;
			Action<SettingId> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<SettingId> onSettingChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSettingChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<SettingId>);
					onSettingChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSettingChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnSettingChanged)
				{
					this.m_OnSettingChanged = onSettingChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSettingChanged;
				}
				object obj4 = this + 48;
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
			Delegate obj = this.m_OnSettingChanged;
			Action<SettingId> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<SettingId> onSettingChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onSettingChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<SettingId>);
					onSettingChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnSettingChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnSettingChanged)
				{
					this.m_OnSettingChanged = onSettingChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnSettingChanged;
				}
				object obj4 = this + 48;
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

	public event Action OnKeyBindingsChanged
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnKeyBindingsChanged;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnKeyBindingsChanged;
				Delegate obj4;
				if ((object)obj == this.m_OnKeyBindingsChanged)
				{
					this.m_OnKeyBindingsChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnKeyBindingsChanged;
				}
				object obj5 = this + 56;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnKeyBindingsChanged;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnKeyBindingsChanged;
				Delegate obj4;
				if ((object)obj == this.m_OnKeyBindingsChanged)
				{
					this.m_OnKeyBindingsChanged = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnKeyBindingsChanged;
				}
				object obj5 = this + 56;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, GameScripts.Services.SaveGameService.SaveGameService saveGameService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.playerProgressService = playerProgressService;
		this.saveGameService = saveGameService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+v71 @ rax_v13*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v5+8+v127 @ rdx_v10*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rdi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ rax_v5+8]");
		SettingsConfig settingsConfig = ((IConfigsProvider)0).GetConfig<SettingsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v144 @ rax_v6 (GameScripts.Services.SettingsService.SettingsConfig)+8] (should have been resolved before IL gen)");
		SettingsConfig settingsConfig2 = default;
		config = settingsConfig2;
	}

	public void Load()
	{
		bool flag = saveGameService.FileExists("ComputerSettings.es3");
		SettingsData settingsData = new SettingsData();
		List<SettingValue> list = new List<SettingValue>();
		settingsData.Values__BackingField = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A14D70");
		SettingsData settingsData2 = default;
		computerSettings = settingsData2;
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 112 Invalid \"Jump target not found in method: 0x180682BB0\"");
		throw new NullReferenceException();
	}

	public void Save()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392979C]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("settings", computerSettings, "ComputerSettings.es3");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	void ISaveable.Save()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392979C]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("settings", computerSettings, "ComputerSettings.es3");
	}

	public float GetValue(SettingId id)
	{
		//IL_0029: Expected Obj, but got I4
		//IL_0032: Expected Obj, but got I4
		//IL_00b6: Expected F4, but got I
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_0171: Expected F4, but got I4
		//IL_013a: Expected F4, but got I4
		SettingsData settings = GetSettings(id);
		List<SettingValue> list = settings.Values__BackingField;
		object obj = 0;
		object obj2 = 0;
		while ((nint)obj2 < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			list = settings.Values__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v136 @ rax_v10+10]");
			if ((nint)0 != (nint)id)
			{
				obj++;
				obj2 = obj;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ rax_v11+14]");
			return 0f;
		}
		SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
		if (settingConfig.Kind__BackingField == SettingsConfig.SettingConfig.Kinds.Toggle)
		{
			if ((settingConfig.defaultOn ? SettingsConfig.SettingConfig.Kinds.Slider : SettingsConfig.SettingConfig.Kinds.Toggle) != settingConfig.Kind__BackingField)
			{
				return 1f;
			}
			return 0f;
		}
		if (settingConfig.Kind__BackingField == SettingsConfig.SettingConfig.Kinds.Choice)
		{
			return settingConfig.defaultChoice;
		}
		return settingConfig.defaultValue;
	}

	public bool IsSet(SettingId id)
	{
		//IL_0186: Expected I4, but got Obj
		//IL_0055: Expected Obj, but got I4
		//IL_005e: Expected Obj, but got I4
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Obj, but got Unknown
		SettingsData settings = GetSettings(id);
		if (settings != null)
		{
			List<SettingValue> list = settings.Values__BackingField;
			bool flag = settings.Values__BackingField == null;
			object obj = 0;
			object obj2 = 0;
			if (!flag)
			{
				object obj3 = default;
				object obj4 = default;
				while (true)
				{
					if ((nint)obj2 < list._size)
					{
						if (settings.Values__BackingField == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj3 == null)
						{
							break;
						}
						list = settings.Values__BackingField;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ rax_v7+10]");
						if ((nint)0 != (nint)id)
						{
							obj++;
							if (settings.Values__BackingField == null)
							{
								break;
							}
							obj2 = obj;
							continue;
						}
						if (settings.Values__BackingField == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj4 == null)
						{
							break;
						}
						return true;
					}
					return false;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public bool IsOn(SettingId id)
	{
		float value = GetValue(id);
		bool flag = value < 0.5f;
		return !flag;
	}

	public int GetChoice(SettingId id)
	{
		float value = GetValue(id);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
		int result = default;
		return result;
	}

	public float GetChoiceValue(SettingId id)
	{
		//IL_008b: Invalid comparison between F4 and I4
		//IL_00ac: Invalid comparison between F4 and I4
		if ((object)config != null)
		{
			SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
			float value = GetValue(id);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
			if (settingConfig != null)
			{
				float[] array = settingConfig.ChoiceValues__BackingField;
				if (settingConfig.ChoiceValues__BackingField != null)
				{
					float num = default;
					if (num < (float)array.Length)
					{
						if (num < (float)array.Length)
						{
							return array[num];
						}
						throw new IndexOutOfRangeException();
					}
					return num;
				}
			}
		}
		throw new NullReferenceException();
	}

	public bool HasChoiceSettingsChanged(SettingId id)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0067: Expected Obj, but got I4
		//IL_0070: Expected Obj, but got I4
		//IL_022d: Expected I4, but got Obj
		//IL_014a: Expected F4, but got I
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_023b: Expected I, but got Obj
		//IL_025b: Expected Obj, but got I
		//IL_026b: Invalid comparison between F4 and I
		//IL_02ad: Invalid comparison between F4 and Obj
		//IL_01d5: Expected F4, but got I
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Obj, but got Unknown
		SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
		float value = GetValue(id);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
		int choice = default;
		SettingValue[] choiceSettings = settingConfig.GetChoiceSettings(choice);
		object obj = choiceSettings + 32;
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			if ((nint)obj2 < choiceSettings.Length)
			{
				if ((nint)obj3 >= choiceSettings.Length)
				{
					break;
				}
				object obj4 = obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rdx_v9+10]");
				float value2 = GetValue(SettingId.None);
				if ((nint)obj3 >= choiceSettings.Length)
				{
					break;
				}
				object obj5 = obj;
				SettingsConfig settingsConfig = config;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ rax_v13+10]");
				SettingsConfig.SettingConfig settingConfig2 = settingsConfig.GetConfig(SettingId.None);
				if ((nint)obj3 >= choiceSettings.Length)
				{
					break;
				}
				object obj6 = obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rcx_v12+14]");
				float num = settingConfig2.Constrain(0f);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj7 = num & 0;
				float num2 = num - value2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj8 = value2 & 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj9 = num2 & 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7))
				{
					obj8 = obj7;
				}
				nint num3 = (nint)typeof(Mathf);
				float num4 = (float)obj8 * 1E-06f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v381 @ rax_v16 (Il2CppClass<UnityEngine.Mathf>)+98]");
				object obj10 = 0;
				float num5 = num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v307 @ rcx_v14+4]");
				if (!(num5 > 0f))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v307 @ rcx_v14+4]");
					num4 = 0f;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9))
				{
					obj3++;
					obj += 8;
					obj2 = obj3;
					continue;
				}
				return true;
			}
			return false;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	public bool IsAvailable(SettingId id)
	{
		//IL_01a5: Expected I4, but got Obj
		//IL_01db: Expected Obj, but got I4
		//IL_0113: Expected I, but got Obj
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_0242: Expected Obj, but got I
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected Obj, but got Unknown
		//IL_0277: Invalid comparison between F4 and I
		//IL_006a: Expected I, but got Obj
		//IL_029b: Invalid comparison between F4 and Obj
		//IL_02b9: Invalid comparison between F4 and I4
		//IL_0192: Expected F4, but got I
		//IL_020d: Expected Obj, but got I
		//IL_0080: Expected Obj, but got I
		SettingsConfig.SettingConfig settingConfig;
		if ((object)config != null)
		{
			settingConfig = config.GetConfig(id);
			if (settingConfig != null)
			{
				if (settingConfig.RequiresHdrDisplay__BackingField)
				{
					HDRDisplaySupportFlags hdrDisplaySupportFlags = SystemInfo.hdrDisplaySupportFlags;
					object obj = hdrDisplaySupportFlags & HDRDisplaySupportFlags.RuntimeSwitchable;
					if (obj != null)
					{
						nint num = (nint)typeof(HDROutputSettings);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v308 @ rax_v16 (Il2CppClass<UnityEngine.HDROutputSettings>)+98]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v17+8]");
						if ((nint)0 == 0)
						{
							goto IL_0197;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v17+8]");
						if (((HDROutputSettings)0).available)
						{
							goto IL_0098;
						}
					}
					return false;
				}
				goto IL_0098;
			}
		}
		goto IL_0197;
		IL_0098:
		SettingValue settingValue = settingConfig.UnavailableWhile__BackingField;
		if (settingConfig.UnavailableWhile__BackingField != null)
		{
			if (settingValue.Id__BackingField == SettingId.None)
			{
				return true;
			}
			float value = GetValue(settingValue.Id__BackingField);
			nint num2 = (nint)typeof(Mathf);
			float num3 = settingValue.Value__BackingField - value;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj3 = value & 0;
			float num4 = settingValue.Value__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj4 = num4 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4))
			{
				obj3 = obj4;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rax_v6 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj6 = num3 & 0;
			float num5 = (float)obj3 * 1E-06f;
			float num6 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ rcx_v6+4]");
			if (num6 < 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ rcx_v6+4]");
				num5 = 0f;
			}
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			float num7 = num5 - (float)obj6;
			bool flag2 = num7 == 0f;
			return flag | flag2;
		}
		goto IL_0197;
		IL_0197:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public SettingsConfig.SettingConfig GetConfig(SettingId id)
	{
		if ((object)config != null)
		{
			return config.GetConfig(id);
		}
		return (SettingsConfig.SettingConfig)(object)new NullReferenceException();
	}

	public void SetValue(SettingId id, float value)
	{
		//IL_0057: Expected Obj, but got I4
		//IL_0060: Expected Obj, but got I4
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_011d: Expected Obj, but got I
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_01fb: Expected I, but got Obj
		//IL_021b: Expected Obj, but got I
		//IL_022b: Expected F4, but got I
		//IL_023b: Invalid comparison between F4 and I
		//IL_0258: Invalid comparison between F4 and Obj
		//IL_016b: Expected F4, but got I
		SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
		float num = settingConfig.Constrain(value);
		SettingsData settings = GetSettings(id);
		List<SettingValue> list = settings.Values__BackingField;
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			bool flag = (nint)obj2 >= list._size;
			float num2 = num;
			float num3 = value;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				list = settings.Values__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rax_v13+10]");
				if ((nint)0 != (nint)id)
				{
					obj++;
					obj2 = obj;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				float num4 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v14+14]");
				float num5 = num4 - 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj3 = num & 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v14+14]");
				nint num6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj4 = num6 & 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
				object obj5 = num5 & 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
				{
					obj4 = obj3;
				}
				nint num7 = (nint)typeof(Mathf);
				num3 = (float)obj4 * 1E-06f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ rax_v15 (Il2CppClass<UnityEngine.Mathf>)+98]");
				object obj6 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ rcx_v15+4]");
				num2 = 0f;
				float num8 = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ rcx_v15+4]");
				if (!(num8 > 0f))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v265 @ rcx_v15+4]");
					num3 = 0f;
				}
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
				{
					break;
				}
			}
			settings.SetValue(id, num);
			Action<SettingId> onSettingChanged = this.m_OnSettingChanged;
			if (this.m_OnSettingChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v292 @ rcx_v11 (System.Action`1<GameScripts.Services.SettingsService.SettingId>)+18] (should have been resolved before IL gen)");
			}
			break;
		}
	}

	public void SelectChoice(SettingId id, int choice)
	{
		//IL_000e: Expected F4, but got I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0075: Expected Obj, but got I4
		//IL_007e: Expected Obj, but got I4
		//IL_00ae: Expected F4, but got I
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		SetValue(id, choice);
		SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
		float value = GetValue(id);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804E3920");
		int choice2 = default;
		SettingValue[] choiceSettings = settingConfig.GetChoiceSettings(choice2);
		object obj = choiceSettings + 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < choiceSettings.Length)
		{
			object obj4 = obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rdx_v7+10]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v60 @ rdx_v7+14]");
			SetValue((SettingId)num, 0f);
			obj3++;
			obj += 8;
			obj2 = obj3;
		}
	}

	public void TurnOn(SettingId id)
	{
		SetValue(id, 1f);
	}

	public void TurnOff(SettingId id)
	{
		SetValue(id, 0f);
	}

	public void ResetToDefault(SettingId id)
	{
		//IL_00b6: Expected F4, but got I4
		//IL_007f: Expected F4, but got I4
		SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
		float value;
		if (settingConfig.Kind__BackingField != SettingsConfig.SettingConfig.Kinds.Toggle)
		{
			value = ((settingConfig.Kind__BackingField != SettingsConfig.SettingConfig.Kinds.Choice) ? settingConfig.defaultValue : ((float)settingConfig.defaultChoice));
		}
		else
		{
			value = (((settingConfig.defaultOn ? SettingsConfig.SettingConfig.Kinds.Slider : SettingsConfig.SettingConfig.Kinds.Toggle) == settingConfig.Kind__BackingField) ? 0f : 1f);
		}
		SetValue(id, value);
	}

	public void SetKeyBindings(string keyBindings)
	{
		//IL_0024: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4+40]");
		object obj = 0;
		Action onKeyBindingsChanged = this.m_OnKeyBindingsChanged;
		if (this.m_OnKeyBindingsChanged != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v111.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private SettingsData GetSettings(SettingId id)
	{
		//IL_0097: Expected Obj, but got I
		if ((object)config != null)
		{
			SettingsConfig.SettingConfig settingConfig = config.GetConfig(id);
			if (settingConfig != null)
			{
				if (settingConfig.IsPerComputer__BackingField)
				{
					return computerSettings;
				}
				if (playerProgressService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj = default;
					if (obj != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ rax_v6+40]");
						return (SettingsData)0;
					}
				}
			}
		}
		return (SettingsData)(object)new NullReferenceException();
	}

	private void SaveComputerSettings()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [18392979C]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		saveGameService.Save("settings", computerSettings, "ComputerSettings.es3");
	}

	private void MoveComputerSettingsOutOfPlayerSettings(bool isKeepingValues)
	{
		//IL_0024: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I
		//IL_006b: Expected Obj, but got I
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_01d1: Expected Obj, but got I4
		//IL_019b: Expected F4, but got I
		//IL_01a4: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ rax_v5+40]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rdi_v2+10]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rdi_v2+10]");
		bool flag = (nint)0 < (nint)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rdi_v3+18]");
		object obj3 = -1;
		if (flag)
		{
			return;
		}
		object obj5;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			SettingsConfig settingsConfig = config;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v7+10]");
			bool flag2 = settingsConfig.Contains(SettingId.None);
			bool flag3 = (flag2 ? 1 : 0) < (false ? 1 : 0);
			if (flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v10+10]");
				SettingsConfig.SettingConfig settingConfig = GetConfig(SettingId.None);
				flag3 = (settingConfig.IsPerComputer__BackingField ? 1 : 0) < (false ? 1 : 0);
				if (settingConfig.IsPerComputer__BackingField)
				{
					flag3 = (isKeepingValues ? 1 : 0) < (false ? 1 : 0);
					if (isKeepingValues)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						flag3 = (nint)computerSettings < 0;
						SettingsData settingsData = computerSettings;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rax_v14+10]");
						nint num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v15+14]");
						settingsData.SetValue((SettingId)num, 0f);
						object obj4 = 0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
				}
			}
			obj3--;
			obj5 = !flag3;
		}
		while (obj5 != null);
	}
}
