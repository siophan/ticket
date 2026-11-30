using System;
using System.Runtime.CompilerServices;
using GameScripts.Configs;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Core.States;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using UnityEngine;

namespace GameScripts.Services.SaveGameService
{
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

		[CompilerGenerated]
		private Action m_OnSave;

		public event Action OnSave
		{
			[CompilerGenerated]
			add
			{
				m_OnSave = (Action)Delegate.Combine(m_OnSave, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnSave = (Action)Delegate.Remove(m_OnSave, value);
			}
		}

		// [recovered]
		public static string GetSaveFile(bool isDemo)
		{
			return isDemo ? DemoSaveFile : FullGameSaveFile;
		}

		// [recovered] the full game adopts the demo save when it has none of its own.
		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ServicesProvider servicesProvider, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
			this.gameStateMachine = gameStateMachine;
			this.servicesProvider = servicesProvider;
			this.playerProgressService = playerProgressService;
			config = configsProvider.GetConfig<SaveConfig>();
			timeUntilAutosave = config.AutosaveInterval;
			if (configsProvider.GetConfig<GameConfig>().IsDemo)
			{
				saveFile = DemoSaveFile;
				return;
			}
			saveFile = FullGameSaveFile;
			TakeOverDemoSaveIfNoSaveYet();
		}

		// [recovered]
		private static void TakeOverDemoSaveIfNoSaveYet()
		{
			if (!ES3.FileExists(FullGameSaveFile) && ES3.FileExists(DemoSaveFile))
			{
				ES3.CopyFile(DemoSaveFile, FullGameSaveFile);
			}
		}

		// [recovered]
		public void Save(string key, object value)
		{
			ES3.Save(key, value, saveFile);
		}

		// [recovered]
		public T Load<T>(string key, T defaultValue)
		{
			return ES3.Load(key, saveFile, defaultValue);
		}

		// [recovered]
		public void Save(string key, object value, string file)
		{
			ES3.Save(key, value, file);
		}

		// [recovered]
		public T Load<T>(string key, T defaultValue, string file)
		{
			return ES3.Load(key, file, defaultValue);
		}

		// [recovered]
		public bool FileExists(string file)
		{
			return ES3.FileExists(file);
		}

		// [recovered]
		public void Delete(string key)
		{
			ES3.DeleteKey(key, saveFile);
		}

		// [recovered]
		public void SavePlayerProgress()
		{
			playerProgressService.Save();
		}

		// [recovered]
		[ContextMenu("Clear All Saves")]
		public void ClearAllSaves()
		{
			ES3.DeleteFile(saveFile);
			PlayerPrefs.DeleteAll();
			playerProgressService.Clear();
			Debug.LogError("Saves are deleted!");
		}

		// [recovered]
		private void Update()
		{
			CountDownToAutosave();
		}

		// [recovered] unscaled countdown; an interval <= 0 disables autosave.
		private void CountDownToAutosave()
		{
			if (!(config.AutosaveInterval <= 0f))
			{
				timeUntilAutosave -= Time.unscaledDeltaTime;
				if (!(timeUntilAutosave > 0f))
				{
					SaveAll();
				}
			}
		}

		// [recovered]
		private void OnApplicationFocus(bool focus)
		{
			if (!focus)
			{
				SaveAll();
			}
		}

		// [recovered]
		private void OnApplicationQuit()
		{
			SaveAll();
		}

		// [recovered] nothing is saved while still initializing.
		public void SaveAll()
		{
			timeUntilAutosave = config.AutosaveInterval;
			if (!(gameStateMachine.CurrentState is InitializationState))
			{
				m_OnSave?.Invoke();
				servicesProvider.SaveAllServicesData();
			}
		}
	}
}
