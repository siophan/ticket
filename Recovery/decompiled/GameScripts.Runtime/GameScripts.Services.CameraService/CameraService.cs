using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.TimeService;
using Unity.Cinemachine;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace GameScripts.Services.CameraService;

public class CameraService : ICameraService, IService, IInjectable
{
	private readonly Dictionary<VirtualCameraId, VirtualCamera> virtualCameras;

	private readonly Dictionary<CameraShakeId, float> nextShakeTimes;

	private readonly HashSet<object> viewCovers;

	private CameraShakesConfig shakesConfig;

	private ITimeService timeService;

	private CameraShakeListener shakeListener;

	private CameraAgent MainCamera__BackingField;

	private Camera UICamera__BackingField;

	public CameraAgent MainCamera
	{
		get
		{
			return MainCamera__BackingField;
		}
		private set
		{
			MainCamera__BackingField = value;
		}
	}

	public Camera UICamera
	{
		get
		{
			return UICamera__BackingField;
		}
		private set
		{
			UICamera__BackingField = value;
		}
	}

	public bool IsViewCovered
	{
		get
		{
			//IL_00c2: Expected I4, but got Obj
			HashSet<object> hashSet = viewCovers;
			if (viewCovers != null)
			{
				int num = hashSet._count ^ hashSet._count;
				int num2 = hashSet._count & num;
				bool flag = num2 < 0;
				bool flag2 = hashSet._count < 0;
				bool flag3 = hashSet._count == 0;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Construct(IConfigsProvider configsProvider, ITimeService timeService)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00fd: Expected Obj, but got I
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+v66 @ rax_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+8+v121 @ rdx_v9*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdi_v1 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v3+8]");
		CameraShakesConfig config = ((IConfigsProvider)0).GetConfig<CameraShakesConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v138 @ rax_v4 (GameScripts.Cameras.CameraShakesConfig)+8] (should have been resolved before IL gen)");
		CameraShakesConfig cameraShakesConfig = default;
		shakesConfig = cameraShakesConfig;
		this.timeService = timeService;
	}

	public void Initialize()
	{
		Camera main = Camera.main;
		CameraAgent component = main.GetComponent<CameraAgent>();
		MainCamera__BackingField = component;
		Transform transform = MainCamera__BackingField.transform;
		Transform child = transform.GetChild(0);
		Camera component2 = child.GetComponent<Camera>();
		UICamera__BackingField = component2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1816A5440");
	}

	public unsafe void PlayShake(CameraShakeId moment)
	{
		//IL_002f: Expected VT, but got Ref
		Transform transform = MainCamera__BackingField.transform;
		Vector3 position = transform.position;
		object obj = default;
		PlayShake(moment, (Vector3)(&obj));
	}

	public unsafe void PlayShake(CameraShakeId moment, Vector3 position)
	{
		//IL_0070: Invalid comparison between I4 and F4
		//IL_00ac: Expected Obj, but got I4
		//IL_0322: Expected I, but got Obj
		//IL_02cc: Expected VT, but got Ref
		//IL_0131: Expected F8, but got I4
		if (moment == CameraShakeId.None || !(shakeListener != null))
		{
			return;
		}
		CameraShakesConfig.ShakeConfig config = shakesConfig.GetConfig(moment);
		if (!config.Enabled__BackingField || !(0f < config.Strength__BackingField))
		{
			return;
		}
		CinemachineImpulseDefinition cinemachineImpulseDefinition = config.Impulse__BackingField;
		object obj = cinemachineImpulseDefinition.ImpulseType - 1;
		float x = default;
		if ((nint)obj <= 1)
		{
			Transform transform = MainCamera__BackingField.transform;
			Vector3 position2 = transform.position;
			float num = position2.x - position.x;
			object obj3 = default;
			object obj4 = default;
			object obj2 = obj3 - obj4;
			nint num2 = (nint)typeof(Math);
			float num3 = position2.z - position.z;
			float num4 = num * num;
			object obj5 = obj2 * obj2;
			float num5 = num3 * num3;
			float num6 = num4 + (float)obj5;
			float num7 = num6 + num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v446 @ rcx_v21 (Il2CppClass<System.Math>)+DC]");
			double num8;
			if ((nint)0 <= (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
				num8 = 0.0;
			}
			else
			{
				num8 = Math.Sqrt(num7);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
			bool flag = !(num8 < (double)cinemachineImpulseDefinition.DissipationDistance);
			x = position.x;
			if (flag)
			{
				return;
			}
		}
		float num9;
		if (!config.IgnoreTimeScale__BackingField)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj6 = default;
			if (obj6 != null)
			{
				return;
			}
			HashSet<object> hashSet = viewCovers;
			if (hashSet._count > 0)
			{
				return;
			}
			if (!config.IgnoreTimeScale__BackingField)
			{
				num9 = Time.time;
				goto IL_0241;
			}
		}
		num9 = Time.unscaledTime;
		goto IL_0241;
		IL_0241:
		if (!nextShakeTimes.TryGetValue(moment, out var value) || !(value > num9))
		{
			float value2 = num9 + config.Cooldown__BackingField;
			((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, float>)(object)nextShakeTimes).set_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)moment, value2);
			shakeListener.Play(config, (Vector3)(&x));
		}
	}

	public void CoverView(object source)
	{
		bool flag = viewCovers.Add(source);
	}

	public void UncoverView(object source)
	{
		bool flag = ((HashSet<System.__Canon>)(object)viewCovers).Remove((System.__Canon)source);
	}

	public void AddShakeListener(CameraShakeListener listener)
	{
		shakeListener = listener;
	}

	public void RemoveShakeListener(CameraShakeListener listener)
	{
		if (shakeListener == listener)
		{
			shakeListener = null;
		}
	}

	private bool IsOutOfReach(CinemachineImpulseDefinition impulse, Vector3 position)
	{
		//IL_0147: Expected I4, but got Obj
		//IL_0030: Expected Obj, but got I4
		//IL_017b: Expected I, but got Obj
		//IL_00f5: Expected F8, but got I4
		if (impulse != null)
		{
			object obj = impulse.ImpulseType - 1;
			if ((nint)obj > 1)
			{
				return false;
			}
			if ((object)MainCamera__BackingField != null)
			{
				Transform transform = MainCamera__BackingField.transform;
				if ((object)transform != null)
				{
					Vector3 position2 = transform.position;
					float num = position2.x - position.x;
					object obj3 = default;
					object obj4 = default;
					object obj2 = obj3 - obj4;
					nint num2 = (nint)typeof(Math);
					float num3 = position2.z - position.z;
					float num4 = num * num;
					object obj5 = obj2 * obj2;
					float num5 = num3 * num3;
					float num6 = num4 + (float)obj5;
					float num7 = num6 + num5;
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"ucomisd xmm0,xmm6\"");
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v113 @ rcx_v5 (Il2CppClass<System.Math>)+DC]");
					double num8;
					if ((nint)0 <= (nint)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"sqrtpd xmm0,xmm6\"");
						num8 = 0.0;
					}
					else
					{
						num8 = Math.Sqrt(num7);
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvtsd2ss xmm0,xmm0\"");
					bool flag = num8 < (double)impulse.DissipationDistance;
					return !flag;
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	public VirtualCamera GetVirtualCamera(VirtualCameraId id)
	{
		if (virtualCameras != null)
		{
			return (VirtualCamera)(object)((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)virtualCameras).get_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id);
		}
		return (VirtualCamera)(object)new NullReferenceException();
	}

	public VirtualCamera TryGetVirtualCamera(VirtualCameraId id)
	{
		return (VirtualCamera)(object)CollectionExtensions.GetValueOrDefault((IReadOnlyDictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)virtualCameras, (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)id);
	}

	public void AddVirtualCamera(VirtualCamera virtualCamera)
	{
		//IL_0099: Expected I4, but got Obj
		if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)virtualCameras).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)virtualCamera.Id__BackingField, out System.__Canon value) && (UnityEngine.Object)(object)value != null && (UnityEngine.Object)(object)value != virtualCamera)
		{
			object obj = default;
			object arg = (VirtualCameraId)obj;
			string name = ((UnityEngine.Object)(object)value).name;
			string name2 = virtualCamera.name;
			string message = $"CameraService already holds a virtual camera for {arg}; replacing {name} with {name2}.";
			Debug.LogError(message, virtualCamera);
		}
		((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)virtualCameras).set_Item((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)virtualCamera.Id__BackingField, (System.__Canon)(object)virtualCamera);
	}

	public void RemoveVirtualCamera(VirtualCamera virtualCamera)
	{
		if (((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)virtualCameras).TryGetValue((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)virtualCamera.Id__BackingField, out System.__Canon value) && (UnityEngine.Object)(object)value == virtualCamera)
		{
			bool flag = ((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, System.__Canon>)(object)virtualCameras).Remove((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)virtualCamera.Id__BackingField);
		}
	}

	public void SelectVirtualCamera(VirtualCamera virtualCamera)
	{
		//IL_0077: Expected Obj, but got I4
		//IL_00b0: Expected Obj, but got I4
		if ((object)MainCamera__BackingField != null)
		{
			bool flag = MainCamera__BackingField.SetCurrentVirtualCameraPriority(4);
			if (virtualCameras != null)
			{
				Dictionary<VirtualCameraId, VirtualCamera>.ValueCollection values = virtualCameras.Values;
				if (values != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
					object obj = 0;
					object obj2 = default;
					VirtualCamera virtualCamera2 = default;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
						if (obj2 == null)
						{
							break;
						}
						if ((object)virtualCamera2 != null)
						{
							virtualCamera2.SetPriority(0);
							obj = 0;
							continue;
						}
						throw new NullReferenceException();
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
					if ((object)virtualCamera != null)
					{
						virtualCamera.SetPriority(1);
						return;
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	public void SelectVirtualCamera(VirtualCameraId cameraId)
	{
		//IL_002c: Expected Obj, but got I4
		//IL_0060: Expected Obj, but got I4
		//IL_0085: Expected Obj, but got I4
		Dictionary<VirtualCameraId, VirtualCamera>.ValueCollection values = virtualCameras.Values;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BAF2A0");
		object obj = 0;
		object obj2 = default;
		VirtualCamera virtualCamera = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @181724D80");
			if (obj2 != null)
			{
				if ((object)virtualCamera == null)
				{
					break;
				}
				object obj3 = virtualCamera.Id__BackingField - cameraId;
				bool priority = obj3 == null;
				virtualCamera.SetPriority(priority ? 1 : 0);
				obj = 0;
				continue;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
			return;
		}
		throw new NullReferenceException();
	}

	public CameraService()
	{
		Dictionary<VirtualCameraId, VirtualCamera> dictionary = new Dictionary<VirtualCameraId, VirtualCamera>();
		virtualCameras = dictionary;
		Dictionary<CameraShakeId, float> dictionary2 = new Dictionary<CameraShakeId, float>();
		nextShakeTimes = dictionary2;
		HashSet<object> hashSet = (HashSet<object>)(object)new HashSet<System.__Canon>();
		viewCovers = hashSet;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
