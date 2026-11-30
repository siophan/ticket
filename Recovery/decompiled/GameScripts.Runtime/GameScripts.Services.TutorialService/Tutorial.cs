using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Core.States;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.SettingsService;
using GameScripts.Tutorials;
using GameScripts.Utilities.Extensions;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.Services.TutorialService;

[Serializable]
public abstract class Tutorial : IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CRoutine_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Tutorial _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Expected Obj, but got I
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0240: Expected I4, but got I8
			//IL_01d4: Invalid comparison between VT and I4
			//IL_01f6: Invalid comparison between VT and I4
			//IL_0219: Expected VT, but got Obj
			//IL_00e9: Expected VT, but got Obj
			//IL_0149: Invalid comparison between VT and I4
			object obj = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = _003C_003Eu__1;
			}
			else
			{
				Func<bool> predicate = () =>
				{
					//IL_00ab: Expected I4, but got Obj
					//IL_0094: Expected Obj, but got I
					if (_003C_003E4__this.playerProgressService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						object obj2 = default;
						if (obj2 != null)
						{
							TutorialsConfig.TutorialConfig config = _003C_003E4__this.config;
							if (_003C_003E4__this.config != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+28]");
								if ((nint)0 != 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+28]");
									return ((TutorialsData)0).AreTutorialsCompleted(config.BlockingTutorials__BackingField);
								}
							}
						}
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				};
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ rbx_v1 (System.Object)+40]");
				CancellationToken token = ((CancellationTokenSource)0).Token;
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitUntil(predicate, PlayerLoopTiming.Update, token, cancelImmediately);
				UniTask.Awaiter awaiter2 = default;
				bool flag = awaiter2 == (UniTask.Awaiter)(object)0;
				CancellationToken cancellationToken = token;
				UniTask.Awaiter awaiter3 = awaiter2;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					int num = default;
					bool flag2 = num != 0;
					cancellationToken = token;
					awaiter3 = awaiter2;
					awaiter = (UniTask.Awaiter)uniTask.source;
					if (!flag2)
					{
						_003C_003E1__state = num;
						_003C_003Eu__1 = awaiter2;
						nint num2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v231 @ rbx_v6 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CRoutine_003Ed__16>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CRoutine_003Ed__16, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
						return;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			_003C_003E1__state = -2;
			if (_003C_003Et__builder != (AsyncUniTaskMethodBuilder)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//IL_000b: Expected Obj, but got Ref
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected IPlayerProgressService playerProgressService;

	protected IConfigsProvider configsProvider;

	protected GameStateMachine gameStateMachine;

	private TutorialService tutorialService;

	private ISettingsService settingsService;

	protected TutorialsConfig.TutorialConfig config;

	private CancellationTokenSource cancellationTokenSource;

	protected CancellationToken CancellationToken
	{
		get
		{
			//IL_0041: Expected VT, but got Obj
			if (cancellationTokenSource != null)
			{
				return cancellationTokenSource.Token;
			}
			NullReferenceException ex = new NullReferenceException();
			return (CancellationToken)ex;
		}
	}

	protected bool AreHintsShown
	{
		get
		{
			//IL_0022: Expected I4, but got Obj
			if (settingsService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
				bool result = default;
				return result;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	protected Tutorial()
	{
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		this.cancellationTokenSource = cancellationTokenSource;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	protected Tutorial(TutorialsConfig.TutorialConfig config, TutorialService tutorialService)
	{
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		this.cancellationTokenSource = cancellationTokenSource;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		this.tutorialService = tutorialService;
		ServicesInjector.Inject(this, InjectionMethod.ClassHierarchy);
		this.config = config;
	}

	public abstract Tutorial CreateInstance(TutorialsConfig.TutorialConfig config, TutorialService tutorialService);

	private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, GameStateMachine gameStateMachine, ISettingsService settingsService)
	{
		this.gameStateMachine = gameStateMachine;
		this.configsProvider = configsProvider;
		this.playerProgressService = playerProgressService;
		ISettingsService settingsService2 = default;
		this.settingsService = settingsService2;
	}

	public unsafe virtual void Start()
	{
		//IL_0005: Expected I, but got Obj
		//IL_0014: Expected I, but got Obj
		//IL_0027: Expected VT, but got Ref
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v2 @ rdx_v1 (Il2CppClass<GameScripts.Services.TutorialService.Tutorial>)+1A0] (should have been resolved before IL gen)");
		nint num2 = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v14 @ r8_v1 (Il2CppClass<GameScripts.Services.TutorialService.Tutorial>)+190] (should have been resolved before IL gen)");
		object obj = default;
		UniTaskExtensions.Forget((UniTask)(&obj));
	}

	protected unsafe virtual UniTask Routine()
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CRoutine_003Ed__16 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	public virtual void Stop()
	{
		this.cancellationTokenSource.Cancel();
		this.cancellationTokenSource.Dispose();
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		this.cancellationTokenSource = cancellationTokenSource;
	}

	protected virtual void Complete()
	{
		//IL_0024: Expected Obj, but got I
		//IL_0052: Expected Obj, but got I
		//IL_0096: Expected I4, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rax_v4+28]");
		object obj = 0;
		TutorialsConfig.TutorialConfig tutorialConfig = config;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rcx_v4+10]");
		bool flag = ListExtensions.TryAdd((List<Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)0, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)tutorialConfig.Id__BackingField);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		TutorialsConfig.TutorialConfig tutorialConfig2 = config;
		tutorialService.StopTutorial(tutorialConfig2.Id__BackingField);
		object obj2 = default;
		object arg = (TutorialId)obj2;
		string message = $"<color=yellow>Tutorial {arg} completed.</color>";
		Debug.Log(message);
	}

	private bool _003CRoutine_003Eb__16_0()
	{
		//IL_00ab: Expected I4, but got Obj
		//IL_0094: Expected Obj, but got I
		if (playerProgressService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj != null)
			{
				TutorialsConfig.TutorialConfig tutorialConfig = config;
				if (config != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+28]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+28]");
						return ((TutorialsData)0).AreTutorialsCompleted(tutorialConfig.BlockingTutorials__BackingField);
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
