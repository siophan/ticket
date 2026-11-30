using System;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.UI.Common;
using GameScripts.UI.Windows;
using GameScripts.UI.Windows.MainMenu;
using UnityEngine;

namespace GameScripts.Services.UIService
{
	public interface IUIService : IService, IInjectable
	{
		GameScripts.UI.Common.UI UI { get; }

		HUD HUD { get; }

		MainMenu MainMenu { get; }

		UniTask Initialize(Action onComplete = null);

		bool IsUIElementSpawned(UIElementId id);

		UniTask<T> GetUIElement<T>(UIElementId id) where T : Component;

		T GetUIElement<T>(UIElementId id, Action<T> onComplete) where T : Component;

		T GetUIElementSync<T>(UIElementId id) where T : Component;

		void DestroyUIElement(UIElementId id);
	}
}
