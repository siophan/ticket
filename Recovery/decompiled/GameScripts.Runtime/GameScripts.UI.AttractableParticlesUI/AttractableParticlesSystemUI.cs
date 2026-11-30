using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.CameraService;
using GameScripts.Services.VibrationsService;
using UnityEngine;

namespace GameScripts.UI.AttractableParticlesUI;

public class AttractableParticlesSystemUI : MonoBehaviour, IInjectable
{
	[Serializable]
	private class Flight
	{
		private float Scale__BackingField = 1f;

		private Vector2 BurstRadius__BackingField = (Vector2)1119092736;

		private float BurstTilt__BackingField;

		private float BurstDuration__BackingField;

		private float LaunchSpread__BackingField;

		private Vector2 Duration__BackingField;

		private Vector2 Bend__BackingField;

		private float WindUp__BackingField;

		private bool Rumbles__BackingField;

		public float Scale
		{
			get
			{
				return Scale__BackingField;
			}
			private set
			{
				Scale__BackingField = value;
			}
		}

		public Vector2 BurstRadius
		{
			get
			{
				Vector2 result = default;
				return result;
			}
			private set
			{
				BurstRadius__BackingField = value;
			}
		}

		public float BurstTilt
		{
			get
			{
				return BurstTilt__BackingField;
			}
			private set
			{
				BurstTilt__BackingField = value;
			}
		}

		public float BurstDuration
		{
			get
			{
				return BurstDuration__BackingField;
			}
			private set
			{
				BurstDuration__BackingField = value;
			}
		}

		public float LaunchSpread
		{
			get
			{
				return LaunchSpread__BackingField;
			}
			private set
			{
				LaunchSpread__BackingField = value;
			}
		}

		public Vector2 Duration
		{
			get
			{
				Vector2 result = default;
				return result;
			}
			private set
			{
				Duration__BackingField = value;
			}
		}

		public Vector2 Bend
		{
			get
			{
				Vector2 result = default;
				return result;
			}
			private set
			{
				Bend__BackingField = value;
			}
		}

		public float WindUp
		{
			get
			{
				return WindUp__BackingField;
			}
			private set
			{
				WindUp__BackingField = value;
			}
		}

		public bool Rumbles
		{
			get
			{
				return Rumbles__BackingField;
			}
			private set
			{
				Rumbles__BackingField = value;
			}
		}

		public Flight()
		{
			//IL_0016: Expected VT, but got I4
			//IL_0048: Expected VT, but got I4
			//IL_0059: Expected VT, but got I4
			_ = 1133903872;
			BurstTilt__BackingField = 30f;
			BurstDuration__BackingField = 0.3f;
			LaunchSpread__BackingField = 0.35f;
			Duration__BackingField = (Vector2)1055286886;
			_ = 1059481190;
			Bend__BackingField = (Vector2)1036831949;
			_ = 1051931443;
			WindUp__BackingField = 1.2f;
			Rumbles__BackingField = true;
			base._002Ector();
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public AttractableParticlesSystemUI _003C_003E4__this;

		public int landedCount;

		public int amount;

		public Flight flight;

		public Action onComplete;

		internal void _003CLaunch_003Eg__OnLanded_007C0()
		{
			AttractableParticlesSystemUI attractableParticlesSystemUI = _003C_003E4__this;
			Action onParticleAttracted = attractableParticlesSystemUI.m_OnParticleAttracted;
			if (attractableParticlesSystemUI.m_OnParticleAttracted != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v19.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			if (++landedCount == amount)
			{
				AttractableParticlesSystemUI attractableParticlesSystemUI2 = _003C_003E4__this;
				Flight flight = this.flight;
				Action action = onComplete;
				if (attractableParticlesSystemUI2.useVibrations && flight.Rumbles__BackingField)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
				}
				if (onComplete != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v92.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
				}
				Action onCompleted = attractableParticlesSystemUI2.m_OnCompleted;
				if (attractableParticlesSystemUI2.m_OnCompleted != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v148.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
				}
			}
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public AttractableParticlesSystemUI _003C_003E4__this;

		public RectTransform particleTransform;

		public Flight flight;

		public Vector2 burstPoint;

		public float launchTilt;

		public float bend;

		public AttractableParticleUI particle;

		public Action onLanded;

		internal void _003CLaunchParticle_003Eb__0(float progress)
		{
			Flight flight = this.flight;
			Vector2 launchPoint = default;
			float num = default;
			float num2 = default;
			float progress2 = default;
			_003C_003E4__this.FollowFlight(particleTransform, flight.Scale__BackingField, launchPoint, num, num2, progress2);
		}

		internal void _003CLaunchParticle_003Eb__1()
		{
			_003C_003E4__this.DeactivateParticle(particle);
			Action action = onLanded;
			IntPtr invoke_impl = ((Delegate)action).invoke_impl;
			IntPtr method = ((Delegate)action).method;
			IntPtr method_code = ((Delegate)action).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v52 @ rax_v4 (System.IntPtr) (should have been resolved before IL gen)");
			/*Error: End of method reached without returning.*/;
		}
	}

	private RectTransform attractor;

	private AttractableParticleUI particlePrefab;

	private RectTransform container;

	private Sprite[] sprites;

	private int poolSize = 64;

	private int splashParticlesDefaultAmount = 20;

	private bool useVibrations;

	private Flight inSightFlight;

	private int outOfSightAmount;

	private Vector2 outOfSightOrigin;

	private Flight outOfSightFlight;

	private readonly List<AttractableParticleUI> pooledParticles;

	private readonly List<AttractableParticleUI> activeParticles;

	private ICameraService cameraService;

	private IVibrationsService vibrationsService;

	private Action m_OnCompleted;

	private Action m_OnParticleAttracted;

	public event Action OnCompleted
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnCompleted;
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
				bool flag3 = (object)obj == this.m_OnCompleted;
				Delegate obj4;
				if ((object)obj == this.m_OnCompleted)
				{
					this.m_OnCompleted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnCompleted;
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
			Delegate obj = this.m_OnCompleted;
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
				bool flag3 = (object)obj == this.m_OnCompleted;
				Delegate obj4;
				if ((object)obj == this.m_OnCompleted)
				{
					this.m_OnCompleted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnCompleted;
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

	public event Action OnParticleAttracted
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnParticleAttracted;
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
				bool flag3 = (object)obj == this.m_OnParticleAttracted;
				Delegate obj4;
				if ((object)obj == this.m_OnParticleAttracted)
				{
					this.m_OnParticleAttracted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnParticleAttracted;
				}
				object obj5 = this + 152;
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
			Delegate obj = this.m_OnParticleAttracted;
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
				bool flag3 = (object)obj == this.m_OnParticleAttracted;
				Delegate obj4;
				if ((object)obj == this.m_OnParticleAttracted)
				{
					this.m_OnParticleAttracted = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnParticleAttracted;
				}
				object obj5 = this + 152;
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

	private void Construct(ICameraService cameraService, IVibrationsService vibrationsService)
	{
		this.cameraService = cameraService;
		this.vibrationsService = vibrationsService;
	}

	private void Start()
	{
		//IL_0035: Expected Obj, but got I4
		List<AttractableParticleUI> list = pooledParticles;
		while (true)
		{
			List<AttractableParticleUI> list2 = activeParticles;
			object obj = list2._size + list._size;
			if ((nint)obj < poolSize)
			{
				CreateParticle();
				list = pooledParticles;
				continue;
			}
			break;
		}
	}

	private void OnEnable()
	{
		Stop();
	}

	private void OnDisable()
	{
		Stop();
	}

	public unsafe void Play(Vector3 fromWorldPoint, Action onComplete = null)
	{
		//IL_0014: Expected VT, but got Ref
		object obj = default;
		Play((Vector3)(&obj), splashParticlesDefaultAmount, onComplete);
	}

	public unsafe void Play(Vector3 fromWorldPoint, int amount, Action onComplete = null)
	{
		//IL_004b: Expected VT, but got Ref
		//IL_009b: Expected VT, but got Ref
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		Vector2 vector2 = default;
		Action onComplete2 = default;
		if (obj == null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			CameraAgent cameraAgent = default;
			float num = default;
			if (cameraAgent.CanSee((Vector3)(&num)))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				CameraAgent cameraAgent2 = default;
				Camera camera = cameraAgent2.Camera;
				Vector3 vector = camera.WorldToScreenPoint((Vector3)(&num));
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Camera cam = default;
				bool flag = RectTransformUtility.ScreenPointToLocalPointInRectangle(container, vector2, cam, out var localPoint);
				Launch(inSightFlight, localPoint, amount, onComplete2);
				return;
			}
		}
		Vector2 attractorPoint = GetAttractorPoint();
		int amount2 = outOfSightAmount;
		if (amount < outOfSightAmount)
		{
			amount2 = amount;
		}
		Launch(outOfSightFlight, vector2, amount2, onComplete2);
	}

	public void Stop()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_0067: Expected Obj, but got I4
		List<AttractableParticleUI> list = activeParticles;
		bool flag = (nint)activeParticles < 0;
		object obj = list._size - 1;
		object obj2 = 0;
		if (flag)
		{
			return;
		}
		object targetOrId = default;
		AttractableParticleUI particle = default;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (obj2 == null)
			{
				obj2 = 1;
			}
			int num = DOTween.Kill(targetOrId);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			DeactivateParticle(particle);
			obj--;
		}
		while ((nint)activeParticles >= 0);
	}

	public void SetIcons(Sprite[] icons)
	{
		sprites = icons;
	}

	public void SetAttractor(RectTransform attractor)
	{
		this.attractor = attractor;
	}

	public void SetVibrations(bool vibrate)
	{
		useVibrations = vibrate;
	}

	private void Launch(Flight flight, Vector2 fromPoint, int amount, Action onComplete)
	{
		_003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals19 = new _003C_003Ec__DisplayClass32_0();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.amount = amount;
		CS_0024_003C_003E8__locals19.flight = flight;
		Action onComplete2 = default;
		CS_0024_003C_003E8__locals19.onComplete = onComplete2;
		if (CS_0024_003C_003E8__locals19.amount > 0)
		{
			CS_0024_003C_003E8__locals19.landedCount = 0;
			int num = 0;
			Vector2 fromPoint2 = default;
			float launchDelay = default;
			Action onLanded = default;
			for (int num2 = 0; num2 < CS_0024_003C_003E8__locals19.amount; num2 = num)
			{
				if (CS_0024_003C_003E8__locals19.amount > 1)
				{
				}
				AttractableParticleUI particle = TakeParticle();
				Action action = () =>
				{
					AttractableParticlesSystemUI attractableParticlesSystemUI = CS_0024_003C_003E8__locals19._003C_003E4__this;
					Action onParticleAttracted = attractableParticlesSystemUI.m_OnParticleAttracted;
					if (attractableParticlesSystemUI.m_OnParticleAttracted != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v19.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
					}
					if (++CS_0024_003C_003E8__locals19.landedCount == CS_0024_003C_003E8__locals19.amount)
					{
						AttractableParticlesSystemUI attractableParticlesSystemUI2 = CS_0024_003C_003E8__locals19._003C_003E4__this;
						Flight flight3 = CS_0024_003C_003E8__locals19.flight;
						Action onComplete4 = CS_0024_003C_003E8__locals19.onComplete;
						if (attractableParticlesSystemUI2.useVibrations && flight3.Rumbles__BackingField)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
						}
						if (CS_0024_003C_003E8__locals19.onComplete != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v92.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
						}
						Action onCompleted2 = attractableParticlesSystemUI2.m_OnCompleted;
						if (attractableParticlesSystemUI2.m_OnCompleted != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v148.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
						}
					}
				};
				LaunchParticle(particle, CS_0024_003C_003E8__locals19.flight, fromPoint2, launchDelay, onLanded);
				num++;
			}
		}
		else
		{
			Flight flight2 = CS_0024_003C_003E8__locals19.flight;
			Action onComplete3 = CS_0024_003C_003E8__locals19.onComplete;
			if (useVibrations && flight2.Rumbles__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
			if (CS_0024_003C_003E8__locals19.onComplete != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v111.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			Action onCompleted = this.m_OnCompleted;
			if (this.m_OnCompleted != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v317.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	private unsafe void LaunchParticle(AttractableParticleUI particle, Flight flight, Vector2 fromPoint, float launchDelay, Action onLanded)
	{
		//IL_00a8: Expected F4, but got I
		//IL_00a8: Expected F4, but got VT
		//IL_0102: Expected VT, but got F4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected F4, but got Unknown
		//IL_01eb: Expected VT, but got Ref
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected F4, but got Unknown
		//IL_0252: Expected VT, but got Ref
		//IL_026c: Expected VT, but got Ref
		//IL_02c1: Expected VT, but got Ref
		//IL_035b: Expected VT, but got Ref
		//IL_03b0: Expected F4, but got I
		//IL_03b0: Expected F4, but got VT
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals30 = new _003C_003Ec__DisplayClass33_0();
		CS_0024_003C_003E8__locals30._003C_003E4__this = this;
		CS_0024_003C_003E8__locals30.flight = flight;
		CS_0024_003C_003E8__locals30.particle = particle;
		Action onLanded2 = default;
		CS_0024_003C_003E8__locals30.onLanded = onLanded2;
		RectTransform rectTransform = CS_0024_003C_003E8__locals30.particle.RectTransform;
		CS_0024_003C_003E8__locals30.particleTransform = rectTransform;
		Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AE7860");
		Flight flight2 = CS_0024_003C_003E8__locals30.flight;
		Vector2 vector = flight2.BurstRadius__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ rcx_v14 (GameScripts.UI.AttractableParticlesUI.AttractableParticlesSystemUI+Flight)+18]");
		float num = UnityEngine.Random.Range((float)vector, 0f);
		Flight flight3 = CS_0024_003C_003E8__locals30.flight;
		object obj = default;
		float num2 = (float)obj * num;
		object obj2 = default;
		float num3 = (float)obj2 * num;
		float num4 = num2 + (float)fromPoint;
		object obj3 = default;
		float num5 = num3 + (float)obj3;
		CS_0024_003C_003E8__locals30.burstPoint = (Vector2)num4;
		float num6 = flight3.BurstTilt__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		float minInclusive = num6 ^ 0;
		float launchTilt = UnityEngine.Random.Range(minInclusive, flight3.BurstTilt__BackingField);
		CS_0024_003C_003E8__locals30.launchTilt = launchTilt;
		Vector2 launchPoint = default;
		float bend = ChooseBend(CS_0024_003C_003E8__locals30.flight, launchPoint);
		CS_0024_003C_003E8__locals30.bend = bend;
		Sprite[] array = sprites;
		if (array.Length != 0)
		{
			int num7 = UnityEngine.Random.Range(0, array.Length);
			CS_0024_003C_003E8__locals30.particle.SetSprite(array[num7]);
		}
		Vector3 euler = default;
		CS_0024_003C_003E8__locals30.particleTransform.localPosition = (Vector3)(&euler);
		Flight flight4 = CS_0024_003C_003E8__locals30.flight;
		float num8 = flight4.BurstTilt__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
		float minInclusive2 = num8 ^ 0;
		float num9 = UnityEngine.Random.Range(minInclusive2, flight4.BurstTilt__BackingField);
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
		CS_0024_003C_003E8__locals30.particleTransform.localRotation = (Quaternion)(&euler);
		float num10 = default;
		CS_0024_003C_003E8__locals30.particleTransform.localScale = (Vector3)(&num10);
		CS_0024_003C_003E8__locals30.particle.Activate();
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A7A0");
		float duration = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(CS_0024_003C_003E8__locals30.particleTransform, (Vector3)(&euler), duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Sequence s2 = default;
		Tween t = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		Flight flight5 = CS_0024_003C_003E8__locals30.flight;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore2 = ShortcutExtensions.DOScale(CS_0024_003C_003E8__locals30.particleTransform, flight5.Scale__BackingField, flight5.BurstDuration__BackingField);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t2 = default;
		Sequence s3 = TweenSettingsExtensions.Join(s, t2);
		Vector2 vector2 = default;
		TweenerCore<Quaternion, Vector3, QuaternionOptions> tweenerCore3 = ShortcutExtensions.DOLocalRotate(CS_0024_003C_003E8__locals30.particleTransform, (Vector3)(&vector2), duration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t3 = default;
		Sequence s4 = TweenSettingsExtensions.Join(s3, t3);
		Flight flight6 = CS_0024_003C_003E8__locals30.flight;
		Vector2 vector3 = flight6.Duration__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ rdx_v29 (GameScripts.UI.AttractableParticlesUI.AttractableParticlesSystemUI+Flight)+2C]");
		float duration2 = UnityEngine.Random.Range((float)vector3, 0f);
		TweenCallback<float> onVirtualUpdate = (float progress) =>
		{
			Flight flight8 = CS_0024_003C_003E8__locals30.flight;
			Vector2 launchPoint2 = default;
			float launchTilt2 = default;
			float bend2 = default;
			float progress2 = default;
			CS_0024_003C_003E8__locals30._003C_003E4__this.FollowFlight(CS_0024_003C_003E8__locals30.particleTransform, flight8.Scale__BackingField, launchPoint2, launchTilt2, bend2, progress2);
		};
		Tweener tweener = DOVirtual.Float(0f, 1f, duration2, onVirtualUpdate);
		Flight flight7 = CS_0024_003C_003E8__locals30.flight;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A090");
		Tween t4 = default;
		Sequence sequence2 = TweenSettingsExtensions.Append(s4, t4);
		TweenCallback tweenCallback = () =>
		{
			CS_0024_003C_003E8__locals30._003C_003E4__this.DeactivateParticle(CS_0024_003C_003E8__locals30.particle);
			Action onLanded3 = CS_0024_003C_003E8__locals30.onLanded;
			IntPtr invoke_impl = ((Delegate)onLanded3).invoke_impl;
			IntPtr method = ((Delegate)onLanded3).method;
			IntPtr method_code = ((Delegate)onLanded3).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v52 @ rax_v4 (System.IntPtr) (should have been resolved before IL gen)");
			/*Error: End of method reached without returning.*/;
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	private unsafe void FollowFlight(RectTransform particleTransform, float launchScale, Vector2 launchPoint, float launchTilt, float bend, float progress)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0052: Expected VT, but got Ref
		//IL_0137: Expected VT, but got Ref
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected VT, but got Unknown
		object obj2 = default;
		object obj = obj2 - 63;
		Vector2 attractorPoint = GetAttractorPoint();
		Vector2 vector = default;
		particleTransform.localPosition = (Vector3)(&vector);
		_ = attractor.rect.m_XMin;
		Vector3 lossyScale = attractor.lossyScale;
		Vector3 lossyScale2 = container.lossyScale;
		float num = lossyScale.x / lossyScale2.x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rbp_v1-71]");
		float num2 = 0f * num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ rbp_v1-6D]");
		float num3 = 0f * num;
		Rect rect = particleTransform.rect;
		object obj3 = default;
		float num4 = num2 / (float)obj3;
		float num5 = num3 / (float)obj3;
		if (!(num4 > num5))
		{
			particleTransform.localScale = (Vector3)(&vector);
			Vector3 euler = default;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(ref euler);
			Quaternion localRotation = (Quaternion)(obj - 121);
			_ = quaternion.x;
			particleTransform.localRotation = localRotation;
		}
	}

	private unsafe float ChooseBend(Flight flight, Vector2 launchPoint)
	{
		//IL_0050: Expected F4, but got I
		//IL_0050: Expected F4, but got VT
		//IL_0204: Expected Obj, but got VT
		//IL_0100: Expected VT, but got Ref
		//IL_0117: Expected VT, but got Ref
		//IL_012d: Invalid comparison between VT and F4
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected F4, but got Unknown
		//IL_015d: Invalid comparison between F4 and VT
		float num3;
		if (flight != null)
		{
			Vector2 vector = flight.Bend__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [flight @ rdx (GameScripts.UI.AttractableParticlesUI.AttractableParticlesSystemUI+Flight)+34]");
			float num = UnityEngine.Random.Range((float)vector, 0f);
			float value = UnityEngine.Random.value;
			float num2 = ((!(0.5f > value)) ? 1f : (-1f));
			num3 = num * num2;
			Vector2 attractorPoint = GetAttractorPoint();
			object obj = attractorPoint - launchPoint;
			float num4 = (float)obj * 0.5f;
			float num5 = num4 + (float)launchPoint;
			float num6 = (float)obj * num3;
			if (cameraService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				Camera camera = default;
				if ((object)camera != null)
				{
					Rect pixelRect = camera.pixelRect;
					if ((object)container != null)
					{
						float num7 = default;
						Vector3 vector2 = container.TransformPoint((Vector3)(&num7));
						Vector2 vector3 = RectTransformUtility.WorldToScreenPoint(camera, (Vector3)(&num7));
						if (vector3 >= (object)pixelRect.m_XMin)
						{
							object obj2 = default;
							float num8 = (float)obj2 + pixelRect.m_XMin;
							object obj3 = default;
							if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8) > System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref vector3) && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
							{
								object obj4 = obj2 + obj2;
								if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
								{
									goto IL_0256;
								}
							}
						}
						float num9 = num3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47B90]");
						num3 = num9 ^ 0;
						goto IL_0256;
					}
				}
			}
		}
		throw new NullReferenceException();
		IL_0256:
		return num3;
	}

	private static Vector2 GetBendPoint(Vector2 launchPoint, Vector2 landingPoint, float bend)
	{
		Vector2 result = default;
		return result;
	}

	private unsafe bool IsOnScreen(Vector2 containerPoint)
	{
		//IL_016a: Expected I4, but got Obj
		//IL_0067: Expected VT, but got Ref
		//IL_007e: Expected VT, but got Ref
		//IL_0094: Invalid comparison between VT and F4
		//IL_00c4: Invalid comparison between F4 and VT
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Camera camera = default;
			if ((object)camera != null)
			{
				Rect pixelRect = camera.pixelRect;
				if ((object)container != null)
				{
					float num = default;
					Vector3 vector = container.TransformPoint((Vector3)(&num));
					Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(camera, (Vector3)(&num));
					if (vector2 >= (object)pixelRect.m_XMin)
					{
						object obj = default;
						float num2 = (float)obj + pixelRect.m_XMin;
						object obj2 = default;
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2) > System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref vector2) && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
						{
							object obj3 = obj + obj;
							bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
							object obj4 = obj3 - obj2;
							bool flag2 = obj4 == null;
							bool flag3 = !flag;
							bool flag4 = !flag2;
							return flag4 & flag3;
						}
					}
					return false;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private unsafe Vector2 GetAttractorPoint()
	{
		//IL_0071: Expected VT, but got Obj
		//IL_0028: Expected VT, but got Ref
		//IL_005a: Expected VT, but got Ref
		if ((object)attractor != null)
		{
			Rect rect = attractor.rect;
			Vector2 vector2 = default;
			Vector3 vector = attractor.TransformPoint((Vector3)(&vector2));
			if ((object)container != null)
			{
				Vector3 vector3 = container.InverseTransformPoint((Vector3)(&vector2));
				Vector2 result = default;
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	private float GetLandingScale(RectTransform particleTransform)
	{
		if ((object)attractor != null)
		{
			Rect rect = attractor.rect;
			if ((object)attractor != null)
			{
				Vector3 lossyScale = attractor.lossyScale;
				if ((object)container != null)
				{
					Vector3 lossyScale2 = container.lossyScale;
					float num = lossyScale.x / lossyScale2.x;
					float num3 = default;
					float num2 = num * num3;
					float num4 = num * num3;
					if ((object)particleTransform != null)
					{
						Rect rect2 = particleTransform.rect;
						float num5 = num4 / num3;
						float num6 = num2 / num3;
						if (num5 > num6)
						{
							num5 = num6;
						}
						return num5;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private unsafe Vector2 ProjectIntoContainer(Vector3 worldPoint)
	{
		//IL_00c3: Expected VT, but got Obj
		//IL_0063: Expected VT, but got Ref
		if (cameraService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			CameraAgent cameraAgent = default;
			if ((object)cameraAgent != null)
			{
				Camera camera = cameraAgent.Camera;
				if ((object)camera != null)
				{
					object obj = default;
					Vector3 vector = camera.WorldToScreenPoint((Vector3)(&obj));
					if (cameraService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						Vector2 screenPoint = default;
						Camera cam = default;
						bool flag = RectTransformUtility.ScreenPointToLocalPointInRectangle(container, screenPoint, cam, out var localPoint);
						return localPoint;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	private void Complete(Flight flight, Action onComplete)
	{
		bool flag = !useVibrations;
		Action action = onComplete;
		if (!flag)
		{
			bool flag2 = !flight.Rumbles__BackingField;
			action = onComplete;
			if (!flag2)
			{
				action = (Action)(object)vibrationsService;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			}
		}
		if (onComplete != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: onComplete.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		Action onCompleted = this.m_OnCompleted;
		if (this.m_OnCompleted != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v120.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private void FillPool()
	{
		//IL_0026: Expected Obj, but got I4
		List<AttractableParticleUI> list = pooledParticles;
		int num = default;
		while (true)
		{
			List<AttractableParticleUI> list2 = activeParticles;
			object obj = list2._size + list._size;
			if ((nint)obj >= poolSize)
			{
				break;
			}
			AttractableParticleUI attractableParticleUI = AssetsProvider.Instantiate(particlePrefab, container);
			attractableParticleUI.Deactivate();
			List<System.__Canon> list3 = (List<System.__Canon>)(object)pooledParticles;
			int version = list3._version + 1;
			list3._version = version;
			System.__Canon[] items = list3._items;
			if (list3._size >= items.Length)
			{
				list3.AddWithResize((System.__Canon)(object)attractableParticleUI);
			}
			else
			{
				int size = list3._size + 1;
				list3._size = size;
				items[num] = (System.__Canon)(object)attractableParticleUI;
			}
			list = pooledParticles;
		}
	}

	private void CreateParticle()
	{
		AttractableParticleUI attractableParticleUI = AssetsProvider.Instantiate(particlePrefab, container);
		attractableParticleUI.Deactivate();
		List<System.__Canon> list = (List<System.__Canon>)(object)pooledParticles;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] items = list._items;
		if (list._size >= items.Length)
		{
			list.AddWithResize((System.__Canon)(object)attractableParticleUI);
			return;
		}
		int size = list._size + 1;
		list._size = size;
		int num = default;
		items[num] = (System.__Canon)(object)attractableParticleUI;
	}

	private AttractableParticleUI TakeParticle()
	{
		//IL_0057: Expected Obj, but got I4
		//IL_0083: Expected Obj, but got I4
		List<AttractableParticleUI> list = pooledParticles;
		if (list._size == 0)
		{
			CreateParticle();
		}
		List<AttractableParticleUI> list2 = pooledParticles;
		object obj = list2._size - 1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		List<AttractableParticleUI> list3 = pooledParticles;
		object obj2 = list3._size - 1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180CFE750");
		List<System.__Canon> list4 = (List<System.__Canon>)(object)activeParticles;
		int version = list4._version + 1;
		list4._version = version;
		System.__Canon[] items = list4._items;
		System.__Canon _Canon = default;
		if (list4._size >= items.Length)
		{
			list4.AddWithResize(_Canon);
			return (AttractableParticleUI)(object)_Canon;
		}
		int size = list4._size + 1;
		list4._size = size;
		if (list4._size < items.Length)
		{
			int num = default;
			items[num] = _Canon;
			return (AttractableParticleUI)(object)_Canon;
		}
		return (AttractableParticleUI)(object)new IndexOutOfRangeException();
	}

	private void DeactivateParticle(AttractableParticleUI particle)
	{
		if (particle.IsActive)
		{
			bool flag = ((List<System.__Canon>)(object)activeParticles).Remove((System.__Canon)(object)particle);
			List<System.__Canon> list = (List<System.__Canon>)(object)pooledParticles;
			int version = list._version + 1;
			list._version = version;
			System.__Canon[] items = list._items;
			if (list._size >= items.Length)
			{
				list.AddWithResize((System.__Canon)(object)particle);
			}
			else
			{
				int size = list._size + 1;
				list._size = size;
				int num = default;
				items[num] = (System.__Canon)(object)particle;
			}
			particle.Deactivate();
		}
	}

	private void SetRandomSprite(AttractableParticleUI particle)
	{
		Sprite[] array = sprites;
		if (array.Length != 0)
		{
			int num = UnityEngine.Random.Range(0, array.Length);
			particle.SetSprite(array[num]);
		}
	}

	public AttractableParticlesSystemUI()
	{
		//IL_014c: Expected VT, but got I4
		//IL_018a: Expected VT, but got I4
		//IL_019e: Expected VT, but got I4
		//IL_001b: Expected VT, but got I4
		//IL_004a: Expected VT, but got I4
		//IL_0088: Expected VT, but got I4
		//IL_009c: Expected VT, but got I4
		Flight flight = new Flight
		{
			Scale__BackingField = 1f,
			BurstRadius__BackingField = (Vector2)1119092736
		};
		_ = 1133903872;
		flight.BurstTilt__BackingField = 30f;
		flight.BurstDuration__BackingField = 0.3f;
		flight.LaunchSpread__BackingField = 0.35f;
		flight.Duration__BackingField = (Vector2)1055286886;
		_ = 1059481190;
		flight.Bend__BackingField = (Vector2)1036831949;
		_ = 1051931443;
		flight.WindUp__BackingField = 1.2f;
		flight.Rumbles__BackingField = true;
		inSightFlight = flight;
		outOfSightAmount = 3;
		outOfSightOrigin = (Vector2)1112539136;
		_ = 3265003520L;
		Flight flight2 = new Flight
		{
			Scale__BackingField = 1f,
			BurstRadius__BackingField = (Vector2)1119092736
		};
		_ = 1133903872;
		flight2.BurstTilt__BackingField = 30f;
		flight2.BurstDuration__BackingField = 0.3f;
		flight2.LaunchSpread__BackingField = 0.35f;
		flight2.Duration__BackingField = (Vector2)1055286886;
		_ = 1059481190;
		flight2.Bend__BackingField = (Vector2)1036831949;
		_ = 1051931443;
		flight2.WindUp__BackingField = 1.2f;
		flight2.Rumbles__BackingField = true;
		outOfSightFlight = flight2;
		pooledParticles = new List<AttractableParticleUI>();
		activeParticles = new List<AttractableParticleUI>();
		base._002Ector();
	}
}
