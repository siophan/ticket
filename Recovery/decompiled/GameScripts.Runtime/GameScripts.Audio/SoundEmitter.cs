using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameScripts.Audio;

public class SoundEmitter : MonoBehaviour, IInjectable
{
	private const float ReleaseDistanceFactor = 1.1f;

	private SoundId sound;

	private float fadeOutSeconds = 0.3f;

	private IAudioService audioService;

	private ICameraService cameraService;

	private SoundsConfig.SoundConfig config;

	private SoundHandle playback;

	private bool IsEmitting__BackingField;

	private bool IsListenerInRange__BackingField;

	public bool IsEmitting
	{
		get
		{
			return IsEmitting__BackingField;
		}
		private set
		{
			IsEmitting__BackingField = value;
		}
	}

	public bool IsListenerInRange
	{
		get
		{
			return IsListenerInRange__BackingField;
		}
		private set
		{
			IsListenerInRange__BackingField = value;
		}
	}

	private float FadeOutSeconds
	{
		get
		{
			//IL_0054: Expected F4, but got I4
			GameObject gameObject = base.gameObject;
			Scene scene = gameObject.scene;
			Scene scene2 = default;
			if (scene2.isLoaded)
			{
				return fadeOutSeconds;
			}
			return 0f;
		}
	}

	private void Construct(IAudioService audioService, IConfigsProvider configsProvider, ICameraService cameraService)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_010c: Expected Obj, but got I
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.audioService = audioService;
		this.cameraService = cameraService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v6+v73 @ rcx_v14*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v52 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r8_v6+8+v126 @ rdx_v12*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rax_v6+8]");
		SoundsConfig soundsConfig = ((IConfigsProvider)0).GetConfig<SoundsConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v143 @ rax_v7 (GameScripts.Services.AudioService.SoundsConfig)+8] (should have been resolved before IL gen)");
		SoundsConfig soundsConfig2 = default;
		SoundsConfig.SoundConfig soundConfig = FindSpatialConfig(soundsConfig2);
		config = soundConfig;
		TryStartEmitting();
	}

	private void OnEnable()
	{
		TryStartEmitting();
	}

	private unsafe void OnDisable()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected VT, but got Unknown
		//IL_00a5: Expected Ref, but got VT
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected VT, but got Unknown
		//IL_008b: Expected Ref, but got VT
		if (IsEmitting__BackingField)
		{
			IsEmitting__BackingField = false;
			GameObject gameObject = base.gameObject;
			Scene scene = gameObject.scene;
			Scene scene2 = default;
			if (scene2.isLoaded)
			{
				SoundHandle soundHandle = (SoundHandle)(this + 64);
				((SoundHandle*)soundHandle)->Stop(fadeOutSeconds);
			}
			else
			{
				SoundHandle soundHandle2 = (SoundHandle)(this + 64);
				((SoundHandle*)soundHandle2)->Stop();
			}
		}
	}

	private void Update()
	{
		TryStartEmitting();
		if (IsEmitting__BackingField)
		{
			SoundsConfig.SoundConfig soundConfig = config;
			if (soundConfig.Loop__BackingField)
			{
				KeepLoopWithinEarshot();
			}
		}
	}

	private void TryStartEmitting()
	{
		if (audioService == null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if (obj != null && !IsEmitting__BackingField && config != null && isActiveAndEnabled)
		{
			SoundsConfig.SoundConfig soundConfig = config;
			IsEmitting__BackingField = true;
			if (!soundConfig.Loop__BackingField)
			{
				Play();
			}
			else
			{
				KeepLoopWithinEarshot();
			}
		}
	}

	private void StartEmitting()
	{
		if (!IsEmitting__BackingField && config != null && isActiveAndEnabled)
		{
			SoundsConfig.SoundConfig soundConfig = config;
			IsEmitting__BackingField = true;
			if (!soundConfig.Loop__BackingField)
			{
				Play();
			}
			else
			{
				KeepLoopWithinEarshot();
			}
		}
	}

	private unsafe void StopEmitting()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected VT, but got Unknown
		//IL_00a5: Expected Ref, but got VT
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected VT, but got Unknown
		//IL_008b: Expected Ref, but got VT
		if (IsEmitting__BackingField)
		{
			IsEmitting__BackingField = false;
			GameObject gameObject = base.gameObject;
			Scene scene = gameObject.scene;
			Scene scene2 = default;
			if (scene2.isLoaded)
			{
				SoundHandle soundHandle = (SoundHandle)(this + 64);
				((SoundHandle*)soundHandle)->Stop(fadeOutSeconds);
			}
			else
			{
				SoundHandle soundHandle2 = (SoundHandle)(this + 64);
				((SoundHandle*)soundHandle2)->Stop();
			}
		}
	}

	private unsafe void KeepLoopWithinEarshot()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected VT, but got Unknown
		//IL_0074: Expected Ref, but got VT
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected VT, but got Unknown
		//IL_0166: Expected Ref, but got VT
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected VT, but got Unknown
		//IL_014c: Expected Ref, but got VT
		SoundsConfig.SoundConfig soundConfig = config;
		if (IsListenerInRange__BackingField)
		{
			float distance = soundConfig.MaxDistance__BackingField * 1.1f;
			if (!IsListenerCloserThan(distance))
			{
				IsListenerInRange__BackingField = false;
				GameObject gameObject = base.gameObject;
				Scene scene = gameObject.scene;
				Scene scene2 = default;
				if (scene2.isLoaded)
				{
					SoundHandle soundHandle = (SoundHandle)(this + 64);
					((SoundHandle*)soundHandle)->Stop(fadeOutSeconds);
				}
				else
				{
					SoundHandle soundHandle2 = (SoundHandle)(this + 64);
					((SoundHandle*)soundHandle2)->Stop();
				}
				return;
			}
			SoundHandle soundHandle3 = (SoundHandle)(this + 64);
			if (((SoundHandle*)soundHandle3)->IsActive)
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj = default;
			if (obj == null)
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			object obj2 = default;
			if (obj2 == null)
			{
				return;
			}
		}
		else
		{
			if (!IsListenerCloserThan(soundConfig.MaxDistance__BackingField))
			{
				return;
			}
			IsListenerInRange__BackingField = true;
		}
		Play();
	}

	private void EnterListenerRange()
	{
		IsListenerInRange__BackingField = true;
		Play();
	}

	private unsafe void ExitListenerRange()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected VT, but got Unknown
		//IL_0086: Expected Ref, but got VT
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected VT, but got Unknown
		//IL_006c: Expected Ref, but got VT
		IsListenerInRange__BackingField = false;
		GameObject gameObject = base.gameObject;
		Scene scene = gameObject.scene;
		Scene scene2 = default;
		if (scene2.isLoaded)
		{
			SoundHandle soundHandle = (SoundHandle)(this + 64);
			((SoundHandle*)soundHandle)->Stop(fadeOutSeconds);
		}
		else
		{
			SoundHandle soundHandle2 = (SoundHandle)(this + 64);
			((SoundHandle*)soundHandle2)->Stop();
		}
	}

	private void Play()
	{
		//IL_000d: Expected I, but got Obj
		//IL_00a8: Expected VT, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00cc: Expected Obj, but got I
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		IAudioService audioService = this.audioService;
		Transform transform = base.transform;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r8_v5+v68 @ rax_v12*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ r10_v1 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r8_v5+8+v126 @ rcx_v11*8]");
		object obj6 = (nint)0 + (nint)9;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v123 @ rax_v4] (should have been resolved before IL gen)");
		object obj10 = default;
		playback = (SoundHandle)obj10;
	}

	private bool IsListenerCloserThan(float distance)
	{
		//IL_0257: Expected I4, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00e7: Expected Obj, but got I
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		ICameraService cameraService = this.cameraService;
		if (this.cameraService != null)
		{
			nint num = (nint)cameraService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ r8_v9+v132 @ rax_v18*8]");
				if (0 == (nint)typeof(ICameraService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ r10_v2 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v129 @ r8_v9+8+v190 @ rcx_v16*8]");
			object obj6 = (nint)0 + (nint)19;
			object obj7 = obj6 << 4;
			object obj8 = obj7 + num;
			goto IL_0094;
		}
		goto IL_0249;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v187 @ rax_v4] (should have been resolved before IL gen)");
		UnityEngine.Object obj9 = default;
		bool flag = obj9 != null;
		if (!flag)
		{
			return flag;
		}
		if ((object)obj9 != null)
		{
			Transform transform = ((Component)obj9).transform;
			if ((object)transform != null)
			{
				Vector3 position = transform.position;
				Transform transform2 = base.transform;
				if ((object)transform2 != null)
				{
					Vector3 position2 = transform2.position;
					float num2 = distance * distance;
					float num3 = position.x - position2.x;
					float num4 = position.z - position2.z;
					object obj11 = default;
					object obj12 = default;
					object obj10 = obj11 - obj12;
					float num5 = num3 * num3;
					float num6 = num4 * num4;
					object obj13 = obj10 * obj10;
					float num7 = (float)obj13 + num5;
					float num8 = num7 + num6;
					bool flag2 = num2 < num8;
					return !flag2;
				}
			}
		}
		goto IL_0249;
		IL_0249:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}

	private unsafe SoundsConfig.SoundConfig FindSpatialConfig(SoundsConfig soundsConfig)
	{
		//IL_070d: Expected I4, but got Obj
		//IL_0492: Expected I, but got Obj
		//IL_04d1: Expected I, but got Obj
		//IL_0599: Expected I4, but got Obj
		//IL_0871: Expected Obj, but got I
		//IL_00ce: Expected I, but got Obj
		//IL_0533: Expected I, but got Obj
		//IL_05c7: Expected I, but got Obj
		//IL_074f: Expected I, but got Obj
		//IL_0653: Expected I, but got Obj
		//IL_0122: Expected I, but got Obj
		//IL_01c8: Expected I, but got Obj
		//IL_01de: Expected I, but got Obj
		//IL_021e: Expected I, but got Obj
		//IL_0283: Expected I4, but got Obj
		//IL_02b1: Expected I, but got Obj
		//IL_02c7: Expected I, but got Obj
		//IL_0307: Expected I, but got Obj
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Expected I, but got Unknown
		//IL_0389: Expected I4, but got Obj
		//IL_03a8: Expected I, but got Obj
		//IL_040b: Expected I, but got Obj
		bool flag = (object)soundsConfig == null;
		SoundId soundId = (SoundId)soundsConfig;
		ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)this;
		string format;
		object[] args;
		SoundsConfig.SoundConfig soundConfig5;
		if (!flag)
		{
			object obj = default;
			if (!soundsConfig.Contains(sound))
			{
				object[] array = new object[4];
				if (array != null)
				{
					bool flag2 = "SoundEmitter" == null;
					ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary2 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundEmitter";
					if (!flag2)
					{
						nint num = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rdx_v44 (Il2CppClass<System.Object[]>)+40]");
						soundId = SoundId.None;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v249 @ rdx_v44 (Il2CppClass<System.Object[]>)+40]");
						bool flag3 = ((ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundEmitter").Contains(SoundId.None);
						bool flag4 = !flag3;
						nint num2 = unchecked((nint)"SoundEmitter");
						if (flag4)
						{
							SoundsConfig.SoundConfig soundConfig = ((ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)num2).GetConfig(soundId);
							throw soundConfig;
						}
						configsContainerDictionary2 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundEmitter";
					}
					array[0] = configsContainerDictionary2;
					string text = name;
					if (text != null)
					{
						nint num3 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v630 @ rdx_v42 (Il2CppClass<System.Object[]>)+40]");
						SoundId configId = SoundId.None;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v630 @ rdx_v42 (Il2CppClass<System.Object[]>)+40]");
						bool flag5 = ((ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)text).Contains(SoundId.None);
						bool flag6 = !flag5;
						ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary3 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)text;
						if (flag6)
						{
							SoundsConfig.SoundConfig soundConfig2 = configsContainerDictionary3.GetConfig(configId);
							throw soundConfig2;
						}
					}
					array[1] = text;
					ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary4 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)(SoundId)obj;
					if ((object)configsContainerDictionary4 != null)
					{
						nint num4 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v774 @ rdx_v40 (Il2CppClass<System.Object[]>)+40]");
						SoundId configId2 = SoundId.None;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v774 @ rdx_v40 (Il2CppClass<System.Object[]>)+40]");
						bool flag7 = configsContainerDictionary4.Contains(SoundId.None);
						bool flag8 = !flag7;
						ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary5 = configsContainerDictionary4;
						if (flag8)
						{
							SoundsConfig.SoundConfig soundConfig3 = configsContainerDictionary5.GetConfig(configId2);
							throw soundConfig3;
						}
					}
					array[2] = configsContainerDictionary4;
					bool flag9 = "SoundsConfig" == null;
					ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary6 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundsConfig";
					if (!flag9)
					{
						nint num5 = (nint)array;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v847 @ rdx_v38 (Il2CppClass<System.Object[]>)+40]");
						SoundId configId3 = SoundId.None;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v847 @ rdx_v38 (Il2CppClass<System.Object[]>)+40]");
						bool flag10 = ((ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundsConfig").Contains(SoundId.None);
						bool flag11 = !flag10;
						ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary7 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundsConfig";
						if (flag11)
						{
							SoundsConfig.SoundConfig soundConfig4 = configsContainerDictionary7.GetConfig(configId3);
							throw soundConfig4;
						}
						configsContainerDictionary6 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundsConfig";
					}
					array[3] = configsContainerDictionary6;
					format = "{0} on {1}: {2} has no entry in {3}.";
					args = array;
					goto IL_0840;
				}
				return (SoundsConfig.SoundConfig)(object)new NullReferenceException();
			}
			soundId = sound;
			soundConfig5 = soundsConfig.GetConfig(sound);
			bool flag12 = soundConfig5 == null;
			configsContainerDictionary = soundsConfig;
			if (!flag12)
			{
				if (!soundConfig5.isSpatial)
				{
					object[] array2 = new object[4];
					bool flag13 = array2 == null;
					soundId = (SoundId)4;
					nint num2 = (nint)typeof(object[]);
					if (!flag13)
					{
						bool flag14 = "SoundEmitter" == null;
						soundId = (SoundId)4;
						ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary8 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundEmitter";
						ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary9 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)typeof(object[]);
						if (!flag14)
						{
							nint num6 = (nint)array2;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v493 @ rdx_v64 (Il2CppClass<System.Object[]>)+40]");
							soundId = SoundId.None;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v493 @ rdx_v64 (Il2CppClass<System.Object[]>)+40]");
							SoundsConfig.SoundConfig soundConfig6 = ((ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundEmitter").GetConfig(SoundId.None);
							bool flag15 = soundConfig6 == null;
							configsContainerDictionary = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundEmitter";
							if (flag15)
							{
								SoundsConfig.SoundConfig soundConfig7 = configsContainerDictionary.GetConfig(soundId);
								throw soundConfig7;
							}
							configsContainerDictionary8 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundEmitter";
							configsContainerDictionary9 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundEmitter";
						}
						bool flag16 = array2.Length <= 0;
						num2 = (nint)configsContainerDictionary9;
						if (!flag16)
						{
							array2[0] = configsContainerDictionary8;
							string text2 = name;
							bool flag17 = text2 == null;
							soundId = SoundId.None;
							num2 = (nint)this;
							if (!flag17)
							{
								nint num7 = (nint)array2;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v717 @ rdx_v62 (Il2CppClass<System.Object[]>)+40]");
								soundId = SoundId.None;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v717 @ rdx_v62 (Il2CppClass<System.Object[]>)+40]");
								SoundsConfig.SoundConfig soundConfig8 = ((ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)text2).GetConfig(SoundId.None);
								bool flag18 = soundConfig8 == null;
								num2 = (nint)text2;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v717 @ rdx_v62 (Il2CppClass<System.Object[]>)+40]");
								SoundId configId4 = SoundId.None;
								ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary10 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)text2;
								if (flag18)
								{
									SoundsConfig.SoundConfig soundConfig9 = configsContainerDictionary10.GetConfig(configId4);
									throw soundConfig9;
								}
							}
							if (array2.Length > 1)
							{
								array2[1] = text2;
								ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary11 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)(SoundId)obj;
								bool flag19 = (object)configsContainerDictionary11 == null;
								soundId = (SoundId)(int)(&obj);
								num2 = (nint)typeof(SoundId);
								if (!flag19)
								{
									nint num8 = (nint)array2;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v817 @ rdx_v60 (Il2CppClass<System.Object[]>)+40]");
									soundId = SoundId.None;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v817 @ rdx_v60 (Il2CppClass<System.Object[]>)+40]");
									SoundsConfig.SoundConfig soundConfig10 = configsContainerDictionary11.GetConfig(SoundId.None);
									bool flag20 = soundConfig10 == null;
									num2 = (nint)configsContainerDictionary11;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v817 @ rdx_v60 (Il2CppClass<System.Object[]>)+40]");
									SoundId configId5 = SoundId.None;
									ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary12 = configsContainerDictionary11;
									if (flag20)
									{
										SoundsConfig.SoundConfig soundConfig11 = configsContainerDictionary12.GetConfig(configId5);
										throw soundConfig11;
									}
								}
								if (array2.Length > 2)
								{
									num2 = (nint)(array2 + 48);
									array2[2] = configsContainerDictionary11;
									bool flag21 = "SoundsConfig" == null;
									soundId = (SoundId)configsContainerDictionary11;
									ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary13 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundsConfig";
									if (!flag21)
									{
										nint num9 = (nint)array2;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v877 @ rdx_v58 (Il2CppClass<System.Object[]>)+40]");
										soundId = SoundId.None;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v877 @ rdx_v58 (Il2CppClass<System.Object[]>)+40]");
										SoundsConfig.SoundConfig soundConfig12 = ((ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundsConfig").GetConfig(SoundId.None);
										bool flag22 = soundConfig12 == null;
										ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId> configsContainerDictionary14 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundsConfig";
										if (flag22)
										{
											SoundsConfig.SoundConfig soundConfig13 = configsContainerDictionary14.GetConfig(soundId);
											throw soundConfig13;
										}
										configsContainerDictionary13 = (ConfigsContainerDictionary<SoundsConfig.SoundConfig, SoundId>)(object)"SoundsConfig";
										num2 = unchecked((nint)"SoundsConfig");
									}
									if (array2.Length > 3)
									{
										array2[3] = configsContainerDictionary13;
										format = "{0} on {1}: enable Spatial on {2} in {3}.";
										args = array2;
										goto IL_0840;
									}
								}
							}
						}
						throw new IndexOutOfRangeException();
					}
					throw new NullReferenceException();
				}
				goto IL_0721;
			}
		}
		throw new NullReferenceException();
		IL_0721:
		return soundConfig5;
		IL_0840:
		string message = string.Format(format, args);
		Debug.LogError(message, this);
		soundConfig5 = null;
		goto IL_0721;
	}
}
