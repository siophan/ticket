using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Cameras;

public class CameraAgent : MonoBehaviour
{
	private sealed class _003C_003CFinishBlendInstantly_003Eg__Action_007C28_0_003Ed : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CameraAgent _003C_003E4__this;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003C_003CFinishBlendInstantly_003Eg__Action_007C28_0_003Ed(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			//IL_0014: Expected I4, but got I8
			//IL_008e: Expected I4, but got I8
			//IL_0103: Expected I4, but got Obj
			//IL_00e4: Expected Obj, but got I
			object obj = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				_003C_003E1__state = -1;
				Func<bool> predicate = () =>
				{
					//IL_0041: Expected I4, but got Obj
					if ((object)_003C_003E4__this.cinemachineBrain == null)
					{
						NullReferenceException ex2 = new NullReferenceException();
						return (byte)(int)ex2 != 0;
					}
					return _003C_003E4__this.cinemachineBrain.IsBlending;
				};
				WaitUntil waitUntil = new WaitUntil(predicate);
				_003C_003E2__current = waitUntil;
				_003C_003E1__state = 1;
				return true;
			}
			if (_003C_003E1__state == 1)
			{
				_003C_003E1__state = -1;
				if ((object)_003C_003E4__this != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rbx_v1 (System.Object)+20]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rbx_v1 (System.Object)+20]");
						((CinemachineBrain)0).ActiveBlend = null;
						_ = 0;
						goto IL_00ef;
					}
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			goto IL_00ef;
			IL_00ef:
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			NotSupportedException ex = new NotSupportedException();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803200C0");
			throw ex;
		}
	}

	private CinemachineBrain cinemachineBrain;

	private DepthTextureMode depthTextureMode;

	private LayerMask occluders;

	private float occluderClearance;

	private Coroutine action;

	private Camera ownCamera;

	private CameraDepthOfField depthOfField;

	private CameraForeground foreground;

	public CameraOutline Outline
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public CameraOutline Highlight
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public Camera Camera
	{
		get
		{
			if ((bool)ownCamera)
			{
				return ownCamera;
			}
			return ownCamera = GetComponent<Camera>();
		}
	}

	public CinemachineBrain CinemachineBrain => cinemachineBrain;

	public CameraDepthOfField DepthOfField
	{
		get
		{
			if ((bool)depthOfField)
			{
				return depthOfField;
			}
			return depthOfField = GetComponent<CameraDepthOfField>();
		}
	}

	public CameraForeground Foreground
	{
		get
		{
			if ((bool)foreground)
			{
				return foreground;
			}
			return foreground = GetComponent<CameraForeground>();
		}
	}

	private void Awake()
	{
		Camera camera = Camera;
		camera.depthTextureMode = depthTextureMode;
	}

	public unsafe Vector3 GetCenterPoint(float forwardOffset)
	{
		//IL_006f: Expected VT, but got Obj
		//IL_0034: Expected VT, but got Ref
		//IL_0045: Expected native int or pointer, but got VT
		//IL_0057: Expected native int or pointer, but got VT
		Camera camera = Camera;
		if ((object)camera != null)
		{
			object obj = default;
			Vector3 vector = camera.ViewportToWorldPoint((Vector3)(&obj));
			Vector3 vector2 = default;
			((Vector3*)(nint)vector2)->x = vector.x;
			((Vector3*)(nint)vector2)->z = vector.z;
			return vector2;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public unsafe bool CanSee(Vector3 worldPoint)
	{
		//IL_0216: Expected I4, but got Obj
		//IL_0012: Expected VT, but got Ref
		//IL_0024: Invalid comparison between I4 and F4
		//IL_0049: Invalid comparison between I4 and F4
		//IL_00a5: Invalid comparison between Obj and F4
		//IL_024b: Expected I, but got Obj
		//IL_016d: Invalid comparison between I4 and F4
		//IL_01e3: Expected I4, but got VT
		//IL_01e3: Expected VT, but got Ref
		//IL_01e3: Expected VT, but got Ref
		Camera camera = Camera;
		if ((object)camera != null)
		{
			float num = default;
			Vector3 vector = camera.WorldToViewportPoint((Vector3)(&num));
			object obj = default;
			if (!(0f < vector.z) || 0f > vector.x || vector.x > 1f || 0 > (nint)obj || System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f))
			{
				return false;
			}
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				nint num2 = (nint)typeof(Math);
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtss2sd xmm6,xmm2\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v327 @ rcx_v10 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 <= (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				}
				else
				{
					double num3 = Math.Sqrt(0.0);
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm11,xmm0\"");
				float num4 = 0f - occluderClearance;
				if (!(0f < num4))
				{
					return true;
				}
				Transform transform2 = base.transform;
				if ((object)transform2 != null)
				{
					Vector3 position2 = transform2.position;
					object obj2 = default;
					QueryTriggerInteraction queryTriggerInteraction = default;
					bool flag = Physics.Raycast((Vector3)(&obj2), (Vector3)(&num), num4, (int)occluders, queryTriggerInteraction);
					return (byte)((flag ? 1u : 0u) ^ 1u) != 0;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public bool SetCurrentVirtualCameraPriority(int priority)
	{
		//IL_0096: Expected I4, but got Obj
		if ((object)cinemachineBrain != null)
		{
			ICinemachineCamera activeVirtualCamera = cinemachineBrain.ActiveVirtualCamera;
			if (activeVirtualCamera != null)
			{
				bool flag = (object)activeVirtualCamera.GetType() != typeof(CinemachineCamera);
				ICinemachineCamera cinemachineCamera = null;
				if (!flag)
				{
					cinemachineCamera = activeVirtualCamera;
				}
				if (cinemachineCamera != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182041120");
					return true;
				}
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public void FinishBlendInstantly()
	{
		if (action != null)
		{
			StopCoroutine(action);
		}
		_003C_003CFinishBlendInstantly_003Eg__Action_007C28_0_003Ed obj = new _003C_003CFinishBlendInstantly_003Eg__Action_007C28_0_003Ed(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		Coroutine coroutine = StartCoroutine(obj);
		action = coroutine;
	}

	private void SetCameraDepthTextureMode()
	{
		Camera camera = Camera;
		camera.depthTextureMode = depthTextureMode;
	}

	public CameraAgent()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804587D0");
		LayerMask layerMask = default;
		occluders = layerMask;
		occluderClearance = 0.6f;
		base._002Ector();
	}

	private IEnumerator _003CFinishBlendInstantly_003Eg__Action_007C28_0()
	{
		_003C_003CFinishBlendInstantly_003Eg__Action_007C28_0_003Ed obj = new _003C_003CFinishBlendInstantly_003Eg__Action_007C28_0_003Ed(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		return obj;
	}

	private bool _003CFinishBlendInstantly_003Eb__28_1()
	{
		//IL_0041: Expected I4, but got Obj
		if ((object)cinemachineBrain != null)
		{
			return cinemachineBrain.IsBlending;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
