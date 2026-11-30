using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2ILInjected;
using DG.Tweening;
using UnityEngine;

namespace GameScripts.Effects;

public class Fireworks : MonoBehaviour
{
	[Serializable]
	public struct Vector2Random
	{
		public float xMin;

		public float xMax;

		public float yMin;

		public float yMax;
	}

	private sealed class _003CFireworksCor_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Fireworks _003C_003E4__this;

		public int count;

		private int _003CcurrentCount_003E5__2;

		object IEnumerator<object>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CFireworksCor_003Ed__20(int _003C_003E1__state)
		{
			((IDisposable)this).Dispose();
			this._003C_003E1__state = _003C_003E1__state;
		}

		void IDisposable.Dispose()
		{
		}

		private unsafe bool MoveNext()
		{
			//IL_0058: Expected I4, but got I8
			//IL_02f7: Expected I4, but got Obj
			//IL_00b8: Expected Obj, but got I
			//IL_016c: Expected Obj, but got I
			//IL_01a1: Expected Obj, but got I4
			//IL_01c3: Expected F4, but got I
			//IL_012a: Expected Obj, but got I
			//IL_021a: Expected Obj, but got I
			//IL_0304: Expected VT, but got Ref
			//IL_022c: Expected VT, but got Ref
			//IL_0262: Expected Obj, but got I
			//IL_028d: Expected F4, but got I
			Component component = _003C_003E4__this;
			if (_003C_003E1__state == 0)
			{
				_003CcurrentCount_003E5__2 = _003C_003E1__state;
			}
			else if (_003C_003E1__state != 1)
			{
				goto IL_02b7;
			}
			bool flag = count == 0;
			_003C_003E1__state = -1;
			if (!flag && _003CcurrentCount_003E5__2 >= count)
			{
				goto IL_02b7;
			}
			Camera camera;
			float num2;
			if ((object)_003C_003E4__this != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+38]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+38]");
				if ((nint)0 != 0)
				{
					int num = _003CcurrentCount_003E5__2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v236 @ rax_v8+18]");
					float num3 = default;
					if ((nint)num >= (nint)0)
					{
						float value = UnityEngine.Random.value;
						float value2 = UnityEngine.Random.value;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+28]");
						camera = (Camera)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+28]");
						if ((nint)0 != 0)
						{
							num2 = num3;
							goto IL_02f7;
						}
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+38]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+38]");
						if ((nint)0 != 0)
						{
							object obj3 = _003CcurrentCount_003E5__2 + 2;
							object obj4 = obj3 + obj3;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v282 @ rcx_v11+v279 @ rax_v22*8]");
							float num4 = UnityEngine.Random.Range(0f, num3);
							float num5 = UnityEngine.Random.Range(num3, num3);
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+28]");
							if ((nint)0 != 0)
							{
								num2 = num3;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+28]");
								camera = (Camera)0;
								goto IL_02f7;
							}
						}
					}
				}
			}
			goto IL_02e9;
			IL_02e9:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_02b7:
			return false;
			IL_02f7:
			Vector3 vector = camera.ViewportToWorldPoint((Vector3)(&num2));
			Transform transform = _003C_003E4__this.transform;
			if ((object)transform != null)
			{
				transform.position = (Vector3)(&num2);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+60]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+60]");
					((ParticleSystem)0).Play();
					int num6 = _003CcurrentCount_003E5__2 + 1;
					_003CcurrentCount_003E5__2 = num6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v30 @ rbx_v1 (UnityEngine.Component)+20]");
					WaitForSecondsRealtime waitForSecondsRealtime = new WaitForSecondsRealtime(0f);
					_003C_003E2__current = waitForSecondsRealtime;
					_003C_003E1__state = 1;
					return true;
				}
			}
			goto IL_02e9;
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

	private float delay;

	private Camera camera;

	private float distanceFromCamera;

	private Vector2Random[] optinalRules;

	private int count;

	private Vector2 viewportScale;

	private Vector2 viewportOffset;

	private float worldRadius;

	private Coroutine fireworksCor;

	private ParticleSystem fireworksPS;

	private Vector3 initialPosition;

	private Action m_OnPlay;

	public event Action OnPlay
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPlay;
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
				bool flag3 = (object)obj == this.m_OnPlay;
				Delegate obj4;
				if ((object)obj == this.m_OnPlay)
				{
					this.m_OnPlay = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPlay;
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
			Delegate obj = this.m_OnPlay;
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
				bool flag3 = (object)obj == this.m_OnPlay;
				Delegate obj4;
				if ((object)obj == this.m_OnPlay)
				{
					this.m_OnPlay = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPlay;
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

	private void Awake()
	{
		//IL_0021: Expected VT, but got F4
		Transform transform = base.transform;
		Vector3 position = transform.position;
		initialPosition = (Vector3)position.x;
		_ = position.z;
		ParticleSystem component = GetComponent<ParticleSystem>();
		fireworksPS = component;
	}

	public void Initialize(Camera camera)
	{
		this.camera = camera;
	}

	public void StartFireworks()
	{
		if (fireworksCor != null)
		{
			StopCoroutine(fireworksCor);
		}
		_003CFireworksCor_003Ed__20 obj = new _003CFireworksCor_003Ed__20(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		obj.count = count;
		Coroutine coroutine = StartCoroutine(obj);
		fireworksCor = coroutine;
	}

	public unsafe void StartFireworksWorld()
	{
		//IL_0094: Expected I4, but got I8
		EntityId entityId = fireworksPS.GetEntityId();
		EntityId entityId2 = default;
		string targetOrId = entityId2.ToString();
		int num = DOTween.Kill(targetOrId);
		Sequence sequence = DOTween.Sequence();
		EntityId entityId3 = fireworksPS.GetEntityId();
		string text = entityId2.ToString();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1B0");
		bool flag = count == 0;
		int num2 = -1;
		if (!flag)
		{
			num2 = count;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A4A0");
		TweenCallback callback = () =>
		{
			//IL_002b: Expected VT, but got Ref
			Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
			Transform transform = base.transform;
			Vector3 vector = default;
			transform.position = (Vector3)(&vector);
			fireworksPS.Play();
		};
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.AppendCallback(s2, callback);
		Sequence sequence2 = TweenSettingsExtensions.AppendInterval(s, delay);
		Action onPlay = this.m_OnPlay;
		if (this.m_OnPlay != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v185.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public void StopFireworks()
	{
		if (fireworksCor != null)
		{
			StopCoroutine(fireworksCor);
		}
		EntityId entityId = fireworksPS.GetEntityId();
		EntityId entityId2 = default;
		string targetOrId = entityId2.ToString();
		int num = DOTween.Kill(targetOrId);
	}

	public void StopFireworksNow()
	{
		if (fireworksCor != null)
		{
			StopCoroutine(fireworksCor);
		}
		EntityId entityId = fireworksPS.GetEntityId();
		EntityId entityId2 = default;
		string targetOrId = entityId2.ToString();
		int num = DOTween.Kill(targetOrId);
		fireworksPS.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
	}

	private IEnumerator FireworksCor(int count)
	{
		_003CFireworksCor_003Ed__20 obj = new _003CFireworksCor_003Ed__20(0);
		obj._003C_003E1__state = 0;
		obj._003C_003E4__this = this;
		obj.count = count;
		return obj;
	}

	public unsafe void PlayAtViewportPosition(Vector2Random viewportPosition)
	{
		//IL_004a: Expected VT, but got Ref
		//IL_006b: Expected VT, but got Ref
		float num = UnityEngine.Random.Range(viewportPosition.xMin, viewportPosition.xMax);
		float num2 = UnityEngine.Random.Range(viewportPosition.yMin, viewportPosition.yMax);
		float num3 = default;
		Vector3 vector = camera.ViewportToWorldPoint((Vector3)(&num3));
		Transform transform = base.transform;
		transform.position = (Vector3)(&num3);
		fireworksPS.Play();
	}

	public unsafe void PlayRandom()
	{
		//IL_0026: Expected VT, but got Ref
		//IL_0047: Expected VT, but got Ref
		float value = UnityEngine.Random.value;
		float value2 = UnityEngine.Random.value;
		float num = default;
		Vector3 vector = camera.ViewportToWorldPoint((Vector3)(&num));
		Transform transform = base.transform;
		transform.position = (Vector3)(&num);
		fireworksPS.Play();
	}

	public Fireworks()
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_003d: Expected VT, but got I
		//IL_004b: Expected I, but got Obj
		//IL_005b: Expected Obj, but got I
		//IL_0072: Expected VT, but got Obj
		nint num = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v2+C]");
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rax_v2+8]");
		viewportScale = (Vector2)0;
		nint num2 = (nint)typeof(Vector2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v6 @ rax_v4 (Il2CppClass<UnityEngine.Vector2>)+98]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v7 @ rax_v5+4]");
		_ = 0;
		viewportOffset = (Vector2)obj2;
		worldRadius = 2f;
		base._002Ector();
	}

	private unsafe void _003CStartFireworksWorld_003Eg__Play_007C17_0()
	{
		//IL_002b: Expected VT, but got Ref
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		Transform transform = base.transform;
		Vector3 vector = default;
		transform.position = (Vector3)(&vector);
		fireworksPS.Play();
	}
}
