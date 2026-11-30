using System;
using Cpp2ILInjected;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Core.States;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.Services.SaveGameService;

public class SaveGameService : MonoBehaviour, IService, IInjectable
{
	private const string FullGameSaveFile = "SaveFile.es3";

	private const string DemoSaveFile = "DemoSaveFile.es3";

	private ServicesProvider servicesProvider;

	private IPlayerProgressService playerProgressService;

	private GameStateMachine gameStateMachine;

	private SaveConfig config;

	private float timeUntilAutosave;

	private string saveFile;

	private Action m_OnSave;

	public event Action OnSave
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSave;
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
				bool flag3 = (object)obj == this.m_OnSave;
				Delegate obj4;
				if ((object)obj == this.m_OnSave)
				{
					this.m_OnSave = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSave;
				}
				object obj5 = this + 80;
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
			Delegate obj = this.m_OnSave;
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
				bool flag3 = (object)obj == this.m_OnSave;
				Delegate obj4;
				if ((object)obj == this.m_OnSave)
				{
					this.m_OnSave = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSave;
				}
				object obj5 = this + 80;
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

	public static string GetSaveFile(bool isDemo)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839297AD]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		bool flag = !isDemo;
		string result = "SaveFile.es3";
		if (!flag)
		{
			result = "DemoSaveFile.es3";
		}
		return result;
	}

	private void Construct(GameStateMachine gameStateMachine, ServicesProvider servicesProvider, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
	{
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_0217: Expected Obj, but got I
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		//IL_018c: Expected Obj, but got I
		//IL_012c: Expected Obj, but got I
		//IL_0135: Expected Obj, but got I4
		//IL_026f: Expected Obj, but got I
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		this.gameStateMachine = gameStateMachine;
		this.servicesProvider = servicesProvider;
		this.playerProgressService = playerProgressService;
		nint num = 0;
		object obj2 = default;
		object obj = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r10_v2+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r10_v2+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v132 @ r8_v13+v135 @ rax_v44*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ r10_v2+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v132 @ r8_v13+8+v190 @ rdx_v25*8]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ rbp_v3 (Il2CppMethodInfo)+50]");
		object obj8 = num2 + 0;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + obj;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v191 @ rax_v7+8]");
		SaveConfig saveConfig = ((IConfigsProvider)0).GetConfig<SaveConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v206 @ rax_v8 (GameScripts.Services.SaveGameService.SaveConfig)+8] (should have been resolved before IL gen)");
		SaveConfig saveConfig2 = default;
		config = saveConfig2;
		SaveConfig saveConfig3 = config;
		timeUntilAutosave = saveConfig3.AutosaveInterval__BackingField;
		nint num3 = 0;
		object obj12 = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r9_v3+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_016c;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r9_v3+90]");
		object obj13 = 0;
		object obj14 = 0;
		while (true)
		{
			object obj15 = obj14 + obj14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ r8_v10+v275 @ rax_v33*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj14++;
			object obj16 = obj14;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ r9_v3+126]");
			if ((nint)obj16 < 0)
			{
				continue;
			}
			goto IL_016c;
		}
		object obj17 = obj14 + obj14;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ r8_v10+8+v329 @ rdx_v22*8]");
		nint num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v98 @ rbp_v4 (Il2CppMethodInfo)+50]");
		object obj18 = num4 + 0;
		object obj19 = obj18 + 19;
		object obj20 = obj19 << 4;
		object obj21 = obj20 + obj12;
		goto IL_017b;
		IL_017b:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v330 @ rax_v13+8]");
		GameConfig gameConfig = ((IConfigsProvider)0).GetConfig<GameConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v345 @ rax_v14 (GameScripts.Configs.GameConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839297AD]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		object obj22 = default;
		if (obj22 != null)
		{
			saveFile = "DemoSaveFile.es3";
			return;
		}
		saveFile = "SaveFile.es3";
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839297AF]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (!ES3.FileExists("SaveFile.es3") && ES3.FileExists("DemoSaveFile.es3"))
		{
			ES3.CopyFile("DemoSaveFile.es3", "SaveFile.es3");
		}
		return;
		IL_016c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_017b;
	}

	private static void TakeOverDemoSaveIfNoSaveYet()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [1839297AF]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		if (!ES3.FileExists("SaveFile.es3") && ES3.FileExists("DemoSaveFile.es3"))
		{
			ES3.CopyFile("DemoSaveFile.es3", "SaveFile.es3");
		}
	}

	public void Save(string key, object value)
	{
		ES3.Save(key, value, saveFile);
	}

	public T Load<T>(string key, T defaultValue)
	{
		return ES3.Load(key, saveFile, defaultValue);
	}

	public void Save(string key, object value, string file)
	{
		ES3.Save(key, value, file);
	}

	public T Load<T>(string key, T defaultValue, string file)
	{
		//IL_0047: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ stack_28+38]");
		if ((nint)0 == 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ stack_28+38]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180882A90");
		T result = default;
		return result;
	}

	public bool FileExists(string file)
	{
		return ES3.FileExists(file);
	}

	public void Delete(string key)
	{
		ES3.DeleteKey(key, saveFile);
	}

	public void SavePlayerProgress()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	public void ClearAllSaves()
	{
		ES3.DeleteFile(saveFile);
		PlayerPrefs.DeleteAll();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Debug.LogError("Saves are deleted!");
	}

	private void Update()
	{
		//IL_001d: Invalid comparison between I4 and F4
		//IL_0061: Invalid comparison between F4 and I4
		SaveConfig saveConfig = config;
		if (0f < saveConfig.AutosaveInterval__BackingField)
		{
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			if (!((timeUntilAutosave -= unscaledDeltaTime) > 0f))
			{
				SaveAll();
			}
		}
	}

	private void CountDownToAutosave()
	{
		//IL_001d: Invalid comparison between I4 and F4
		//IL_0061: Invalid comparison between F4 and I4
		SaveConfig saveConfig = config;
		if (0f < saveConfig.AutosaveInterval__BackingField)
		{
			float unscaledDeltaTime = Time.unscaledDeltaTime;
			if (!((timeUntilAutosave -= unscaledDeltaTime) > 0f))
			{
				SaveAll();
			}
		}
	}

	private void OnApplicationFocus(bool focus)
	{
		if (!focus)
		{
			SaveAll();
		}
	}

	private void OnApplicationQuit()
	{
		SaveAll();
	}

	public void SaveAll()
	{
		//IL_0060: Expected I, but got Obj
		//IL_0068: Expected I, but got Obj
		//IL_0078: Expected Obj, but got I
		//IL_00b4: Expected Obj, but got I
		SaveConfig saveConfig = config;
		timeUntilAutosave = saveConfig.AutosaveInterval__BackingField;
		GameStateMachine gameStateMachine = this.gameStateMachine;
		IState state = gameStateMachine.CurrentState__BackingField;
		if (gameStateMachine.CurrentState__BackingField != null)
		{
			nint num = (nint)typeof(InitializationState);
			nint num2 = (nint)state;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rdx_v6 (Il2CppClass<GameScripts.Core.States.InitializationState>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
			nint num3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rdx_v6 (Il2CppClass<GameScripts.Core.States.InitializationState>)+128]");
			if (num3 >= 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r8_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ rax_v13+FFFFFFF8+v94 @ rax_v12*8]");
				if (0 == (nint)typeof(InitializationState))
				{
					return;
				}
			}
		}
		Action onSave = this.m_OnSave;
		if (this.m_OnSave != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v132.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		servicesProvider.SaveAllServicesData();
	}
}
