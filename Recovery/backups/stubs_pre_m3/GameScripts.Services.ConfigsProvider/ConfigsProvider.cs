using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using UnityEngine;

namespace GameScripts.Services.ConfigsProvider
{
	public class ConfigsProvider : IConfigsProvider, IService, IInjectable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadConfigs_003Ed__4 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ConfigsProvider _003C_003E4__this;

			private UniTask<List<ScriptableObject>>.Awaiter _003C_003Eu__1;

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

		private IAssetsProvider assetsProvider;

		private Dictionary<Type, ScriptableObject> configs;

		[Inject]
		private void Construct(IAssetsProvider assetsProvider)
		{
		}

		public void LoadConfigs(Action onComplete)
		{
		}

		[AsyncStateMachine(typeof(_003CLoadConfigs_003Ed__4))]
		public Task LoadConfigs()
		{
			return null;
		}

		public void LoadConfigsNow()
		{
		}

		public TConfig GetConfig<TConfig>() where TConfig : ScriptableObject
		{
			return null;
		}

		public ScriptableObject GetConfig(Type configType)
		{
			return null;
		}
	}
}
