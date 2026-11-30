using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.Vaults;

public class VaultLock : MonoBehaviour, IInjectable
{
	private static readonly int EmissionColorId;

	private MeshRenderer lamp;

	private int lampMaterialIndex;

	private Transform bolt;

	private Color lockedLight;

	private Color releasedLight;

	private float boltTravel;

	private float releaseDuration;

	private IAudioService audioService;

	private ICameraService cameraService;

	private Material lampMaterial;

	private Vector3 boltLockedPosition;

	private Sequence release;

	private bool IsReleased__BackingField;

	public bool IsReleased
	{
		get
		{
			return IsReleased__BackingField;
		}
		private set
		{
			IsReleased__BackingField = value;
		}
	}

	private Material LampMaterial
	{
		get
		{
			//IL_00a9: Expected Obj, but got I
			//IL_00e8: Expected Obj, but got I
			//IL_010a: Expected Obj, but got I4
			//IL_0172: Expected Obj, but got I4
			//IL_01d7: Expected Obj, but got I
			//IL_01e4: Expected Obj, but got I
			if ((bool)lampMaterial)
			{
				return lampMaterial;
			}
			MeshRenderer meshRenderer = lamp;
			bool flag = (object)lamp == null;
			Material material = null;
			if (!flag)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AA3120");
				object obj = default;
				bool flag2 = obj == null;
				material = null;
				if (!flag2)
				{
					int num = lampMaterialIndex;
					int num2 = lampMaterialIndex;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v12+18]");
					if ((nint)num2 < (nint)0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v12+20+v208 @ rax_v13 (System.Int32)*8]");
						Material material2 = new Material((Material)0);
						if ((object)material2 != null)
						{
							object obj2 = obj;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v287 @ rdx_v12+40]");
							material = (Material)0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
							object obj3 = default;
							bool flag3 = obj3 == null;
							object obj4 = 0;
							meshRenderer = (MeshRenderer)(object)material2;
							if (flag3)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
								object obj5 = default;
								throw obj5;
							}
						}
						int num3 = lampMaterialIndex;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v12+18]");
						if ((nint)num3 < (nint)0)
						{
							meshRenderer = lamp;
							bool flag4 = (object)lamp == null;
							object obj4 = 0;
							material = material2;
							if (flag4)
							{
								goto IL_01e4;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AA38A0");
							int num4 = lampMaterialIndex;
							int num5 = lampMaterialIndex;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v12+18]");
							if ((nint)num5 < (nint)0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v12+20+v261 @ rax_v20 (System.Int32)*8]");
								lampMaterial = (Material)0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ rax_v12+20+v261 @ rax_v20 (System.Int32)*8]");
								return (Material)0;
							}
						}
					}
					return (Material)(object)new IndexOutOfRangeException();
				}
			}
			goto IL_01e4;
			IL_01e4:
			throw new NullReferenceException();
		}
	}

	private unsafe Vector3 BoltReleasedPosition
	{
		get
		{
			//IL_00de: Expected VT, but got Obj
			//IL_0091: Expected VT, but got Ref
			//IL_00b9: Expected native int or pointer, but got VT
			//IL_00c6: Expected native int or pointer, but got VT
			if ((object)bolt != null)
			{
				Transform parent = bolt.parent;
				Transform transform = base.transform;
				if ((object)transform != null)
				{
					Vector3 forward = transform.forward;
					if ((object)parent != null)
					{
						object obj = default;
						Vector3 vector = parent.InverseTransformVector((Vector3)(&obj));
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rdx (GameScripts.Vaults.VaultLock)+80]");
						float z = 0f + vector.z;
						Vector3 vector2 = default;
						float x = default;
						((Vector3*)(nint)vector2)->x = x;
						((Vector3*)(nint)vector2)->z = z;
						return vector2;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	private void Construct(IAudioService audioService, ICameraService cameraService)
	{
		this.audioService = audioService;
		this.cameraService = cameraService;
	}

	private unsafe void Awake()
	{
		//IL_0023: Expected VT, but got F4
		//IL_0067: Expected I, but got Obj
		//IL_007c: Expected Obj, but got I
		//IL_008d: Expected VT, but got Ref
		//IL_008d: Expected I4, but got Obj
		Vector3 localPosition = bolt.localPosition;
		boltLockedPosition = (Vector3)localPosition.x;
		_ = localPosition.z;
		if (!IsReleased__BackingField)
		{
			Material material = LampMaterial;
			nint num = (nint)typeof(VaultLock);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ rdx_v6 (Il2CppClass<GameScripts.Vaults.VaultLock>)+98]");
			object obj = 0;
			object obj2 = default;
			material.SetColor((int)obj, (Color)(&obj2));
		}
	}

	private void OnDestroy()
	{
		if (release != null)
		{
			TweenExtensions.Kill(release);
		}
		if ((bool)lampMaterial)
		{
			UnityEngine.Object.Destroy(lampMaterial);
		}
	}

	public unsafe void Release()
	{
		//IL_0051: Expected VT, but got Ref
		//IL_0093: Expected I, but got Obj
		//IL_0229: Expected Obj, but got I
		//IL_0240: Expected I4, but got Obj
		//IL_0240: Expected VT, but got Ref
		//IL_010c: Expected I, but got Obj
		//IL_0144: Expected Obj, but got I
		//IL_014d: Expected Obj, but got I4
		//IL_01c1: Expected Obj, but got I
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected Obj, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected Obj, but got Unknown
		IsReleased__BackingField = true;
		if (release != null)
		{
			TweenExtensions.Kill(release);
		}
		Sequence s = DOTween.Sequence();
		Vector3 boltReleasedPosition = BoltReleasedPosition;
		float num = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(bolt, (Vector3)(&num), releaseDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Join(s, t);
		Material target = LampMaterial;
		nint num2 = (nint)typeof(VaultLock);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ r8_v6 (Il2CppClass<GameScripts.Vaults.VaultLock>)+98]");
		object obj = 0;
		Color color = default;
		TweenerCore<Color, Color, ColorOptions> t2 = ShortcutExtensions.DOColor(target, (Color)(&color), (int)obj, releaseDuration);
		Sequence s3 = TweenSettingsExtensions.Join(s2, t2);
		TweenCallback tweenCallback = () =>
		{
			//IL_001f: Expected I, but got Obj
			//IL_0057: Expected Obj, but got I
			//IL_0060: Expected Obj, but got I4
			//IL_00c9: Expected Obj, but got I
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected Obj, but got Unknown
			ICameraService cameraService = this.cameraService;
			Transform transform = base.transform;
			Vector3 position2 = transform.position;
			nint num4 = (nint)cameraService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0097;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
			object obj11 = 0;
			object obj12 = 0;
			while (true)
			{
				object obj13 = obj12 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v7+v142 @ rax_v12*8]");
				if (0 == (nint)typeof(ICameraService))
				{
					break;
				}
				obj12++;
				object obj14 = obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_0097;
			}
			object obj15 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v7+8+v197 @ rcx_v12*8]");
			object obj16 = (nint)0 + (nint)10;
			object obj17 = obj16 + 19;
			object obj18 = obj17 << 4;
			object obj19 = obj18 + num4;
			goto IL_0147;
			IL_0097:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0147;
			IL_0147:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v205 @ rax_v6] (should have been resolved before IL gen)");
		};
		tweenCallback._002Ector(this, (nint)__ldftn(VaultLock._003CRelease_003Eb__24_0));
		Sequence sequence = TweenSettingsExtensions.AppendCallback(s3, tweenCallback);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		release = sequence2;
		IAudioService audioService = this.audioService;
		Vector3 position = bolt.position;
		nint num3 = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0184;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r8_v19+v279 @ rax_v29*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_0184;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v274 @ r8_v19+8+v334 @ rcx_v26*8]");
		object obj7 = (nint)0 + (nint)7;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num3;
		goto IL_0193;
		IL_0193:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v331 @ rax_v22] (should have been resolved before IL gen)");
		return;
		IL_0184:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0193;
	}

	public unsafe void ShowReleased()
	{
		//IL_0038: Expected VT, but got Ref
		//IL_0055: Expected I, but got Obj
		//IL_006a: Expected Obj, but got I
		//IL_007b: Expected VT, but got Ref
		//IL_007b: Expected I4, but got Obj
		IsReleased__BackingField = true;
		if (release != null)
		{
			TweenExtensions.Kill(release);
		}
		Vector3 boltReleasedPosition = BoltReleasedPosition;
		object obj = default;
		bolt.localPosition = (Vector3)(&obj);
		Material material = LampMaterial;
		nint num = (nint)typeof(VaultLock);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rdx_v7 (Il2CppClass<GameScripts.Vaults.VaultLock>)+98]");
		object obj2 = 0;
		object obj3 = default;
		material.SetColor((int)obj2, (Color)(&obj3));
	}

	public unsafe void Engage()
	{
		//IL_0042: Expected VT, but got Ref
		//IL_0084: Expected I, but got Obj
		//IL_021a: Expected Obj, but got I
		//IL_0231: Expected I4, but got Obj
		//IL_0231: Expected VT, but got Ref
		//IL_00fd: Expected I, but got Obj
		//IL_0135: Expected Obj, but got I
		//IL_013e: Expected Obj, but got I4
		//IL_01b2: Expected Obj, but got I
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected Obj, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected Obj, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		IsReleased__BackingField = false;
		if (release != null)
		{
			TweenExtensions.Kill(release);
		}
		Sequence s = DOTween.Sequence();
		Vector3 vector = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOLocalMove(bolt, (Vector3)(&vector), releaseDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		Tween t = default;
		Sequence s2 = TweenSettingsExtensions.Join(s, t);
		Material target = LampMaterial;
		nint num = (nint)typeof(VaultLock);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v118 @ r8_v5 (Il2CppClass<GameScripts.Vaults.VaultLock>)+98]");
		object obj = 0;
		TweenerCore<Color, Color, ColorOptions> t2 = ShortcutExtensions.DOColor(target, (Color)(&vector), (int)obj, releaseDuration);
		Sequence s3 = TweenSettingsExtensions.Join(s2, t2);
		TweenCallback tweenCallback = () =>
		{
			//IL_001f: Expected I, but got Obj
			//IL_0057: Expected Obj, but got I
			//IL_0060: Expected Obj, but got I4
			//IL_00c9: Expected Obj, but got I
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Expected Obj, but got Unknown
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected Obj, but got Unknown
			ICameraService cameraService = this.cameraService;
			Transform transform = base.transform;
			Vector3 position2 = transform.position;
			nint num3 = (nint)cameraService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0097;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
			object obj11 = 0;
			object obj12 = 0;
			while (true)
			{
				object obj13 = obj12 + obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v7+v142 @ rax_v12*8]");
				if (0 == (nint)typeof(ICameraService))
				{
					break;
				}
				obj12++;
				object obj14 = obj12;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
				if ((nint)obj14 < 0)
				{
					continue;
				}
				goto IL_0097;
			}
			object obj15 = obj12 + obj12;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v7+8+v197 @ rcx_v12*8]");
			object obj16 = (nint)0 + (nint)10;
			object obj17 = obj16 + 19;
			object obj18 = obj17 << 4;
			object obj19 = obj18 + num3;
			goto IL_0147;
			IL_0097:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0147;
			IL_0147:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v205 @ rax_v6] (should have been resolved before IL gen)");
		};
		tweenCallback._002Ector(this, (nint)__ldftn(VaultLock._003CEngage_003Eb__26_0));
		Sequence sequence = TweenSettingsExtensions.AppendCallback(s3, tweenCallback);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		release = sequence2;
		IAudioService audioService = this.audioService;
		Vector3 position = bolt.position;
		nint num2 = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v196 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0175;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v196 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj2 = 0;
		object obj3 = 0;
		while (true)
		{
			object obj4 = obj3 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ r8_v18+v273 @ rax_v28*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj3++;
			object obj5 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v196 @ r9_v3 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj5 < 0)
			{
				continue;
			}
			goto IL_0175;
		}
		object obj6 = obj3 + obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ r8_v18+8+v328 @ rcx_v26*8]");
		object obj7 = (nint)0 + (nint)7;
		object obj8 = obj7 + 19;
		object obj9 = obj8 << 4;
		object obj10 = obj9 + num2;
		goto IL_0184;
		IL_0184:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v325 @ rax_v21] (should have been resolved before IL gen)");
		return;
		IL_0175:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0184;
	}

	public unsafe void ShowEngaged()
	{
		//IL_002a: Expected VT, but got Ref
		//IL_0047: Expected I, but got Obj
		//IL_005c: Expected Obj, but got I
		//IL_006d: Expected VT, but got Ref
		//IL_006d: Expected I4, but got Obj
		IsReleased__BackingField = false;
		if (release != null)
		{
			TweenExtensions.Kill(release);
		}
		Vector3 vector = default;
		bolt.localPosition = (Vector3)(&vector);
		Material material = LampMaterial;
		nint num = (nint)typeof(VaultLock);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ rdx_v6 (Il2CppClass<GameScripts.Vaults.VaultLock>)+98]");
		object obj = 0;
		material.SetColor((int)obj, (Color)(&vector));
	}

	private Material CopyLampMaterial()
	{
		//IL_0023: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I
		//IL_00d6: Expected Obj, but got I4
		//IL_013e: Expected Obj, but got I4
		//IL_0146: Expected I, but got Obj
		//IL_019e: Expected Obj, but got I
		MeshRenderer meshRenderer = lamp;
		if ((object)lamp != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AA3120");
			object obj = default;
			bool flag = obj == null;
			nint num = unchecked((nint)null);
			if (!flag)
			{
				int num2 = lampMaterialIndex;
				int num3 = lampMaterialIndex;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v9+18]");
				if ((nint)num3 < (nint)0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v9+20+v99 @ rax_v10 (System.Int32)*8]");
					Material material = new Material((Material)0);
					if ((object)material != null)
					{
						object obj2 = obj;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v238 @ rdx_v10+40]");
						num = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
						object obj3 = default;
						bool flag2 = obj3 == null;
						object obj4 = 0;
						meshRenderer = (MeshRenderer)(object)material;
						if (flag2)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031FD20");
							object obj5 = default;
							throw obj5;
						}
					}
					int num4 = lampMaterialIndex;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v9+18]");
					if ((nint)num4 < (nint)0)
					{
						meshRenderer = lamp;
						bool flag3 = (object)lamp == null;
						object obj4 = 0;
						num = (nint)material;
						if (flag3)
						{
							goto IL_019e;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @182AA38A0");
						int num5 = lampMaterialIndex;
						int num6 = lampMaterialIndex;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v9+18]");
						if ((nint)num6 < (nint)0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rax_v9+20+v162 @ rax_v17 (System.Int32)*8]");
							return (Material)0;
						}
					}
				}
				return (Material)(object)new IndexOutOfRangeException();
			}
		}
		goto IL_019e;
		IL_019e:
		throw new NullReferenceException();
	}

	public VaultLock()
	{
		//IL_0012: Expected VT, but got I
		//IL_002f: Expected VT, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53600]");
		lockedLight = (Color)0;
		boltTravel = 0.06f;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F53640]");
		releasedLight = (Color)0;
		releaseDuration = 0.25f;
		base._002Ector();
	}

	static VaultLock()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		int num = Shader.PropertyToID("_EmissionColor");
		nint num2 = (nint)typeof(VaultLock);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (Il2CppClass<GameScripts.Vaults.VaultLock>)+98]");
		object obj = 0;
		obj = num;
	}

	private void _003CRelease_003Eb__24_0()
	{
		//IL_001f: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I4
		//IL_00c9: Expected Obj, but got I
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		ICameraService cameraService = this.cameraService;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0097;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v7+v142 @ rax_v12*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0097;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v7+8+v197 @ rcx_v12*8]");
		object obj6 = (nint)0 + (nint)10;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0147;
		IL_0097:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0147;
		IL_0147:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v205 @ rax_v6] (should have been resolved before IL gen)");
	}

	private void _003CEngage_003Eb__26_0()
	{
		//IL_001f: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I4
		//IL_00c9: Expected Obj, but got I
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		ICameraService cameraService = this.cameraService;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0097;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v7+v142 @ rax_v12*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ r10_v1 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0097;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v7+8+v197 @ rcx_v12*8]");
		object obj6 = (nint)0 + (nint)10;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_0147;
		IL_0097:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0147;
		IL_0147:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v205 @ rax_v6] (should have been resolved before IL gen)");
	}
}
