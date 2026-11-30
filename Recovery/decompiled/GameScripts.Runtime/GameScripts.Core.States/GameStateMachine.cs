using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Core.States;

public class GameStateMachine : MonoBehaviour, IService, IInjectable
{
	private readonly Dictionary<Type, IState> states;

	private IState CurrentState__BackingField;

	private IState PreviousState__BackingField;

	private Action<IState> m_OnStateChanged;

	private Action<IState> m_OnStateExit;

	public IState CurrentState
	{
		get
		{
			return CurrentState__BackingField;
		}
		private set
		{
			CurrentState__BackingField = value;
		}
	}

	public IState PreviousState
	{
		get
		{
			return PreviousState__BackingField;
		}
		private set
		{
			PreviousState__BackingField = value;
		}
	}

	public event Action<IState> OnStateChanged
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnStateChanged;
			Action<IState> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<IState> onStateChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onStateChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<IState>);
					onStateChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnStateChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnStateChanged)
				{
					this.m_OnStateChanged = onStateChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnStateChanged;
				}
				object obj4 = this + 56;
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
			Delegate obj = this.m_OnStateChanged;
			Action<IState> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<IState> onStateChanged;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onStateChanged = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<IState>);
					onStateChanged = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnStateChanged;
				Delegate obj3;
				if ((object)obj == this.m_OnStateChanged)
				{
					this.m_OnStateChanged = onStateChanged;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnStateChanged;
				}
				object obj4 = this + 56;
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

	public event Action<IState> OnStateExit
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnStateExit;
			Action<IState> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<IState> onStateExit;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onStateExit = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<IState>);
					onStateExit = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnStateExit;
				Delegate obj3;
				if ((object)obj == this.m_OnStateExit)
				{
					this.m_OnStateExit = onStateExit;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnStateExit;
				}
				object obj4 = this + 64;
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
			Delegate obj = this.m_OnStateExit;
			Action<IState> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<IState> onStateExit;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onStateExit = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<IState>);
					onStateExit = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnStateExit;
				Delegate obj3;
				if ((object)obj == this.m_OnStateExit)
				{
					this.m_OnStateExit = onStateExit;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnStateExit;
				}
				object obj4 = this + 64;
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

	public T GetState<T>() where T : IState
	{
		//IL_0039: Expected VT, but got I
		//IL_006f: Expected VT, but got Obj
		//IL_008d: Expected Obj, but got I
		//IL_00c6: Expected Obj, but got I
		//IL_00c6: Expected Obj, but got I
		//IL_00ca: Expected VT, but got Obj
		//IL_00b6: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		IState state = states.get_Item(typeFromHandle);
		bool flag = state != null;
		T result = (T)state;
		if (flag)
		{
			IState state2 = ((Dictionary<Type, IState>)state).get_Item((Type)0);
			if (state2 == null)
			{
				IntPtr intPtr = default;
				return (T)((Dictionary<Type, IState>)0).get_Item((Type)(nint)intPtr);
			}
			result = (T)state2;
		}
		return result;
	}

	private void AddState<T>() where T : class, IState, new()
	{
		//IL_0042: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		System.__Canon _Canon = Activator.CreateInstance<System.__Canon>();
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)states).TryAdd((System.__Canon)(object)typeFromHandle, _Canon);
		ServicesInjector.Inject(_Canon, InjectionMethod.ClassHierarchy);
	}

	public void Enter<T>() where T : class, IState
	{
		//IL_009a: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+38]");
		if ((nint)0 == 0)
		{
		}
		if (CurrentState__BackingField != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
		Action<IState> onStateExit = this.m_OnStateExit;
		if (this.m_OnStateExit != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v75 @ rcx_v3 (System.Action`1<GameScripts.Core.States.IState>)+18] (should have been resolved before IL gen)");
		}
		PreviousState__BackingField = CurrentState__BackingField;
		Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
		IState state = states.get_Item(typeFromHandle);
		CurrentState__BackingField = state;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		if (PreviousState__BackingField != CurrentState__BackingField)
		{
			Action<IState> onStateChanged = this.m_OnStateChanged;
			if (this.m_OnStateChanged != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v209 @ rcx_v13 (System.Action`1<GameScripts.Core.States.IState>)+18] (should have been resolved before IL gen)");
			}
		}
	}

	public GameStateMachine()
	{
		Dictionary<Type, IState> dictionary = new Dictionary<Type, IState>();
		states = dictionary;
		base._002Ector();
	}
}
