using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.InputService;
using Unity.Cinemachine;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerZoom : MonoBehaviour, IInjectable
{
	private CinemachineCamera cinemachineCamera;

	private IInputService inputService;

	private IGraphicsSettingsService graphicsSettingsService;

	private PlayerConfig config;

	private float unzoomedFieldOfView;

	private float zoomFieldOfView;

	private float widening;

	private Tween zoom;

	private bool IsZoomedIn__BackingField;

	private bool IsWidened__BackingField;

	public bool IsZoomedIn
	{
		get
		{
			return IsZoomedIn__BackingField;
		}
		private set
		{
			IsZoomedIn__BackingField = value;
		}
	}

	public bool IsWidened
	{
		get
		{
			return IsWidened__BackingField;
		}
		private set
		{
			IsWidened__BackingField = value;
		}
	}

	private float ZoomedInFieldOfView
	{
		get
		{
			PlayerConfig playerConfig = config;
			float num = unzoomedFieldOfView * 0.5f;
			float num2 = num * ((float)Math.PI / 180f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C1D90");
			float num3 = num2 / playerConfig.ZoomMagnification__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C4000");
			float num4 = num3 + num3;
			return num4 * 57.29578f;
		}
	}

	private void Construct(IInputService inputService, IConfigsProvider configsProvider, IGraphicsSettingsService graphicsSettingsService)
	{
		this.inputService = inputService;
		this.graphicsSettingsService = graphicsSettingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		PlayerConfig playerConfig = default;
		config = playerConfig;
	}

	private void Awake()
	{
		//IL_0014: Expected F4, but got VT
		//IL_0023: Expected F4, but got VT
		CinemachineCamera component = GetComponent<CinemachineCamera>();
		this.cinemachineCamera = component;
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		unzoomedFieldOfView = (float)cinemachineCamera.Lens;
		zoomFieldOfView = (float)cinemachineCamera.Lens;
	}

	private void Start()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00f8: Expected Obj, but got I4
		//IL_01ca: Expected Obj, but got I
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0217: Expected VT, but got F4
		IGraphicsSettingsService graphicsSettingsService = this.graphicsSettingsService;
		nint num = (nint)graphicsSettingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v147 @ r8_v10+v150 @ rax_v20*8]");
			if (0 == (nint)typeof(IGraphicsSettingsService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v147 @ r8_v10+8+v208 @ rcx_v15*8]");
		object obj6 = (nint)0 + (nint)19;
		object obj7 = obj6 << 4;
		object obj8 = obj7 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ rax_v5+8]");
		bool flag = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v205 @ rax_v5] (should have been resolved before IL gen)");
		float num2 = default;
		unzoomedFieldOfView = num2;
		if (zoom != null)
		{
			TweenExtensions.Kill(zoom);
			obj9 = 0;
			flag = false;
		}
		float num7;
		if (IsZoomedIn__BackingField)
		{
			PlayerConfig playerConfig = config;
			float num3 = unzoomedFieldOfView * 0.5f;
			float num4 = num3 * ((float)Math.PI / 180f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C1D90");
			float num5 = num4 / playerConfig.ZoomMagnification__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C4000");
			float num6 = num5 + num5;
			num7 = num6 * 57.29578f;
		}
		else
		{
			num7 = unzoomedFieldOfView;
		}
		zoomFieldOfView = num7;
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		float num8 = widening + num7;
		cinemachineCamera.Lens = (LensSettings)num8;
		Action action = FollowFieldOfViewSetting;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	private void OnDestroy()
	{
		if (graphicsSettingsService != null)
		{
			Action action = FollowFieldOfViewSetting;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		}
	}

	private void Update()
	{
		if (IsWidened__BackingField)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if ((nint)obj != (IsZoomedIn__BackingField ? 1 : 0))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			bool flag = default;
			if (!flag)
			{
				IsZoomedIn__BackingField = flag;
				TweenZoom(unzoomedFieldOfView);
				return;
			}
			PlayerConfig playerConfig = config;
			IsZoomedIn__BackingField = true;
			float num = unzoomedFieldOfView * 0.5f;
			float num2 = num * ((float)Math.PI / 180f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C1D90");
			float num3 = num2 / playerConfig.ZoomMagnification__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C4000");
			float num4 = num3 + num3;
			float fieldOfView = num4 * 57.29578f;
			TweenZoom(fieldOfView);
		}
	}

	private void OnDisable()
	{
		//IL_0074: Expected VT, but got F4
		if (zoom != null)
		{
			TweenExtensions.Kill(zoom);
		}
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		zoomFieldOfView = unzoomedFieldOfView;
		IsZoomedIn__BackingField = false;
		widening = 0f;
		cinemachineCamera.Lens = (LensSettings)unzoomedFieldOfView;
	}

	public void ZoomIn()
	{
		PlayerConfig playerConfig = config;
		IsZoomedIn__BackingField = true;
		float num = unzoomedFieldOfView * 0.5f;
		float num2 = num * ((float)Math.PI / 180f);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C1D90");
		float num3 = num2 / playerConfig.ZoomMagnification__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C4000");
		float num4 = num3 + num3;
		float fieldOfView = num4 * 57.29578f;
		TweenZoom(fieldOfView);
	}

	public void ZoomOut()
	{
		IsZoomedIn__BackingField = false;
		TweenZoom(unzoomedFieldOfView);
	}

	public void StartWidening()
	{
		bool flag = !IsZoomedIn__BackingField;
		IsWidened__BackingField = true;
		if (!flag)
		{
			IsZoomedIn__BackingField = false;
			TweenZoom(unzoomedFieldOfView);
		}
	}

	public void SetWidening(float degrees)
	{
		//IL_0037: Expected VT, but got F4
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		widening = degrees;
		float num = degrees + zoomFieldOfView;
		cinemachineCamera.Lens = (LensSettings)num;
	}

	public void StopWidening()
	{
		//IL_0034: Expected VT, but got F4
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		IsWidened__BackingField = false;
		widening = 0f;
		cinemachineCamera.Lens = (LensSettings)zoomFieldOfView;
	}

	private void FollowZoomInput()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		object obj = default;
		if ((nint)obj != (IsZoomedIn__BackingField ? 1 : 0))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			bool flag = default;
			if (!flag)
			{
				IsZoomedIn__BackingField = flag;
				TweenZoom(unzoomedFieldOfView);
				return;
			}
			PlayerConfig playerConfig = config;
			IsZoomedIn__BackingField = true;
			float num = unzoomedFieldOfView * 0.5f;
			float num2 = num * ((float)Math.PI / 180f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C1D90");
			float num3 = num2 / playerConfig.ZoomMagnification__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C4000");
			float num4 = num3 + num3;
			float fieldOfView = num4 * 57.29578f;
			TweenZoom(fieldOfView);
		}
	}

	private void FollowFieldOfViewSetting()
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_00f8: Expected Obj, but got I4
		//IL_01ca: Expected Obj, but got I
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0217: Expected VT, but got F4
		IGraphicsSettingsService graphicsSettingsService = this.graphicsSettingsService;
		nint num = (nint)graphicsSettingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0085;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v8+v110 @ rax_v16*8]");
			if (0 == (nint)typeof(IGraphicsSettingsService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.GraphicsSettingsService.IGraphicsSettingsService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0085;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v107 @ r8_v8+8+v168 @ rcx_v11*8]");
		object obj6 = (nint)0 + (nint)19;
		object obj7 = obj6 << 4;
		object obj8 = obj7 + num;
		goto IL_0094;
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ rax_v4+8]");
		bool flag = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v165 @ rax_v4] (should have been resolved before IL gen)");
		float num2 = default;
		unzoomedFieldOfView = num2;
		if (zoom != null)
		{
			TweenExtensions.Kill(zoom);
			obj9 = 0;
			flag = false;
		}
		float num7;
		if (IsZoomedIn__BackingField)
		{
			PlayerConfig playerConfig = config;
			float num3 = unzoomedFieldOfView * 0.5f;
			float num4 = num3 * ((float)Math.PI / 180f);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C1D90");
			float num5 = num4 / playerConfig.ZoomMagnification__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C4000");
			float num6 = num5 + num5;
			num7 = num6 * 57.29578f;
		}
		else
		{
			num7 = unzoomedFieldOfView;
		}
		zoomFieldOfView = num7;
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		float num8 = widening + num7;
		cinemachineCamera.Lens = (LensSettings)num8;
	}

	private void TweenZoom(float fieldOfView)
	{
		if (zoom != null)
		{
			TweenExtensions.Kill(zoom);
		}
		DOGetter<float> getter = () => zoomFieldOfView;
		DOSetter<float> setter = FollowZoom;
		PlayerConfig playerConfig = config;
		TweenerCore<float, float, FloatOptions> tweenerCore = DOTween.To(getter, setter, fieldOfView, playerConfig.ZoomDuration__BackingField);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Tween tween = default;
		zoom = tween;
	}

	private void FollowZoom(float fieldOfView)
	{
		//IL_0037: Expected VT, but got F4
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		zoomFieldOfView = fieldOfView;
		float num = fieldOfView + widening;
		cinemachineCamera.Lens = (LensSettings)num;
	}

	private void ApplyFieldOfView()
	{
		//IL_002f: Expected VT, but got F4
		CinemachineCamera cinemachineCamera = this.cinemachineCamera;
		float num = widening + zoomFieldOfView;
		cinemachineCamera.Lens = (LensSettings)num;
	}

	private float _003CTweenZoom_003Eb__31_0()
	{
		return zoomFieldOfView;
	}
}
