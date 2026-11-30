using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.UI.Common;
using GameScripts.UI.Windows;
using GameScripts.UI.Windows.MainMenu;
using UnityEngine;

namespace GameScripts.Services.UIService
{
	public class UIService : IUIService, IService, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CGetUIElement_003Ed__15<T> : IAsyncStateMachine where T : Component
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

			public UIService _003C_003E4__this;

			public UIElementId id;

			private UniTask<Component>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UIService _003C_003E4__this;

			public Action onComplete;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CPrewarmUIElements_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UIService _003C_003E4__this;

			private UniTask.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSpawnUIElement_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<Component> _003C_003Et__builder;

			public UIService _003C_003E4__this;

			public UIElementId id;

			private UIElementConfig _003Cconfig_003E5__2;

			private UniTask<GameObject>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSpawnUIRoot_003Ed__18 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UIService _003C_003E4__this;

			private UniTask<GameScripts.UI.Common.UI>.Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly Dictionary<UIElementId, Component> spawnedUIElements;

		private readonly Dictionary<UIElementId, UniTaskCompletionSource<Component>> spawningTasks;

		private UIConfig uiConfig;

		private IAssetsProvider assetsProvider;

		public GameScripts.UI.Common.UI UI => null;

		public HUD HUD => null;

		public MainMenu MainMenu => null;

		[Inject]
		private void Construct(IAssetsProvider assetsProvider, IConfigsProvider configsProvider)
		{
		}

		[AsyncStateMachine(typeof(_003CInitialize_003Ed__11))]
		public UniTask Initialize(Action onComplete = null)
		{
			return default;
		}

		public bool IsUIElementSpawned(UIElementId id)
		{
			return false;
		}

		private bool TryGetAliveUIElement(UIElementId id, out Component element)
		{
			element = null;
			return false;
		}

		public void DestroyUIElement(UIElementId id)
		{
		}

		[AsyncStateMachine(typeof(_003CGetUIElement_003Ed__15<>))]
		public UniTask<T> GetUIElement<T>(UIElementId id) where T : Component
		{
			return default;
		}

		public T GetUIElement<T>(UIElementId id, Action<T> onComplete) where T : Component
		{
			return null;
		}

		public T GetUIElementSync<T>(UIElementId id) where T : Component
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSpawnUIRoot_003Ed__18))]
		private UniTask SpawnUIRoot()
		{
			return default;
		}

		[AsyncStateMachine(typeof(_003CSpawnUIElement_003Ed__19))]
		private UniTask<Component> SpawnUIElement(UIElementId id)
		{
			return default;
		}

		private Component SetupUIElement(UIElementId id, UIElementConfig config, Component clone)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CPrewarmUIElements_003Ed__21))]
		private UniTask PrewarmUIElements()
		{
			return default;
		}

		private void Clear()
		{
		}
	}
}
