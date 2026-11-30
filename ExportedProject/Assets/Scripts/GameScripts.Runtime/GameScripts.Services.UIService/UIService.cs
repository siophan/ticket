using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.UI.Common;
using GameScripts.UI.Popups;
using GameScripts.UI.Windows;
using GameScripts.UI.Windows.MainMenu;
using UnityEngine;

namespace GameScripts.Services.UIService
{
	public class UIService : IUIService, IService, IInjectable
	{
		private readonly Dictionary<UIElementId, Component> spawnedUIElements = new Dictionary<UIElementId, Component>();

		private readonly Dictionary<UIElementId, UniTaskCompletionSource<Component>> spawningTasks = new Dictionary<UIElementId, UniTaskCompletionSource<Component>>();

		private UIConfig uiConfig;

		private IAssetsProvider assetsProvider;

		// [recovered]
		public GameScripts.UI.Common.UI UI => GetUIElementSync<GameScripts.UI.Common.UI>(UIElementId.UIRoot);

		// [recovered]
		public HUD HUD => GetUIElementSync<HUD>(UIElementId.HUD);

		// [recovered]
		public MainMenu MainMenu => GetUIElementSync<MainMenu>(UIElementId.MainMenu);

		// [recovered]
		[Inject]
		private void Construct(IAssetsProvider assetsProvider, IConfigsProvider configsProvider)
		{
			this.assetsProvider = assetsProvider;
			uiConfig = configsProvider.GetConfig<UIConfig>();
		}

		// [recovered] (Clear() is inlined in the original state machine)
		public async UniTask Initialize(Action onComplete = null)
		{
			Clear();
			await SpawnUIRoot();
			GetUIElementSync<GameScripts.UI.Common.UI>(UIElementId.UIRoot).Initialize();
			await PrewarmUIElements();
			onComplete?.Invoke();
		}

		// [recovered]
		public bool IsUIElementSpawned(UIElementId id)
		{
			if (spawnedUIElements.TryGetValue(id, out Component value))
			{
				if (value != null)
				{
					return true;
				}
				spawnedUIElements.Remove(id);
			}
			return false;
		}

		// [recovered]
		private bool TryGetAliveUIElement(UIElementId id, out Component element)
		{
			if (spawnedUIElements.TryGetValue(id, out element))
			{
				if (element != null)
				{
					return true;
				}
				spawnedUIElements.Remove(id);
				element = null;
			}
			return false;
		}

		// [recovered]
		public void DestroyUIElement(UIElementId id)
		{
			if (!spawnedUIElements.TryGetValue(id, out Component value))
			{
				return;
			}
			UIElementConfig config = uiConfig.GetConfig(id);
			assetsProvider.Release(config.Prefab);
			UnityEngine.Object.Destroy(value.gameObject);
			spawnedUIElements.Remove(id);
		}

		// [recovered]
		public async UniTask<T> GetUIElement<T>(UIElementId id) where T : Component
		{
			if (TryGetAliveUIElement(id, out Component element))
			{
				return (T)element;
			}
			if (!spawningTasks.TryGetValue(id, out UniTaskCompletionSource<Component> source))
			{
				source = new UniTaskCompletionSource<Component>();
				spawningTasks[id] = source;
				SpawnAndPublish(id, source).Forget();
			}
			Component result = await source.Task;
			return (T)result;
		}

		// [recovered:inferred] local function <GetUIElement>g__SpawnAndPublish|15_0; body garbled, try/catch + Remove reconstructed from the unresolved calls
		private async UniTaskVoid SpawnAndPublish(UIElementId id, UniTaskCompletionSource<Component> source)
		{
			try
			{
				Component component = await SpawnUIElement(id);
				spawningTasks.Remove(id);
				source.TrySetResult(component);
			}
			catch (Exception exception)
			{
				spawningTasks.Remove(id);
				source.TrySetException(exception);
			}
		}

		// [recovered]
		public T GetUIElement<T>(UIElementId id, Action<T> onComplete) where T : Component
		{
			if (!TryGetAliveUIElement(id, out Component element))
			{
				Await().Forget();
				return null;
			}
			T result = (T)element;
			onComplete?.Invoke(result);
			return result;

			async UniTaskVoid Await()
			{
				T awaited = await GetUIElement<T>(id);
				onComplete?.Invoke(awaited);
			}
		}

		// [recovered]
		public T GetUIElementSync<T>(UIElementId id) where T : Component
		{
			if (TryGetAliveUIElement(id, out Component element))
			{
				return (T)element;
			}
			return null;
		}

		// [recovered]
		private async UniTask SpawnUIRoot()
		{
			UIElementConfig config = uiConfig.UIRootConfig;
			GameScripts.UI.Common.UI ui = await assetsProvider.InstantiateAsync<GameScripts.UI.Common.UI>(config.Prefab);
			spawnedUIElements[UIElementId.UIRoot] = ui;
			UnityEngine.Object.DontDestroyOnLoad(ui.gameObject);
		}

		// [recovered] (SetupUIElement is inlined in the original state machine; error message for missing component inferred)
		private async UniTask<Component> SpawnUIElement(UIElementId id)
		{
			UIElementConfig config = uiConfig.GetConfig(id);
			Type scriptType = config.Script;
			if (scriptType == null)
			{
				throw new InvalidOperationException($"UI element {id} has no Script configured.");
			}
			GameObject clone = await assetsProvider.InstantiateAsync(config.Prefab);
			Component component = clone.GetComponent(scriptType);
			if (component == null)
			{
				throw new InvalidOperationException($"UI element {id} prefab has no {scriptType.Name} component.");
			}
			return SetupUIElement(id, config, component);
		}

		// [recovered]
		private Component SetupUIElement(UIElementId id, UIElementConfig config, Component clone)
		{
			spawnedUIElements[id] = clone;
			GameScripts.UI.Common.UI ui = GetUIElementSync<GameScripts.UI.Common.UI>(UIElementId.UIRoot);
			RectTransform parent = ui.GetParent(config.Parent);
			clone.transform.SetParent(parent, worldPositionStays: false);
			clone.transform.SetSiblingIndex(config.Order);
			if (clone is UIWindow window)
			{
				window.PauseTimeOnOpen = config.PauseTimeOnOpen;
			}
			else if (clone is UIPopup popup)
			{
				popup.PauseTimeOnOpen = config.PauseTimeOnOpen;
			}
			return clone;
		}

		// [recovered:inferred] the per-element call is unresolved; a shared-generic UniTask<Component> call, read as GetUIElement<Component>
		private async UniTask PrewarmUIElements()
		{
			List<UniTask> tasks = new List<UniTask>();
			foreach (UIElementConfig config in uiConfig.Configs.Values)
			{
				if (config.Prewarm)
				{
					tasks.Add(GetUIElement<Component>(config.Id).AsUniTask());
				}
			}
			await UniTask.WhenAll(tasks);
		}

		// [recovered:inferred] trailing unresolved call read as spawningTasks.Clear()
		private void Clear()
		{
			List<UIElementId> ids = new List<UIElementId>(spawnedUIElements.Keys);
			for (int i = ids.Count - 1; i >= 0; i--)
			{
				DestroyUIElement(ids[i]);
			}
			spawningTasks.Clear();
		}
	}
}
