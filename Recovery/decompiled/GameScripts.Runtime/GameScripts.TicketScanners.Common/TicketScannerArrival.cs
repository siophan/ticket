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
using GameScripts.Services.CameraService;
using GameScripts.Upgrades;
using UnityEngine;

namespace GameScripts.TicketScanners.Common;

public class TicketScannerArrival : MonoBehaviour, IInjectable
{
	[StructLayout((LayoutKind)3)]
	private struct _003CArriveInSightAsync_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public TicketScannerArrival _003C_003E4__this;

		public CancellationToken cancellationToken;

		private UniTask.Awaiter _003C_003Eu__1;

		private unsafe void MoveNext()
		{
			//IL_002d: Expected VT, but got I4
			//IL_003c: Expected I4, but got I8
			//IL_0253: Expected I4, but got I8
			//IL_025e: Expected Obj, but got Ref
			//IL_02d1: Invalid comparison between VT and I4
			//IL_02f6: Expected VT, but got Obj
			//IL_0111: Expected VT, but got Obj
			//IL_0174: Invalid comparison between VT and I4
			//IL_01b5: Invalid comparison between VT and I4
			TicketScannerArrival ticketScannerArrival = _003C_003E4__this;
			if (_003C_003E1__state != 0)
			{
				ticketScannerArrival.isWaitingToArrive = true;
			}
			object obj = default;
			UniTask.Awaiter awaiter2 = default;
			TicketScannerArrival CS_0024_003C_003E8__locals5 = default;
			if (obj == null)
			{
				UniTask.Awaiter awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = (UniTask.Awaiter)0;
				_003C_003E1__state = -1;
				awaiter2 = _003C_003Eu__1;
			}
			else
			{
				Func<bool> predicate = () =>
				{
					//IL_0022: Expected I4, but got Obj
					if (CS_0024_003C_003E8__locals5.cameraService == null)
					{
						NullReferenceException ex = new NullReferenceException();
						return (byte)(int)ex != 0;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					bool result = default;
					return result;
				};
				bool cancelImmediately = default;
				UniTask uniTask = UniTask.WaitWhile(predicate, PlayerLoopTiming.Update, this.cancellationToken, cancelImmediately);
				bool flag = awaiter2 == (UniTask.Awaiter)(object)0;
				UniTask.Awaiter awaiter3 = awaiter2;
				CancellationToken cancellationToken = this.cancellationToken;
				UniTask.Awaiter awaiter = (UniTask.Awaiter)uniTask.source;
				if (!flag)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"pextrw r9d,xmm6,4\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014C60");
					object obj2 = default;
					bool flag2 = obj2 != null;
					awaiter3 = awaiter2;
					cancellationToken = this.cancellationToken;
					awaiter = (UniTask.Awaiter)uniTask.source;
					if (!flag2)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter2;
						nint num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v133 @ rbx_v6 (Il2CppMethodInfo)+38]");
						if ((nint)0 == 0)
						{
						}
						if (_003C_003Et__builder == (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<_003CArriveInSightAsync_003Ed__27>.SetStateMachine(ref this, ref System.Runtime.CompilerServices.Unsafe.As<_003CArriveInSightAsync_003Ed__27, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
						}
						if (_003C_003Et__builder != (AsyncUniTaskVoidMethodBuilder)(object)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A680");
							if (0 < 0)
							{
								bool flag3 = (object)CS_0024_003C_003E8__locals5 == null;
								ref _003CArriveInSightAsync_003Ed__27 reference = ref *(_003CArriveInSightAsync_003Ed__27*)(&awaiter2);
								if (flag3)
								{
									throw new NullReferenceException();
								}
								CS_0024_003C_003E8__locals5.isWaitingToArrive = false;
							}
							return;
						}
						throw new NullReferenceException();
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A5C0");
			if (4294967295L < 0L)
			{
				bool flag4 = (object)CS_0024_003C_003E8__locals5 == null;
				ref _003CArriveInSightAsync_003Ed__27 reference = ref *(_003CArriveInSightAsync_003Ed__27*)(&awaiter2);
				if (flag4)
				{
					throw new NullReferenceException();
				}
				CS_0024_003C_003E8__locals5.isWaitingToArrive = false;
			}
			CS_0024_003C_003E8__locals5.Rise();
			_003C_003E1__state = -2;
			object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18058A520");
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

	private Light spotLight;

	private float riseDepth = 2f;

	private float riseDuration = 1.2f;

	private Ease riseEase = Ease.OutCubic;

	private float spotFadeDuration = 0.5f;

	private IUpgradesService upgradesService;

	private ICameraService cameraService;

	private TicketScanner ticketScanner;

	private Vector3 placePosition;

	private float spotIntensity;

	private Tween rise;

	private Tween spotFade;

	private bool isWaitingToArrive;

	private Action m_OnRising;

	private TicketScanner TicketScanner
	{
		get
		{
			if ((bool)ticketScanner)
			{
				return ticketScanner;
			}
			return ticketScanner = GetComponent<TicketScanner>();
		}
	}

	private bool IsBought
	{
		get
		{
			//IL_00d5: Expected I4, but got Obj
			//IL_00b1: Invalid comparison between F4 and I4
			TicketScanner ticketScanner = ((!this.ticketScanner) ? (this.ticketScanner = GetComponent<TicketScanner>()) : this.ticketScanner);
			if ((object)ticketScanner != null && upgradesService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800155F0");
				bool flag = 1f < (float)ticketScanner.MachineNumber__BackingField;
				return !flag;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private bool IsRising
	{
		get
		{
			if (rise == null)
			{
				return false;
			}
			return TweenExtensions.IsActive(rise);
		}
	}

	public event Action OnRising
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnRising;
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
				bool flag3 = (object)obj == this.m_OnRising;
				Delegate obj4;
				if ((object)obj == this.m_OnRising)
				{
					this.m_OnRising = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnRising;
				}
				object obj5 = this + 120;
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
			Delegate obj = this.m_OnRising;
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
				bool flag3 = (object)obj == this.m_OnRising;
				Delegate obj4;
				if ((object)obj == this.m_OnRising)
				{
					this.m_OnRising = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnRising;
				}
				object obj5 = this + 120;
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

	private unsafe void Construct(IUpgradesService upgradesService, ICameraService cameraService)
	{
		this.upgradesService = upgradesService;
		this.cameraService = cameraService;
		Action<UpgradeRank> action = ArriveOnceBought;
		action._002Ector((object)this, (IntPtr)(nint)__ldftn(TicketScannerArrival.ArriveOnceBought));
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		if (IsBought)
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: true);
		}
	}

	private void Awake()
	{
		//IL_002b: Expected VT, but got F4
		Transform transform = base.transform;
		Vector3 position = transform.position;
		placePosition = (Vector3)position.x;
		_ = position.z;
		float intensity = spotLight.intensity;
		spotIntensity = intensity;
	}

	private void Start()
	{
		if (IsBought)
		{
			if (rise == null || !TweenExtensions.IsActive(rise))
			{
				if (spotFade != null)
				{
					TweenExtensions.Kill(spotFade);
				}
				spotLight.intensity = spotIntensity;
				spotLight.enabled = true;
			}
		}
		else
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		if (rise != null)
		{
			TweenExtensions.Kill(rise);
		}
		if (spotFade != null)
		{
			TweenExtensions.Kill(spotFade);
		}
		if (upgradesService != null)
		{
			Action<UpgradeRank> action = ArriveOnceBought;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void ArriveOnceBought(UpgradeRank rank)
	{
		//IL_0031: Invalid comparison between VT and I4
		if ((bool)this)
		{
			if (rank == (UpgradeRank)(object)5)
			{
				GameObject gameObject = base.gameObject;
				bool activeSelf = gameObject.activeSelf;
				if (!activeSelf && isWaitingToArrive == activeSelf && IsBought)
				{
					CancellationToken cancellationTokenOnDestroy = UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(this);
					AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
					_003CArriveInSightAsync_003Ed__27 stateMachine = default;
					asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
				}
			}
		}
		else
		{
			Action<UpgradeRank> action = ArriveOnceBought;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private UniTaskVoid ArriveInSightAsync(CancellationToken cancellationToken)
	{
		//IL_0018: Expected VT, but got I4
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = default;
		_003CArriveInSightAsync_003Ed__27 stateMachine = default;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return (UniTaskVoid)0;
	}

	private unsafe void Rise()
	{
		//IL_00a8: Expected VT, but got Ref
		//IL_00cf: Expected VT, but got Ref
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		if (spotFade != null)
		{
			TweenExtensions.Kill(spotFade);
		}
		spotLight.enabled = false;
		if (rise != null)
		{
			TweenExtensions.Kill(rise);
		}
		Transform transform = base.transform;
		Vector3 vector = default;
		transform.position = (Vector3)(&vector);
		Transform target = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOMove(target, (Vector3)(&vector), riseDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		TweenCallback tweenCallback = () =>
		{
			Action onRising = this.m_OnRising;
			if (this.m_OnRising != null)
			{
				IntPtr invoke_impl = ((Delegate)onRising).invoke_impl;
				IntPtr method = ((Delegate)onRising).method;
				IntPtr method_code = ((Delegate)onRising).method_code;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
			}
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A697A0");
		TweenCallback tweenCallback2 = FadeSpotIn;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
		GameObject gameObject2 = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		rise = tween;
	}

	private void SwitchSpotOn()
	{
		if (spotFade != null)
		{
			TweenExtensions.Kill(spotFade);
		}
		spotLight.intensity = spotIntensity;
		spotLight.enabled = true;
	}

	private void FadeSpotIn()
	{
		if (spotFade != null)
		{
			TweenExtensions.Kill(spotFade);
		}
		spotLight.intensity = 0f;
		spotLight.enabled = true;
		TweenerCore<float, float, FloatOptions> tweenerCore = ShortcutExtensions.DOIntensity(spotLight, spotIntensity, spotFadeDuration);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		spotFade = tween;
	}

	private bool _003CArriveInSightAsync_003Eb__27_0()
	{
		//IL_0022: Expected I4, but got Obj
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			bool result = default;
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void _003CRise_003Eb__28_0()
	{
		Action onRising = this.m_OnRising;
		if (this.m_OnRising != null)
		{
			IntPtr invoke_impl = ((Delegate)onRising).invoke_impl;
			IntPtr method = ((Delegate)onRising).method;
			IntPtr method_code = ((Delegate)onRising).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v12 @ rax_v1 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}
}
