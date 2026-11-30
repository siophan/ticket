using System;
using System.Runtime.CompilerServices;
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
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static string GetSaveFile(bool isDemo)
		{
			return null;
		}

		[Inject]
		private void Construct(GameStateMachine gameStateMachine, ServicesProvider servicesProvider, IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
		{
		}

		private static void TakeOverDemoSaveIfNoSaveYet()
		{
		}

		public void Save(string key, object value)
		{
		}

		public T Load<T>(string key, T defaultValue)
		{
			return default;
		}

		public void Save(string key, object value, string file)
		{
		}

		public T Load<T>(string key, T defaultValue, string file)
		{
			return default;
		}

		public bool FileExists(string file)
		{
			return false;
		}

		public void Delete(string key)
		{
		}

		public void SavePlayerProgress()
		{
		}

		[ContextMenu("Clear All Saves")]
		public void ClearAllSaves()
		{
		}

		private void Update()
		{
		}

		private void CountDownToAutosave()
		{
		}

		private void OnApplicationFocus(bool focus)
		{
		}

		private void OnApplicationQuit()
		{
		}

		public void SaveAll()
		{
		}
	}
}
