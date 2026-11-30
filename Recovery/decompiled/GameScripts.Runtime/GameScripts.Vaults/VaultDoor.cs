using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cpp2ILInjected;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Vaults;

public class VaultDoor : MonoBehaviour, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public Sequence closing;

		internal bool _003CCloseAsync_003Eb__0()
		{
			return TweenExtensions.IsActive(closing);
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct _003CCloseAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VaultDoor _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_001a: Expected VT, but got I4
			//IL_0029: Expected I4, but got I8
			//IL_0032: Expected VT, but got I4
			//IL_0212: Expected I4, but got I8
			//IL_0368: Invalid comparison between VT and I4
			//IL_006b: Expected Obj, but got I
			//IL_00aa: Expected F4, but got I
			//IL_00aa: Expected VT, but got Ref
			//IL_0123: Expected F4, but got I
			//IL_0123: Expected VT, but got Ref
			//IL_0123: Expected Obj, but got I
			//IL_0182: Expected Obj, but got I
			//IL_01e3: Expected VT, but got I4
			//IL_02ac: Invalid comparison between VT and I4
			Component component = _003C_003E4__this;
			UniTask.Awaiter awaiter3 = default;
			if (_003C_003E1__state == 0)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				awaiter3 = _003C_003Eu__1;
			}
			else
			{
				_003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass39_0();
				_ = 0;
				_ = 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rbx_v1 (UnityEngine.Component)+78]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rbx_v1 (UnityEngine.Component)+78]");
					TweenExtensions.Kill((Tween)0);
				}
				Sequence s = DOTween.Sequence();
				Transform transform = component.transform;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rbx_v1 (UnityEngine.Component)+3C]");
				TweenerCore<Quaternion, Quaternion, NoOptions> tweenerCore = ShortcutExtensions.DOLocalRotateQuaternion(transform, (Quaternion)(&awaiter3), 0f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Tween t = default;
				Sequence s2 = TweenSettingsExtensions.Append(s, t);
				TweenCallback callback = ((VaultDoor)component).Slam;
				Sequence s3 = TweenSettingsExtensions.AppendCallback(s2, callback);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rbx_v1 (UnityEngine.Component)+20]");
				nint num = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rbx_v1 (UnityEngine.Component)+2C]");
				TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore2 = ShortcutExtensions.DOLocalRotate((Transform)num, (Vector3)(&awaiter3), 0f, RotateMode.LocalAxisAdd);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
				Tween t2 = default;
				Sequence sequence = TweenSettingsExtensions.Append(s3, t2);
				GameObject gameObject = component.gameObject;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rbx_v1 (UnityEngine.Component)+78]");
				CS_0024_003C_003E8__locals2.closing = (Sequence)0;
				Func<bool> predicate = () => TweenExtensions.IsActive(CS_0024_003C_003E8__locals2.closing);
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitWhile(predicate, PlayerLoopTiming.Update, cancellationToken, cancelImmediately);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A7D0");
				object obj = default;
				bool flag = obj == null;
				UniTask.Awaiter awaiter2 = (UniTask.Awaiter)0;
				UniTask.Awaiter awaiter = awaiter3;
				if (flag)
				{
					_003C_003E1__state = 0;
					_003C_003Eu__1 = awaiter3;
					nint num2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ rbx_v8 (Il2CppMethodInfo)+38]");
					if ((nint)0 == 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ rbx_v8 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18032A8B0");
						}
					}
					if (_003C_003Et__builder == (AsyncUniTaskMethodBuilder)(object)0)
					{
						Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<_003CCloseAsync_003Ed__39>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CCloseAsync_003Ed__39, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
					return;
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

	private Transform wheel;

	private float wheelTurn = -540f;

	private float wheelTurnDuration = 2.2f;

	private float openAngle = 104f;

	private float swingDuration = 5f;

	private Ease swingEase = Ease.InOutSine;

	private float shutSwingDuration = 3f;

	private Ease shutSwingEase = Ease.InCubic;

	private IAudioService audioService;

	private ICameraService cameraService;

	private Quaternion closedRotation;

	private Quaternion wheelClosedRotation;

	private Sequence opening;

	private Mesh leaf;

	private bool IsOpen__BackingField;

	private bool IsSwingingOpen__BackingField;

	private bool IsShutting__BackingField;

	private Action m_OnSwingOpenStarted;

	public bool IsOpen
	{
		get
		{
			return IsOpen__BackingField;
		}
		private set
		{
			IsOpen__BackingField = value;
		}
	}

	public bool IsSwingingOpen
	{
		get
		{
			return IsSwingingOpen__BackingField;
		}
		private set
		{
			IsSwingingOpen__BackingField = value;
		}
	}

	public bool IsShutting
	{
		get
		{
			return IsShutting__BackingField;
		}
		private set
		{
			IsShutting__BackingField = value;
		}
	}

	private unsafe Quaternion OpenRotation
	{
		get
		{
			//IL_0038: Expected native int or pointer, but got VT
			Vector3 euler = default;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
			Quaternion quaternion2 = default;
			float x = default;
			((Quaternion*)(nint)quaternion2)->x = x;
			return quaternion2;
		}
	}

	private Mesh Leaf
	{
		get
		{
			if ((bool)leaf)
			{
				return leaf;
			}
			MeshFilter component = GetComponent<MeshFilter>();
			if ((object)component != null)
			{
				return leaf = component.sharedMesh;
			}
			return (Mesh)(object)new NullReferenceException();
		}
	}

	public event Action OnSwingOpenStarted
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSwingOpenStarted;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnSwingOpenStarted;
				Delegate obj4;
				if ((object)obj == this.m_OnSwingOpenStarted)
				{
					this.m_OnSwingOpenStarted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSwingOpenStarted;
				}
				object obj5 = this + 144;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnSwingOpenStarted;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnSwingOpenStarted;
				Delegate obj4;
				if ((object)obj == this.m_OnSwingOpenStarted)
				{
					this.m_OnSwingOpenStarted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnSwingOpenStarted;
				}
				object obj5 = this + 144;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(IAudioService audioService, ICameraService cameraService)
	{
		this.audioService = audioService;
		this.cameraService = cameraService;
	}

	private void Awake()
	{
		//IL_002b: Expected VT, but got F4
		//IL_004e: Expected VT, but got F4
		Transform transform = base.transform;
		closedRotation = (Quaternion)transform.localRotation.x;
		wheelClosedRotation = (Quaternion)wheel.localRotation.x;
	}

	private void OnDestroy()
	{
		if (opening != null)
		{
			TweenExtensions.Kill(opening);
		}
	}

	public unsafe void Open()
	{
		//IL_0031: Expected I, but got Obj
		//IL_0069: Expected Obj, but got I
		//IL_0072: Expected Obj, but got I4
		//IL_00ed: Expected I, but got Obj
		//IL_02c9: Expected Obj, but got I
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected Obj, but got Unknown
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_0130: Expected Obj, but got I
		//IL_0139: Expected Obj, but got I4
		//IL_01b1: Expected VT, but got Ref
		//IL_031a: Expected Obj, but got I
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Expected Obj, but got Unknown
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected Obj, but got Unknown
		//IL_022d: Expected VT, but got Ref
		IsOpen__BackingField = true;
		IsShutting__BackingField = false;
		if (opening != null)
		{
			TweenExtensions.Kill(opening);
		}
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00a9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v146 @ r8_v22+v149 @ rax_v46*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00a9;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v146 @ r8_v22+8+v209 @ rcx_v40*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00b8;
		IL_0170:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_017f;
		IL_017f:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v378 @ rax_v9] (should have been resolved before IL gen)");
		Sequence s = DOTween.Sequence();
		float num2 = default;
		TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore = ShortcutExtensions.DOLocalRotate(wheel, (Vector3)(&num2), wheelTurnDuration, RotateMode.LocalAxisAdd);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback callback = ShakeLoose;
		Sequence s3 = TweenSettingsExtensions.AppendCallback(s2, callback);
		Transform target = base.transform;
		Quaternion openRotation = OpenRotation;
		TweenerCore<Quaternion, Quaternion, NoOptions> tweenerCore2 = ShortcutExtensions.DOLocalRotateQuaternion(target, (Quaternion)(&num2), swingDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence s4 = TweenSettingsExtensions.Append(s3, t2);
		TweenCallback callback2 = StandOpen;
		Sequence sequence = TweenSettingsExtensions.AppendCallback(s4, callback2);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		opening = sequence2;
		return;
		IL_00a9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00b8;
		IL_00b8:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v206 @ rax_v5] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Vector3 position = wheel.position;
		nint num3 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v304 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		bool flag = (nint)0 >= (nint)0;
		Transform transform = wheel;
		if (flag)
		{
			goto IL_0170;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v304 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		transform = (Transform)0;
		object obj10 = 0;
		while (true)
		{
			object obj11 = obj10 + obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v322 @ r9_v10 (UnityEngine.Transform)+v324 @ rax_v35*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj10++;
			object obj12 = obj10;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v304 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj12 < 0)
			{
				continue;
			}
			goto IL_0170;
		}
		object obj13 = obj10 + obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v322 @ r9_v10 (UnityEngine.Transform)+8+v381 @ rcx_v34*8]");
		object obj14 = (nint)0 + (nint)10;
		object obj15 = obj14 + 19;
		object obj16 = obj15 << 4;
		object obj17 = obj16 + num3;
		goto IL_017f;
	}

	public unsafe void ShowOpen()
	{
		//IL_0095: Expected VT, but got Ref
		//IL_00c0: Expected VT, but got Ref
		IsOpen__BackingField = true;
		IsShutting__BackingField = false;
		if (opening != null)
		{
			TweenExtensions.Kill(opening);
		}
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		float num = default;
		wheel.localRotation = (Quaternion)(&num);
		Transform transform = base.transform;
		Quaternion openRotation = OpenRotation;
		float num2 = default;
		transform.localRotation = (Quaternion)(&num2);
	}

	public unsafe void Close()
	{
		//IL_004b: Expected VT, but got Ref
		//IL_00b5: Expected VT, but got Ref
		IsOpen__BackingField = false;
		IsShutting__BackingField = true;
		if (opening != null)
		{
			TweenExtensions.Kill(opening);
		}
		Sequence s = DOTween.Sequence();
		Transform target = transform;
		Quaternion quaternion = default;
		TweenerCore<Quaternion, Quaternion, NoOptions> tweenerCore = ShortcutExtensions.DOLocalRotateQuaternion(target, (Quaternion)(&quaternion), shutSwingDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Append(s, t);
		TweenCallback callback = Slam;
		Sequence s3 = TweenSettingsExtensions.AppendCallback(s2, callback);
		TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore2 = ShortcutExtensions.DOLocalRotate(wheel, (Vector3)(&quaternion), wheelTurnDuration, RotateMode.LocalAxisAdd);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence sequence = TweenSettingsExtensions.Append(s3, t2);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		opening = sequence2;
	}

	public unsafe UniTask CloseAsync(CancellationToken cancellationToken)
	{
		//IL_0020: Expected native int or pointer, but got VT
		_003CCloseAsync_003Ed__39 obj = default;
		obj.MoveNext();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A250");
		UniTask uniTask = default;
		object source = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((UniTask*)(nint)uniTask)->source, source);
		return uniTask;
	}

	public unsafe void ShowClosed()
	{
		//IL_005a: Expected VT, but got Ref
		//IL_0076: Expected VT, but got Ref
		IsOpen__BackingField = false;
		IsShutting__BackingField = false;
		if (opening != null)
		{
			TweenExtensions.Kill(opening);
		}
		Quaternion quaternion = default;
		wheel.localRotation = (Quaternion)(&quaternion);
		Transform transform = base.transform;
		transform.localRotation = (Quaternion)(&quaternion);
	}

	public unsafe Vector3 GetPushOut(Vector3 position, float radius)
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_07d2: Expected I, but got Obj
		//IL_07e2: Expected Obj, but got I
		//IL_07ef: Expected F4, but got Obj
		//IL_07ea: Expected native int or pointer, but got VT
		//IL_0804: Expected F4, but got I
		//IL_07ff: Expected native int or pointer, but got VT
		//IL_0817: Expected VT, but got Obj
		//IL_0111: Expected VT, but got Ref
		//IL_014e: Expected VT, but got Ref
		//IL_0196: Expected VT, but got Ref
		//IL_0244: Expected I, but got Obj
		//IL_0254: Expected Obj, but got I
		//IL_0264: Expected F4, but got I
		//IL_026c: Expected F4, but got Obj
		//IL_0834: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Expected Obj, but got Unknown
		//IL_0879: Invalid comparison between Obj and F4
		//IL_02b0: Expected I, but got Obj
		//IL_02c0: Expected Obj, but got I
		//IL_02d0: Expected F4, but got I
		//IL_02d8: Expected F4, but got Obj
		//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Expected Obj, but got Unknown
		//IL_08ed: Invalid comparison between Obj and F4
		//IL_031c: Expected I, but got Obj
		//IL_032c: Expected Obj, but got I
		//IL_033c: Expected F4, but got I
		//IL_0344: Expected F4, but got Obj
		//IL_0bca: Expected I, but got Obj
		//IL_046b: Expected I, but got Obj
		//IL_047b: Expected Obj, but got I
		//IL_048b: Expected F4, but got I
		//IL_0493: Expected F4, but got Obj
		//IL_0c28: Expected I, but got Obj
		//IL_0c40: Expected I, but got Obj
		//IL_03ff: Invalid comparison between I4 and F4
		//IL_0411: Expected F4, but got I4
		//IL_052d: Invalid comparison between I4 and F4
		//IL_053f: Expected F4, but got I4
		//IL_05cd: Invalid comparison between F8 and I
		//IL_059c: Expected F8, but got I4
		//IL_078d: Expected I, but got Obj
		//IL_079d: Expected Obj, but got I
		//IL_07aa: Expected F4, but got Obj
		//IL_07a5: Expected native int or pointer, but got VT
		//IL_07bf: Expected F4, but got I
		//IL_07ba: Expected native int or pointer, but got VT
		//IL_0752: Expected I, but got Obj
		//IL_0762: Expected Obj, but got I
		//IL_076a: Expected F4, but got Obj
		//IL_077a: Expected F4, but got I
		//IL_0ba0: Expected native int or pointer, but got VT
		//IL_0bad: Expected native int or pointer, but got VT
		//IL_06b5: Expected I, but got Obj
		//IL_06c5: Expected Obj, but got I
		//IL_06cd: Expected F4, but got Obj
		//IL_06dd: Expected F4, but got I
		//IL_0ad2: Invalid comparison between F4 and I4
		//IL_0b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b05: Expected Obj, but got Unknown
		//IL_0b51: Expected native int or pointer, but got VT
		//IL_0b5e: Expected native int or pointer, but got VT
		object obj2 = default;
		object obj = (object)(&obj2);
		Vector3 vector4 = default;
		if (IsSwingingOpen__BackingField)
		{
			Mesh mesh;
			if ((bool)leaf)
			{
				mesh = leaf;
			}
			else
			{
				MeshFilter component = GetComponent<MeshFilter>();
				if ((object)component == null)
				{
					goto IL_0809;
				}
				mesh = (leaf = component.sharedMesh);
			}
			if ((object)mesh != null)
			{
				Bounds bounds = mesh.bounds;
				Transform transform = base.transform;
				if ((object)transform != null)
				{
					float num = default;
					Vector3 vector = transform.TransformVector((Vector3)(&num));
					Transform transform2 = base.transform;
					if ((object)transform2 != null)
					{
						Vector3 vector2 = transform2.TransformVector((Vector3)(&num));
						Transform transform3 = base.transform;
						if ((object)transform3 != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm8,8\"");
							Vector3 vector3 = transform3.TransformPoint((Vector3)(&num));
							float num2 = position.z - vector3.z;
							float num3 = position.x - vector3.x;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
							float num6 = default;
							float num7;
							if (vector3.x > 1E-05f)
							{
								float num4 = vector.z / vector3.x;
								float num5 = num6;
								num = num6;
								num7 = num4;
							}
							else
							{
								nint num8 = (nint)typeof(Vector3);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v464 @ rax_v64 (Il2CppClass<UnityEngine.Vector3>)+98]");
								object obj3 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v465 @ rcx_v53+8]");
								num7 = 0f;
								num = (float)obj3;
							}
							float num9 = num * num3;
							object obj5 = default;
							object obj4 = obj5 * 0;
							float num10 = num7 * num2;
							float num11 = num9 + (float)obj4;
							float num12 = num11 + num10;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
							float num13;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-05f))
							{
								float num4 = vector2.z / (float)obj4;
								float num5 = num6;
								num = num6;
								num13 = num4;
							}
							else
							{
								nint num14 = (nint)typeof(Vector3);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v518 @ rax_v61 (Il2CppClass<UnityEngine.Vector3>)+98]");
								object obj6 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v519 @ rcx_v52+8]");
								num13 = 0f;
								num = (float)obj6;
							}
							float num15 = num * num3;
							object obj7 = obj5 * 0;
							float num16 = num13 * num2;
							float num17 = num15 + (float)obj7;
							float num18 = num17 + num16;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
							float num19;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1E-05f))
							{
								float num4 = vector.z / (float)obj7;
								float num5 = num6;
								num = num6;
								num19 = num4;
							}
							else
							{
								nint num20 = (nint)typeof(Vector3);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v571 @ rax_v60 (Il2CppClass<UnityEngine.Vector3>)+98]");
								object obj8 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v572 @ rcx_v51+8]");
								num19 = 0f;
								num = (float)obj8;
							}
							nint num21 = (nint)typeof(Math);
							float num22 = vector.x * vector.x;
							float num23 = vector.z * vector.z;
							float num24 = num22 + num23;
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm8,xmm1\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm8\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v606 @ rbx_v3 (Il2CppClass<System.Math>)+DC]");
							if ((nint)0 <= (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm8\"");
							}
							else
							{
								double num25 = Math.Sqrt(0.0);
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm8,xmm0\"");
							float num26 = vector.x * vector.x;
							float num27 = vector.z * vector.z;
							float num28 = num26 + num27;
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm6\"");
							bool flag = -0f > num12;
							float num29 = -0f;
							if (!flag)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
								if (!(-0f > num12))
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
								}
								else
								{
									double num30 = Math.Sqrt(num28);
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm8,xmm0\"");
								bool flag2 = !(0f > num12);
								num29 = 0f;
								if (!flag2)
								{
									num29 = num12;
								}
							}
							float num31 = (float)obj5 * num29;
							float num32 = num * num29;
							float num33 = num19 * num29;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
							float num35;
							if (num33 > 1E-05f)
							{
								float num34 = vector2.z / num33;
								float num5 = num6;
								num = num6;
								num35 = num34;
							}
							else
							{
								nint num36 = (nint)typeof(Vector3);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v762 @ rax_v55 (Il2CppClass<UnityEngine.Vector3>)+98]");
								object obj9 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v763 @ rcx_v46+8]");
								num35 = 0f;
								num = (float)obj9;
							}
							nint num37 = (nint)typeof(Math);
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm1\"");
							nint num38 = (nint)typeof(Math);
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v797 @ rbx_v6 (Il2CppClass<System.Math>)+DC]");
							if ((nint)0 <= (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
							}
							else
							{
								double num39 = Math.Sqrt(0.0);
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm6,xmm0\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm8,xmm1\"");
							bool flag3 = -0f > num18;
							float num40 = -0f;
							if (!flag3)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm8\"");
								if (!(-0f > num18))
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm8\"");
								}
								else
								{
									double num41 = Math.Sqrt(0.0);
								}
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm6,xmm0\"");
								bool flag4 = !(0f > num18);
								num40 = 0f;
								if (!flag4)
								{
									num40 = num18;
								}
							}
							float num42 = num * num40;
							float num43 = num42 + num32;
							float num44 = num3 - num43;
							float num45 = num40 * (float)obj5;
							float num46 = num45;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+40]");
							float num47 = num46 + 0f;
							float num48 = 0f - num47;
							float num49 = num40 * num35;
							float num50 = num49;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+48]");
							float num51 = num50 + 0f;
							float num52 = num2 - num51;
							float num53 = num48 * num48;
							float num54 = num44 * num44;
							float num55 = num52 * num52;
							float num56 = num53 + num54;
							float num57 = num56 + num55;
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v952 @ rbx_v10 (Il2CppClass<System.Math>)+DC]");
							double num58;
							if ((nint)0 <= (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
								num58 = 0.0;
							}
							else
							{
								num58 = Math.Sqrt(num57);
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
							double num59 = num58;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+58]");
							if (num59 < 0.0)
							{
								float num60 = num48 * num48;
								float num61 = num44 * num44;
								float num62 = num52 * num52;
								float num63 = num60 + num61;
								float num64 = num63 + num62;
								if (!(num64 > 1E-08f))
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
									float num66;
									if (num61 > 1E-05f)
									{
										num62 = 0f / num61;
										float num65 = vector2.z / num61;
										num66 = num65;
									}
									else
									{
										nint num67 = (nint)typeof(Vector3);
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1122 @ rax_v48 (Il2CppClass<UnityEngine.Vector3>)+98]");
										object obj10 = 0;
										num61 = (float)obj10;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1123 @ rcx_v39+8]");
										num66 = 0f;
									}
									float num68 = ((num18 < 0f) ? (-1f) : 1f);
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
									object obj11 = num18 & 0;
									float num69 = num61 - (float)obj11;
									float num70 = num69;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+58]");
									float num71 = num70 + 0f;
									float num72 = num71 * num68;
									float z = num72 * num66;
									((Vector3*)(nint)vector4)->x = num6;
									((Vector3*)(nint)vector4)->z = z;
								}
								else
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
									float num74;
									if (num61 > 1E-05f)
									{
										float num73 = num52 / num61;
										num74 = num73;
									}
									else
									{
										nint num75 = (nint)typeof(Vector3);
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1141 @ rax_v44 (Il2CppClass<UnityEngine.Vector3>)+98]");
										object obj12 = 0;
										num61 = (float)obj12;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1142 @ rcx_v35+8]");
										num74 = 0f;
									}
									Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18047B9E0");
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v10 @ rbp_v1+58]");
									float num76 = 0f - num61;
									float z2 = num76 * num74;
									((Vector3*)(nint)vector4)->x = num6;
									((Vector3*)(nint)vector4)->z = z2;
								}
							}
							else
							{
								nint num77 = (nint)typeof(Vector3);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1021 @ rax_v38 (Il2CppClass<UnityEngine.Vector3>)+98]");
								object obj13 = 0;
								((Vector3*)(nint)vector4)->x = (float)obj13;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1022 @ rax_v39+8]");
								((Vector3*)(nint)vector4)->z = 0f;
							}
							return vector4;
						}
					}
				}
			}
			goto IL_0809;
		}
		nint num78 = (nint)typeof(Vector3);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v41 @ rax_v1 (Il2CppClass<UnityEngine.Vector3>)+98]");
		object obj14 = 0;
		((Vector3*)(nint)vector4)->x = (float)obj14;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ rax_v2+8]");
		((Vector3*)(nint)vector4)->z = 0f;
		return vector4;
		IL_0809:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	private unsafe static Vector3 Flat(Vector3 vector)
	{
		//IL_000d: Expected native int or pointer, but got VT
		//IL_001f: Expected native int or pointer, but got VT
		//IL_002d: Expected native int or pointer, but got VT
		Vector3 vector2 = default;
		((Vector3*)(nint)vector2)->x = vector.x;
		((Vector3*)(nint)vector2)->z = vector.z;
		((Vector3*)(nint)vector2)->y = 0f;
		return vector2;
	}

	private void ShakeLoose()
	{
		IsSwingingOpen__BackingField = true;
		PlaySwingStartFeedback();
		Action onSwingOpenStarted = this.m_OnSwingOpenStarted;
		if (this.m_OnSwingOpenStarted != null)
		{
			IntPtr invoke_impl = ((Delegate)onSwingOpenStarted).invoke_impl;
			IntPtr method = ((Delegate)onSwingOpenStarted).method;
			IntPtr method_code = ((Delegate)onSwingOpenStarted).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v16 @ rax_v2 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void StandOpen()
	{
		IsSwingingOpen__BackingField = false;
	}

	private void PlaySwingStartFeedback()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00d1: Expected I, but got Obj
		//IL_0186: Expected Obj, but got I
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0109: Expected Obj, but got I
		//IL_0112: Expected Obj, but got I4
		//IL_01d7: Expected Obj, but got I
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected Obj, but got Unknown
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		Transform transform = base.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r8_v12+v130 @ rax_v27*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r8_v12+8+v188 @ rcx_v19*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v185 @ rax_v5] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Transform transform2 = base.transform;
		Vector3 position = transform2.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0149;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v283 @ r8_v9+v288 @ rax_v16*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ r9_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_0149;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v283 @ r8_v9+8+v343 @ rcx_v14*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_0158;
		IL_0158:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v340 @ rax_v10] (should have been resolved before IL gen)");
		return;
		IL_0149:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0158;
	}

	private void Slam()
	{
		IsShutting__BackingField = false;
		PlayShutFeedback();
	}

	private void PlayShutFeedback()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00d1: Expected I, but got Obj
		//IL_02f3: Expected Obj, but got I
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Expected Obj, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0112: Expected Obj, but got I
		//IL_011b: Expected Obj, but got I4
		//IL_0182: Expected I, but got Obj
		//IL_0344: Expected Obj, but got I
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected Obj, but got Unknown
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Expected Obj, but got Unknown
		//IL_01ba: Expected Obj, but got I
		//IL_01c3: Expected Obj, but got I4
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_023e: Expected I, but got Obj
		//IL_0395: Expected Obj, but got I
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected Obj, but got Unknown
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Obj, but got Unknown
		//IL_0276: Expected Obj, but got I
		//IL_027f: Expected Obj, but got I4
		//IL_03e6: Expected Obj, but got I
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Expected Obj, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected Obj, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		Transform transform = base.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ r8_v22+v195 @ rax_v55*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ r8_v22+8+v253 @ rcx_v38*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_02b6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_02c5;
		IL_02c5:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v590 @ rax_v16] (should have been resolved before IL gen)");
		return;
		IL_0152:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0161;
		IL_0209:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v494 @ rax_v12] (should have been resolved before IL gen)");
		ICameraService cameraService = this.cameraService;
		Vector3 position = wheel.position;
		nint num2 = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ r9_v8 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_02b6;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ r9_v8 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj10 = 0;
		object obj11 = 0;
		while (true)
		{
			object obj12 = obj11 + obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v533 @ r8_v15+v538 @ rax_v22*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj11++;
			object obj13 = obj11;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v517 @ r9_v8 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj13 < 0)
			{
				continue;
			}
			goto IL_02b6;
		}
		object obj14 = obj11 + obj11;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v533 @ r8_v15+8+v593 @ rcx_v21*8]");
		object obj15 = (nint)0 + (nint)10;
		object obj16 = obj15 + 19;
		object obj17 = obj16 << 4;
		object obj18 = obj17 + num2;
		goto IL_02c5;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v250 @ rax_v5] (should have been resolved before IL gen)");
		ICameraService cameraService2 = this.cameraService;
		Transform transform2 = base.transform;
		Vector3 position2 = transform2.position;
		nint num3 = (nint)cameraService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		bool flag = (nint)0 >= (nint)0;
		Transform transform3 = transform;
		if (flag)
		{
			goto IL_0152;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		transform3 = (Transform)0;
		object obj19 = 0;
		while (true)
		{
			object obj20 = obj19 + obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v344 @ r9_v10 (UnityEngine.Transform)+v346 @ rax_v44*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj19++;
			object obj21 = obj19;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ r10_v4 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj21 < 0)
			{
				continue;
			}
			goto IL_0152;
		}
		object obj22 = obj19 + obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v344 @ r9_v10 (UnityEngine.Transform)+8+v403 @ rcx_v32*8]");
		object obj23 = (nint)0 + (nint)10;
		object obj24 = obj23 + 19;
		object obj25 = obj24 << 4;
		object obj26 = obj25 + num3;
		goto IL_0161;
		IL_0161:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v400 @ rax_v10] (should have been resolved before IL gen)");
		IAudioService audioService2 = this.audioService;
		nint num4 = (nint)audioService2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v421 @ r10_v6 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_01fa;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v421 @ r10_v6 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj27 = 0;
		object obj28 = 0;
		while (true)
		{
			object obj29 = obj28 + obj28;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r8_v18+v439 @ rax_v33*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj28++;
			object obj30 = obj28;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v421 @ r10_v6 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj30 < 0)
			{
				continue;
			}
			goto IL_01fa;
		}
		object obj31 = obj28 + obj28;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ r8_v18+8+v497 @ rcx_v26*8]");
		object obj32 = (nint)0 + (nint)9;
		object obj33 = obj32 + 19;
		object obj34 = obj33 << 4;
		object obj35 = obj34 + num4;
		goto IL_0209;
		IL_01fa:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0209;
	}
}
