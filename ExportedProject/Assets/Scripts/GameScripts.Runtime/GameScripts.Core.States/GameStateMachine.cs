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
		private readonly Dictionary<Type, IState> states = new Dictionary<Type, IState>();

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
				m_OnStateChanged = (Action<IState>)Delegate.Combine(m_OnStateChanged, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnStateChanged = (Action<IState>)Delegate.Remove(m_OnStateChanged, value);
			}
		}

		public event Action<IState> OnStateExit
		{
			[CompilerGenerated]
			add
			{
				m_OnStateExit = (Action<IState>)Delegate.Combine(m_OnStateExit, value);
			}
			[CompilerGenerated]
			remove
			{
				m_OnStateExit = (Action<IState>)Delegate.Remove(m_OnStateExit, value);
			}
		}

		// [recovered] LevelFinishedState is not registered (it is never entered directly).
		public void Initialize()
		{
			AddState<BootstrapState>();
			AddState<InitializationState>();
			AddState<MainMenuState>();
			AddState<LevelLoadingState>();
			AddState<LevelPreparationState>();
			AddState<LevelLoopState>();
			AddState<LevelCompletedState>();
			AddState<LevelFailedState>();
			AddState<MainMenuLoadingState>();
		}

		// [recovered]
		public T GetState<T>() where T : IState
		{
			return (T)states[typeof(T)];
		}

		// [recovered]
		private void AddState<T>() where T : class, IState, new()
		{
			T state = Activator.CreateInstance<T>();
			states.TryAdd(typeof(T), state);
			ServicesInjector.Inject(state, InjectionMethod.ClassHierarchy);
		}

		// [recovered]
		public void Enter<T>() where T : class, IState
		{
			CurrentState?.Exit();
			m_OnStateExit?.Invoke(CurrentState);
			PreviousState = CurrentState;
			CurrentState = states[typeof(T)];
			CurrentState.Enter();
			if (PreviousState != CurrentState)
			{
				m_OnStateChanged?.Invoke(CurrentState);
			}
		}
	}
}
