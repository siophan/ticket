using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using Unity.Cinemachine;

namespace GameScripts.Cameras;

public class CameraShakesConfig : ConfigsContainerDictionary<CameraShakesConfig.ShakeConfig, CameraShakeId>
{
	[Serializable]
	public class ShakeConfig
	{
		public bool Enabled
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = true;

		public float Strength
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = 0.15f;

		public float Cooldown
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = 0.1f;

		public bool IgnoreTimeScale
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

		public CinemachineImpulseDefinition Impulse
		{
			get
			{
				return field;
			}
			private set
			{
				field = value;
			}
		} = new CinemachineImpulseDefinition
		{
			ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump,
			ImpulseDuration = 0.18f,
			ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Dissipating,
			DissipationRate = 0.5f,
			DissipationDistance = 8f
		};

		public ShakeConfig()
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		}
	}

	public float Gain
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.02f;

	public unsafe CinemachineImpulseListener.ImpulseReaction Reaction
	{
		get
		{
			//IL_000f: Expected Obj, but got VT
			//IL_000a: Expected native int or pointer, but got VT
			//IL_0024: Expected F4, but got I
			//IL_001f: Expected native int or pointer, but got VT
			//IL_0034: Expected native int or pointer, but got VT
			CinemachineImpulseListener.ImpulseReaction impulseReaction = default;
			System.Runtime.CompilerServices.Unsafe.Write(&((CinemachineImpulseListener.ImpulseReaction*)(nint)impulseReaction)->m_SecondaryNoise, (NoiseSettings)field);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Cameras.CameraShakesConfig)+38]");
			((CinemachineImpulseListener.ImpulseReaction*)(nint)impulseReaction)->Duration = 0f;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Cameras.CameraShakesConfig)+48]");
			((CinemachineImpulseListener.ImpulseReaction*)(nint)impulseReaction)->m_Initialized = false;
			return impulseReaction;
		}
		private set
		{
			//IL_000f: Expected VT, but got Obj
			field = (CinemachineImpulseListener.ImpulseReaction)value.m_SecondaryNoise;
			_ = value.Duration;
			_ = value.m_Initialized;
		}
	}

	public float MaxOffset
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.05f;

	public float MaxAngle
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 2.5f;

	public float ReducedStrength
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.3f;

	private unsafe void OnValidate()
	{
		//IL_0016: Expected Obj, but got I
		//IL_0045: Expected Obj, but got Ref
		//IL_0064: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Cameras.CameraShakesConfig)+18]");
		Dictionary<CameraShakeId, ShakeConfig>.ValueCollection values = ((Dictionary<CameraShakeId, ShakeConfig>)0).Values;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
		object obj = default;
		object obj2 = default;
		object obj3 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
			if (obj != null)
			{
				bool flag = obj2 == null;
				CinemachineImpulseDefinition cinemachineImpulseDefinition = (CinemachineImpulseDefinition)(&obj3);
				if (flag)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ stack_-30+20]");
				((CinemachineImpulseDefinition)0).OnValidate();
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		throw new NullReferenceException();
	}

	public CameraShakesConfig()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
