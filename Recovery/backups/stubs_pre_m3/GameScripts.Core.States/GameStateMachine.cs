using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Core.States
{
	public class GameStateMachine : MonoBehaviour, IService, IInjectable
	{
		private readonly Dictionary<Type, IState> states;

		[CompilerGenerated]
		private Action<IState> m_OnStateChanged;

		[CompilerGenerated]
		private Action<IState> m_OnStateExit;

		public IState CurrentState { get; private set; }

		public IState PreviousState { get; private set; }

		public event Action<IState> OnStateChanged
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

		public event Action<IState> OnStateExit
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

		public void Initialize()
		{
		}

		public T GetState<T>() where T : IState
		{
			return default;
		}

		private void AddState<T>() where T : class, IState, new()
		{
		}

		public void Enter<T>() where T : class, IState
		{
		}
	}
}
