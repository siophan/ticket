using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GameScripts.Cameras;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Rendering;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using GameScripts.Services.UpdateProvider;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Services.GraphicsSettingsService;

public class GraphicsSettingsService : IGraphicsSettingsService, IService, IInjectable
{
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public GraphicsSettingsService _003C_003E4__this;

		public FullScreenMode screenMode;

		internal void _003CApplyDisplay_003Eb__0(AsyncOperation _)
		{
			_003C_003E4__this.SetResolution(screenMode);
		}
	}

	private const int IntelGraphicsVendorId = 32902;

	private const float HdrDisplayCheckInterval = 0.25f;

	private const int HdrRequestLimit = 2;

	private const float OcclusionContrast = 0.6f;

	private ISettingsService settingsService;

	private ICameraService cameraService;

	private IUpdateProvider updateProvider;

	private BrightnessConfig brightnessConfig;

	private readonly List<DisplayInfo> displays;

	private readonly Dictionary<ScreenSpaceAmbientOcclusion, float> authoredOcclusionIntensities;

	private AsyncOperation movingWindow;

	private DisplayInfo hdrDisplay;

	private float nextHdrDisplayCheck;

	private int resolutionChangeFrame;

	private int hdrRequestsLeft;

	private bool useHdrOutput;

	private bool wasHdrActive;

	private float FieldOfView__BackingField;

	private Action m_OnVideoSettingsApplied;

	public float FieldOfView
	{
		get
		{
			return FieldOfView__BackingField;
		}
		private set
		{
			FieldOfView__BackingField = value;
		}
	}

	public event Action OnVideoSettingsApplied
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnVideoSettingsApplied;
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
				bool flag3 = (object)obj == this.m_OnVideoSettingsApplied;
				Delegate obj4;
				if ((object)obj == this.m_OnVideoSettingsApplied)
				{
					this.m_OnVideoSettingsApplied = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnVideoSettingsApplied;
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
			Delegate obj = this.m_OnVideoSettingsApplied;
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
				bool flag3 = (object)obj == this.m_OnVideoSettingsApplied;
				Delegate obj4;
				if ((object)obj == this.m_OnVideoSettingsApplied)
				{
					this.m_OnVideoSettingsApplied = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnVideoSettingsApplied;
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

	private void Construct(ISettingsService settingsService, ICameraService cameraService, IConfigsProvider configsProvider, IUpdateProvider updateProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.settingsService = settingsService;
		this.cameraService = cameraService;
		IUpdateProvider updateProvider2 = default;
		this.updateProvider = updateProvider2;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r8_v5+v74 @ rax_v14*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r8_v5+8+v130 @ rdx_v11*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ rdi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ rax_v6+8]");
		BrightnessConfig config = ((IConfigsProvider)0).GetConfig<BrightnessConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v147 @ rax_v7 (GameScripts.Rendering.BrightnessConfig)+8] (should have been resolved before IL gen)");
		BrightnessConfig brightnessConfig = default;
		this.brightnessConfig = brightnessConfig;
	}

	public void Initialize()
	{
		//IL_0052: Expected I4, but got I8
		ApplyDisplay();
		ApplyQuality();
		ApplyBrightness();
		ApplyHdrBrightness();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		int num = default;
		QualitySettings.vSyncCount = num;
		int targetFrameRate;
		if (num != 0)
		{
			targetFrameRate = -1;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si ebx,xmm0\"");
			targetFrameRate = num;
		}
		Application.targetFrameRate = targetFrameRate;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		bool flag = default;
		useHdrOutput = flag;
		hdrRequestsLeft = 2;
		nextHdrDisplayCheck = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		Action onVideoSettingsApplied = this.m_OnVideoSettingsApplied;
		float num2 = default;
		FieldOfView__BackingField = num2;
		if (this.m_OnVideoSettingsApplied != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v304.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
		Action action = Update;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action action2 = Update;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<SettingId> action3 = ShowHdrBrightnessChange;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
		Action<SettingId> action4 = ShowHdrBrightnessChange;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180014880");
	}

	public void ApplyVideoSettings()
	{
		//IL_0052: Expected I4, but got I8
		ApplyDisplay();
		ApplyQuality();
		ApplyBrightness();
		ApplyHdrBrightness();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		int num = default;
		QualitySettings.vSyncCount = num;
		int targetFrameRate;
		if (num != 0)
		{
			targetFrameRate = -1;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si ebx,xmm0\"");
			targetFrameRate = num;
		}
		Application.targetFrameRate = targetFrameRate;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		bool flag = default;
		useHdrOutput = flag;
		hdrRequestsLeft = 2;
		nextHdrDisplayCheck = 0f;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		Action onVideoSettingsApplied = this.m_OnVideoSettingsApplied;
		float num2 = default;
		FieldOfView__BackingField = num2;
		if (this.m_OnVideoSettingsApplied != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v214.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	public float GetBrightnessExponent(float brightness)
	{
		//IL_000d: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_0126: Expected Obj, but got I
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		ISettingsService settingsService = this.settingsService;
		if (this.settingsService != null)
		{
			nint num = (nint)settingsService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r10_v2 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r10_v2 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ r8_v8+v113 @ rax_v10*8]");
				if (0 == (nint)typeof(ISettingsService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ r10_v2 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v110 @ r8_v8+8+v171 @ rcx_v12*8]");
			object obj6 = (nint)0 + (nint)12;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			object obj9 = obj8 + num;
			goto IL_0094;
		}
		goto IL_0154;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v168 @ rax_v4] (should have been resolved before IL gen)");
		SettingsConfig.SettingConfig settingConfig = default;
		if (settingConfig != null)
		{
			float sliderPosition = settingConfig.GetSliderPosition(brightness);
			if ((object)brightnessConfig != null)
			{
				return brightnessConfig.GetExponent(sliderPosition);
			}
		}
		goto IL_0154;
		IL_0154:
		throw new NullReferenceException();
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
	}

	public void SetShadowDistance(float newDistance)
	{
		QualitySettings.shadowDistance = newDistance;
	}

	public void SetFogDistance(float start, float end)
	{
		RenderSettings.fogStartDistance = start;
		RenderSettings.fogEndDistance = end;
	}

	public unsafe void SetFogColor(Color color)
	{
		//IL_0009: Expected VT, but got Ref
		object obj = default;
		RenderSettings.fogColor = (Color)(&obj);
	}

	private void ApplyDisplay()
	{
		//IL_0146: Expected I, but got Obj
		//IL_0156: Expected Obj, but got I
		//IL_0163: Expected VT, but got Obj
		_003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass31_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F2540");
		object obj = default;
		if (obj != null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
		FullScreenMode screenMode = default;
		CS_0024_003C_003E8__locals5.screenMode = screenMode;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si esi,xmm0\"");
		Screen.GetDisplayLayout(displays);
		int num = default;
		if (num >= 0)
		{
			List<DisplayInfo> list = displays;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rax_v16 (System.Collections.Generic.List`1<UnityEngine.DisplayInfo>)+18]");
			if ((nint)num < (nint)0)
			{
				DisplayInfo displayInfo = list.get_Item(num);
				DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18069B530");
				object obj2 = default;
				if (obj2 == null)
				{
					DisplayInfo displayInfo2 = displays.get_Item(num);
					nint num2 = (nint)typeof(Vector2Int);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v367 @ rax_v21 (Il2CppClass<UnityEngine.Vector2Int>)+98]");
					object obj3 = 0;
					DisplayInfo display = default;
					AsyncOperation asyncOperation = Screen.MoveMainWindowTo(ref display, (Vector2Int)obj3);
					movingWindow = asyncOperation;
					Action<AsyncOperation> value = (AsyncOperation _) =>
					{
						CS_0024_003C_003E8__locals5._003C_003E4__this.SetResolution(CS_0024_003C_003E8__locals5.screenMode);
					};
					movingWindow.completed += value;
					return;
				}
			}
		}
		SetResolution(CS_0024_003C_003E8__locals5.screenMode);
	}

	private void SetResolution(FullScreenMode screenMode)
	{
		//IL_0095: Expected I4, but got VT
		//IL_0048: Invalid comparison between I4 and VT
		Vector2Int resolution = GetResolution();
		FullScreenMode fullScreenMode = Screen.fullScreenMode;
		int num = default;
		if (fullScreenMode == screenMode)
		{
			int width = Screen.width;
			if ((object)width == (object)resolution)
			{
				int height = Screen.height;
				if (height == num)
				{
					return;
				}
			}
		}
		Screen.SetResolution((int)resolution, num, screenMode);
		int frameCount = Time.frameCount;
		resolutionChangeFrame = frameCount;
	}

	private void Update()
	{
		UpdateHdrOutput();
	}

	private void UpdateHdrOutput()
	{
		//IL_034a: Expected Obj, but got I4
		//IL_0353: Expected Obj, but got I4
		//IL_019e: Expected Obj, but got I4
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Obj, but got Unknown
		//IL_0138: Expected I4, but got Obj
		//IL_01b5: Expected Obj, but got I4
		//IL_0157: Expected I4, but got Obj
		//IL_0375: Expected VT, but got I8
		//IL_0187: Expected Obj, but got I4
		float unscaledTime = Time.unscaledTime;
		if (nextHdrDisplayCheck > unscaledTime || (movingWindow != null && !movingWindow.isDone))
		{
			return;
		}
		int frameCount = Time.frameCount;
		if (frameCount <= resolutionChangeFrame)
		{
			return;
		}
		float unscaledTime2 = Time.unscaledTime;
		float num = unscaledTime2 + 0.25f;
		nextHdrDisplayCheck = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1805EE3C0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		object obj = default;
		bool flag;
		HDROutputSettings hDROutputSettings = default;
		if (obj == null)
		{
			flag = false;
		}
		else
		{
			bool active = hDROutputSettings.active;
			flag = active;
		}
		bool flag2 = flag == wasHdrActive;
		object obj2 = 0;
		object obj3 = 62;
		if (!flag2)
		{
			wasHdrActive = flag;
			object message;
			if (flag)
			{
				ColorGamut displayColorGamut = hDROutputSettings.displayColorGamut;
				object obj4 = default;
				object arg = (ColorGamut)obj4;
				GraphicsFormat graphicsFormat = hDROutputSettings.graphicsFormat;
				object obj5 = default;
				object arg2 = (GraphicsFormat)obj5;
				string text = $"HDR display output active ({arg}, {arg2}).";
				message = text;
				obj3 = 0;
			}
			else
			{
				message = "HDR display output inactive.";
				obj3 = 62;
			}
			Debug.Log(message);
			obj2 = 1;
		}
		if (obj != null)
		{
			ApplyHdrBrightness();
			DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
			object obj6 = this + 72;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18069B530");
			object obj7 = default;
			if (obj7 == null || flag == useHdrOutput)
			{
				hdrRequestsLeft = 2;
			}
			hdrDisplay = (DisplayInfo)mainWindowDisplayInfo.handle;
			_ = mainWindowDisplayInfo.refreshRate;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v538 @ rax_v16 (UnityEngine.DisplayInfo)+20]");
			_ = 0;
			_ = mainWindowDisplayInfo.physicalDpi;
			if (flag == useHdrOutput || hdrRequestsLeft == 0)
			{
				return;
			}
			bool hDRModeChangeRequested = hDROutputSettings.HDRModeChangeRequested;
			if (!hDRModeChangeRequested)
			{
				int num2 = hdrRequestsLeft - 1;
				hdrRequestsLeft = num2;
				bool flag3 = useHdrOutput == hDRModeChangeRequested;
				object message2 = "Requesting SDR display output.";
				if (!flag3)
				{
					message2 = "Requesting HDR display output.";
				}
				if (obj2 == null)
				{
				}
				Debug.Log(message2);
				hDROutputSettings.RequestHDRModeChange(useHdrOutput);
			}
		}
		else
		{
			hdrRequestsLeft = 2;
		}
	}

	private Vector2Int GetResolution()
	{
		//IL_0045: Invalid comparison between VT and I4
		//IL_028a: Expected VT, but got I8
		//IL_0093: Expected I, but got Obj
		//IL_00a3: Expected Obj, but got I
		//IL_00ab: Expected VT, but got Obj
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c7: Expected Obj, but got I4
		//IL_00d0: Expected Obj, but got I4
		//IL_00d9: Expected Obj, but got I4
		//IL_01f5: Expected Obj, but got I
		//IL_01fd: Invalid comparison between VT and Obj
		//IL_0230: Expected Obj, but got VT
		//IL_029d: Expected VT, but got Obj
		//IL_010f: Invalid comparison between I and VT
		//IL_0176: Invalid comparison between I and VT
		//IL_01e0: Expected VT, but got I
		//IL_013c: Expected Obj, but got I
		//IL_014a: Expected Obj, but got VT
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected Obj, but got Unknown
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected Obj, but got Unknown
		//IL_019a: Invalid comparison between I and VT
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		ISettingsService settingsService = this.settingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si ebp,xmm0\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
		Vector2Int vector2Int = default;
		object obj = default;
		Vector2Int vector2Int2;
		if (vector2Int > (object)0 && (nint)obj > 0)
		{
			Resolution[] resolutions = Screen.resolutions;
			nint num = (nint)typeof(Vector2Int);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r15_v5 (Il2CppClass<UnityEngine.Vector2Int>)+98]");
			object obj2 = 0;
			vector2Int2 = (Vector2Int)obj2;
			object obj3 = resolutions + 36;
			object obj4 = 0;
			object obj5 = 18;
			object obj6 = 0;
			object obj7 = default;
			while (true)
			{
				if ((nint)obj6 < resolutions.Length)
				{
					if ((nint)obj4 < resolutions.Length)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r11_v4-4]");
						if ((object)0 == (object)vector2Int)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r11_v4-4]");
							obj5 = (nint)0 >> 32;
							settingsService = (ISettingsService)(vector2Int >> 32);
							if (obj5 == settingsService)
							{
								goto IL_024f;
							}
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r11_v4-4]");
						if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0) <= System.Runtime.CompilerServices.Unsafe.As<Vector2Int, UIntPtr>(ref vector2Int2))
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r11_v4-4]");
							if ((object)0 != (object)vector2Int2 || System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7))
							{
								goto IL_029d;
							}
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v128 @ r11_v4-4]");
						vector2Int2 = (Vector2Int)0;
						goto IL_029d;
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					return (Vector2Int)ex;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r15_v5 (Il2CppClass<UnityEngine.Vector2Int>)+98]");
				object obj8 = 0;
				if (vector2Int2 != (Vector2Int)obj8)
				{
					break;
				}
				object obj9 = obj8 >> 32;
				object obj10 = vector2Int2 >> 32;
				if (obj10 != obj9)
				{
					break;
				}
				goto IL_024f;
				IL_029d:
				obj4++;
				obj3 += 16;
				obj6 = obj4;
				continue;
				IL_024f:
				vector2Int2 = vector2Int;
				break;
			}
		}
		else
		{
			DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
			DisplayInfo mainWindowDisplayInfo2 = Screen.mainWindowDisplayInfo;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"psrldq xmm6,8\"");
			vector2Int2 = (Vector2Int)mainWindowDisplayInfo.handle;
		}
		return vector2Int2;
	}

	private void ApplyQuality()
	{
		//IL_0451: Expected I4, but got Obj
		//IL_000d: Expected I, but got Obj
		//IL_009c: Expected I, but got Obj
		//IL_00be: Expected I, but got Obj
		//IL_0045: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I4
		//IL_03f7: Expected Obj, but got I
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Expected Obj, but got Unknown
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_026e: Expected I, but got Obj
		//IL_0136: Expected I, but got Obj
		//IL_0153: Expected I, but got Obj
		//IL_0164: Expected I4, but got Obj
		//IL_02ba: Expected I, but got Obj
		//IL_017a: Expected I, but got Obj
		//IL_018a: Expected Obj, but got I
		//IL_01b6: Expected I, but got Obj
		//IL_01be: Expected I4, but got Obj
		//IL_01dc: Expected Obj, but got I
		//IL_0209: Expected I, but got Obj
		//IL_0211: Expected I4, but got Obj
		//IL_034d: Expected I, but got Obj
		//IL_036f: Expected I4, but got Obj
		//IL_023b: Expected I4, but got Obj
		//IL_025f: Expected I4, but got Obj
		ISettingsService settingsService = this.settingsService;
		bool flag = this.settingsService == null;
		int num = (int)this;
		object obj9 = default;
		if (!flag)
		{
			nint num2 = (nint)settingsService;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v3 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
			if ((nint)0 >= (nint)0)
			{
				goto IL_0085;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v3 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+90]");
			object obj = 0;
			object obj2 = 0;
			while (true)
			{
				object obj3 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ r8_v15+v185 @ rax_v34*8]");
				if (0 == (nint)typeof(ISettingsService))
				{
					break;
				}
				obj2++;
				object obj4 = obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v3 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
				if ((nint)obj4 < 0)
				{
					continue;
				}
				goto IL_0085;
			}
			object obj5 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v182 @ r8_v15+8+v243 @ rcx_v28*8]");
			object obj6 = (nint)0 + (nint)8;
			object obj7 = obj6 + 19;
			object obj8 = obj7 << 4;
			obj9 = obj8 + num2;
			goto IL_0094;
		}
		goto IL_0425;
		IL_0425:
		throw new NullReferenceException();
		IL_0085:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0094;
		IL_0094:
		nint num3 = (nint)obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v240 @ rax_v6] (should have been resolved before IL gen)");
		int num4 = default;
		QualitySettings.SetQualityLevel(num4, applyExpensiveChanges: true);
		nint num5 = (nint)this.settingsService;
		bool flag2 = this.settingsService == null;
		num = num4;
		if (!flag2)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si ecx,xmm0\"");
			RenderPipelineAsset renderPipelineAssetAt = QualitySettings.GetRenderPipelineAssetAt(9);
			QualitySettings.renderPipeline = renderPipelineAssetAt;
			int graphicsDeviceVendorID = SystemInfo.graphicsDeviceVendorID;
			bool flag3 = graphicsDeviceVendorID != 32902;
			num3 = 23;
			num = 0;
			if (flag3)
			{
				goto IL_0264;
			}
			RenderPipelineAsset currentRenderPipeline = GraphicsSettings.currentRenderPipeline;
			nint num6 = (nint)typeof(UniversalRenderPipelineAsset);
			bool flag4 = (object)currentRenderPipeline == null;
			num5 = (nint)typeof(UniversalRenderPipelineAsset);
			num3 = 23;
			num = (int)currentRenderPipeline;
			if (!flag4)
			{
				num3 = (nint)currentRenderPipeline;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r8_v11 (Il2CppClass<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>)+128]");
				object obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r9_v1 (Il2CppClass<UnityEngine.Rendering.RenderPipelineAsset>)+128]");
				nint num7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v61 @ r8_v11 (Il2CppClass<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>)+128]");
				bool flag5 = num7 < 0;
				num5 = (nint)typeof(UniversalRenderPipelineAsset);
				num = (int)currentRenderPipeline;
				if (!flag5)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r9_v1 (Il2CppClass<UnityEngine.Rendering.RenderPipelineAsset>)+A8]");
					object obj11 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ rax_v25+FFFFFFF8+v267 @ rax_v24*8]");
					bool flag6 = 0 != (nint)typeof(UniversalRenderPipelineAsset);
					num5 = (nint)typeof(UniversalRenderPipelineAsset);
					num = (int)currentRenderPipeline;
					if (!flag6)
					{
						bool flag7 = !((UniversalRenderPipelineAsset)currentRenderPipeline).m_GPUResidentDrawerEnableOcclusionCullingInCameras;
						num = (int)currentRenderPipeline;
						if (!flag7)
						{
							((UniversalRenderPipelineAsset)currentRenderPipeline).gpuResidentDrawerEnableOcclusionCullingInCameras = false;
							num = (int)currentRenderPipeline;
						}
						goto IL_0264;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
				return;
			}
		}
		goto IL_0425;
		IL_0264:
		num5 = (nint)this.settingsService;
		if (this.settingsService != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si ecx,xmm0\"");
			QualitySettings.globalTextureMipmapLimit = 9;
			num5 = (nint)cameraService;
			bool flag8 = cameraService == null;
			num3 = 25;
			num = 9;
			if (!flag8)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				CameraAgent cameraAgent = default;
				bool flag9 = (object)cameraAgent == null;
				num3 = 25;
				num = 0;
				if (!flag9)
				{
					Camera camera = cameraAgent.Camera;
					UniversalAdditionalCameraData universalAdditionalCameraData = CameraExtensions.GetUniversalAdditionalCameraData(camera);
					num5 = (nint)this.settingsService;
					bool flag10 = this.settingsService == null;
					num3 = 25;
					num = (int)camera;
					if (!flag10)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
						Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
						bool flag11 = (object)universalAdditionalCameraData == null;
						num3 = 24;
						num = 9;
						if (!flag11)
						{
							AntialiasingMode antialiasing = default;
							universalAdditionalCameraData.m_Antialiasing = antialiasing;
							ApplyAmbientOcclusion();
							return;
						}
					}
				}
			}
		}
		goto IL_0425;
	}

	private void ApplyAmbientOcclusion()
	{
		//IL_0043: Expected Obj, but got I4
		//IL_004c: Expected Obj, but got I4
		//IL_0055: Expected Obj, but got I4
		//IL_005e: Expected Obj, but got I4
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected Obj, but got Unknown
		//IL_0092: Expected I, but got Obj
		//IL_00a0: Expected I, but got Obj
		//IL_00b0: Expected Obj, but got I
		//IL_019e: Expected I, but got Obj
		//IL_01b6: Expected Obj, but got I
		//IL_00ec: Expected Obj, but got I
		//IL_01f2: Expected Obj, but got I
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected Obj, but got Unknown
		//IL_0164: Expected Obj, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		bool rendererFeatureActive = default;
		SetRendererFeatureActive<ScreenSpaceAmbientOcclusion>(rendererFeatureActive);
		SetRendererFeatureActive<ContactShadowFeature>(rendererFeatureActive);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		List<ScriptableRendererFeature> rendererFeatures = GetRendererFeatures();
		object obj = 0;
		object obj2 = 0;
		object obj3 = 64;
		object obj4 = 0;
		ScreenSpaceAmbientOcclusion screenSpaceAmbientOcclusion = default;
		object obj7 = default;
		object obj8 = default;
		while ((nint)obj4 < rendererFeatures._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if ((object)screenSpaceAmbientOcclusion != null)
			{
				nint num = (nint)screenSpaceAmbientOcclusion;
				nint num2 = (nint)typeof(ScreenSpaceAmbientOcclusion);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ rdx_v12 (Il2CppClass<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion>)+128]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ r8_v10 (Il2CppClass<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion>)+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ rdx_v12 (Il2CppClass<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ r8_v10 (Il2CppClass<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion>)+A8]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v290 @ rax_v15+FFFFFFF8+v274 @ rax_v14*8]");
					if (0 == (nint)typeof(ScreenSpaceAmbientOcclusion))
					{
						float authoredIntensity = GetAuthoredIntensity(screenSpaceAmbientOcclusion);
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
						if (obj2 == null)
						{
							obj2 = 1;
						}
						float intensity = (float)obj7 * authoredIntensity;
						ScreenSpaceAmbientOcclusionExtensions.SetIntensity(screenSpaceAmbientOcclusion, intensity);
						obj++;
						obj4 = obj;
						continue;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (obj8 != null)
			{
				nint num4 = (nint)typeof(ContactShadowFeature);
				obj3 = obj8;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ r8_v9 (Il2CppClass<GameScripts.Rendering.ContactShadowFeature>)+128]");
				object obj9 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r9_v5+128]");
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ r8_v9 (Il2CppClass<GameScripts.Rendering.ContactShadowFeature>)+128]");
				if (num5 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v218 @ r9_v5+A8]");
					object obj10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v348 @ rcx_v17+FFFFFFF8+v333 @ rcx_v16*8]");
					if (0 != (nint)typeof(ContactShadowFeature))
					{
					}
				}
			}
			obj++;
			obj4 = obj;
		}
	}

	private void SetAmbientOcclusionAmount(float amount)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected Obj, but got Unknown
		//IL_0054: Expected I, but got Obj
		//IL_0062: Expected I, but got Obj
		//IL_0072: Expected Obj, but got I
		//IL_0160: Expected I, but got Obj
		//IL_0178: Expected Obj, but got I
		//IL_00ae: Expected Obj, but got I
		//IL_01b4: Expected Obj, but got I
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_0126: Expected Obj, but got I4
		List<ScriptableRendererFeature> rendererFeatures = GetRendererFeatures();
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		ScreenSpaceAmbientOcclusion screenSpaceAmbientOcclusion = default;
		object obj6 = default;
		while ((nint)obj3 < rendererFeatures._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if ((object)screenSpaceAmbientOcclusion != null)
			{
				nint num = (nint)screenSpaceAmbientOcclusion;
				nint num2 = (nint)typeof(ScreenSpaceAmbientOcclusion);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ rdx_v7 (Il2CppClass<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion>)+128]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r8_v7 (Il2CppClass<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion>)+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v205 @ rdx_v7 (Il2CppClass<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v204 @ r8_v7 (Il2CppClass<UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion>)+A8]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v222 @ rax_v9+FFFFFFF8+v206 @ rax_v8*8]");
					if (0 == (nint)typeof(ScreenSpaceAmbientOcclusion))
					{
						float authoredIntensity = GetAuthoredIntensity(screenSpaceAmbientOcclusion);
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803C0BB0");
						if (obj == null)
						{
							obj = 1;
						}
						float intensity = amount * authoredIntensity;
						ScreenSpaceAmbientOcclusionExtensions.SetIntensity(screenSpaceAmbientOcclusion, intensity);
						obj2++;
						obj3 = obj2;
						continue;
					}
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (obj6 != null)
			{
				nint num4 = (nint)typeof(ContactShadowFeature);
				object obj7 = obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r8_v6 (Il2CppClass<GameScripts.Rendering.ContactShadowFeature>)+128]");
				object obj8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r9_v2+128]");
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ r8_v6 (Il2CppClass<GameScripts.Rendering.ContactShadowFeature>)+128]");
				if (num5 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ r9_v2+A8]");
					object obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v280 @ rcx_v11+FFFFFFF8+v265 @ rcx_v10*8]");
					if (0 != (nint)typeof(ContactShadowFeature))
					{
					}
				}
			}
			obj2++;
			obj3 = obj2;
		}
	}

	private float GetAuthoredIntensity(ScreenSpaceAmbientOcclusion occlusion)
	{
		if (authoredOcclusionIntensities != null)
		{
			float intensity = default;
			if (!authoredOcclusionIntensities.TryGetValue(occlusion, out var _))
			{
				intensity = ScreenSpaceAmbientOcclusionExtensions.GetIntensity(occlusion);
				if (authoredOcclusionIntensities == null)
				{
					goto IL_0078;
				}
				((Dictionary<System.__Canon, float>)(object)authoredOcclusionIntensities).set_Item((System.__Canon)(object)occlusion, intensity);
			}
			return intensity;
		}
		goto IL_0078;
		IL_0078:
		throw new NullReferenceException();
	}

	private void DisableGpuOcclusionCullingOnIntel()
	{
		//IL_0021: Expected I, but got Obj
		//IL_002e: Expected I, but got Obj
		//IL_003e: Expected Obj, but got I
		//IL_007a: Expected Obj, but got I
		int graphicsDeviceVendorID = SystemInfo.graphicsDeviceVendorID;
		if (graphicsDeviceVendorID != 32902)
		{
			return;
		}
		RenderPipelineAsset currentRenderPipeline = GraphicsSettings.currentRenderPipeline;
		nint num = (nint)typeof(UniversalRenderPipelineAsset);
		nint num2 = (nint)currentRenderPipeline;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r8_v2 (Il2CppClass<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>)+128]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r9_v3 (Il2CppClass<UnityEngine.Rendering.RenderPipelineAsset>)+128]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ r8_v2 (Il2CppClass<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>)+128]");
		if (num3 >= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r9_v3 (Il2CppClass<UnityEngine.Rendering.RenderPipelineAsset>)+A8]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v10+FFFFFFF8+v130 @ rax_v9*8]");
			if (0 == (nint)typeof(UniversalRenderPipelineAsset))
			{
				if (((UniversalRenderPipelineAsset)currentRenderPipeline).m_GPUResidentDrawerEnableOcclusionCullingInCameras)
				{
					((UniversalRenderPipelineAsset)currentRenderPipeline).gpuResidentDrawerEnableOcclusionCullingInCameras = false;
				}
				return;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private void ApplyBrightness()
	{
		//IL_001c: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		//IL_005d: Expected Obj, but got I4
		//IL_01cb: Expected Obj, but got I
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected Obj, but got Unknown
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected Obj, but got Unknown
		//IL_0252: Expected Obj, but got I4
		//IL_025b: Expected Obj, but got I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected Obj, but got Unknown
		//IL_011d: Expected I, but got Obj
		//IL_0135: Expected Obj, but got I
		//IL_0171: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
		ISettingsService settingsService = this.settingsService;
		nint num = (nint)settingsService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v2 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_0094;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v2 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ r8_v13+v211 @ rax_v17*8]");
			if (0 == (nint)typeof(ISettingsService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ r10_v2 (Il2CppClass<GameScripts.Services.SettingsService.ISettingsService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_0094;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ r8_v13+8+v269 @ rcx_v24*8]");
		object obj6 = (nint)0 + (nint)12;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00a3;
		IL_0094:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00a3;
		IL_00a3:
		object obj10 = obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v266 @ rax_v6] (should have been resolved before IL gen)");
		SettingsConfig.SettingConfig settingConfig = default;
		float value = default;
		float sliderPosition = settingConfig.GetSliderPosition(value);
		float exponent = brightnessConfig.GetExponent(sliderPosition);
		List<ScriptableRendererFeature> rendererFeatures = GetRendererFeatures();
		object obj11 = 0;
		object obj12 = 0;
		object obj13 = default;
		while ((nint)obj11 < rendererFeatures._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (obj13 != null)
			{
				nint num2 = (nint)typeof(BrightnessFeature);
				obj10 = obj13;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v345 @ r8_v10 (Il2CppClass<GameScripts.Rendering.BrightnessFeature>)+128]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v304 @ r9_v6+128]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v345 @ r8_v10 (Il2CppClass<GameScripts.Rendering.BrightnessFeature>)+128]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v304 @ r9_v6+A8]");
					object obj15 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v362 @ rcx_v18+FFFFFFF8+v347 @ rcx_v17*8]");
					if (0 != (nint)typeof(BrightnessFeature))
					{
					}
				}
			}
			obj12++;
			obj11 = obj12;
		}
	}

	private void ShowHdrBrightnessChange(SettingId id)
	{
		if (id == SettingId.HdrBrightness)
		{
			ApplyHdrBrightness();
		}
	}

	private void ApplyHdrBrightness()
	{
		//IL_0107: Expected I, but got Obj
		//IL_0183: Expected Obj, but got I
		//IL_0016: Expected Obj, but got I
		//IL_004e: Expected Obj, but got I
		//IL_0065: Expected I, but got Obj
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_0122: Expected Obj, but got I
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		//IL_0157: Invalid comparison between F4 and I
		//IL_0190: Invalid comparison between F4 and Obj
		//IL_00da: Expected F4, but got I
		//IL_00f4: Expected Obj, but got I
		nint num = (nint)typeof(HDROutputSettings);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v5 (Il2CppClass<UnityEngine.HDROutputSettings>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rax_v6+8]");
		if (((HDROutputSettings)0).available)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rax_v6+8]");
			float paperWhiteNits = ((HDROutputSettings)0).paperWhiteNits;
			nint num2 = (nint)typeof(Mathf);
			float num4 = default;
			float num3 = num4 - paperWhiteNits;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj2 = paperWhiteNits & 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj3 = num4 & 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3))
			{
				obj2 = obj3;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ rax_v12 (Il2CppClass<UnityEngine.Mathf>)+98]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [182F47C70]");
			object obj5 = num3 & 0;
			float num5 = (float)obj2 * 1E-06f;
			float num6 = num5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rdx_v6+4]");
			if (num6 < 0f)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rdx_v6+4]");
				num5 = 0f;
			}
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rax_v6+8]");
				((HDROutputSettings)0).paperWhiteNits = num4;
			}
		}
	}

	private static void SetBrightnessExponent(float exponent)
	{
		//IL_00fc: Expected Obj, but got I4
		//IL_0105: Expected Obj, but got I4
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_005e: Expected I, but got Obj
		//IL_0076: Expected Obj, but got I
		//IL_00b2: Expected Obj, but got I
		List<ScriptableRendererFeature> rendererFeatures = GetRendererFeatures();
		object obj = 0;
		object obj2 = 0;
		object obj3 = default;
		while ((nint)obj2 < rendererFeatures._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if (obj3 != null)
			{
				nint num = (nint)typeof(BrightnessFeature);
				object obj4 = obj3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r8_v4 (Il2CppClass<GameScripts.Rendering.BrightnessFeature>)+128]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r9_v2+128]");
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r8_v4 (Il2CppClass<GameScripts.Rendering.BrightnessFeature>)+128]");
				if (num2 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r9_v2+A8]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ rcx_v9+FFFFFFF8+v129 @ rcx_v8*8]");
					if (0 != (nint)typeof(BrightnessFeature))
					{
					}
				}
			}
			obj++;
			obj2 = obj;
		}
	}

	private void ApplyFrameRate()
	{
		//IL_0047: Expected I4, but got I8
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		int num = default;
		QualitySettings.vSyncCount = num;
		int targetFrameRate;
		if (num != 0)
		{
			targetFrameRate = -1;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015550");
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si ebx,xmm0\"");
			targetFrameRate = num;
		}
		Application.targetFrameRate = targetFrameRate;
	}

	private static void SetRendererFeatureActive<T>(bool isActive) where T : ScriptableRendererFeature
	{
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		List<ScriptableRendererFeature> rendererFeatures = GetRendererFeatures();
		object obj = 0;
		object obj2 = 0;
		object obj3 = default;
		while ((nint)obj2 < rendererFeatures._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
			if (obj3 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v9+18]");
				if ((nint)0 != (isActive ? 1 : 0))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				}
			}
			obj++;
			obj2 = obj;
		}
	}

	private unsafe static List<ScriptableRendererFeature> GetRendererFeatures()
	{
		//IL_001c: Expected I, but got Obj
		//IL_0039: Expected I, but got Obj
		//IL_004f: Expected I, but got Obj
		//IL_005f: Expected Obj, but got I
		//IL_008b: Expected I, but got Obj
		//IL_00a9: Expected Obj, but got I
		//IL_00d6: Expected I, but got Obj
		//IL_00ed: Expected Obj, but got Ref
		//IL_012f: Expected Obj, but got I
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		//IL_016a: Expected Obj, but got VT
		//IL_0173: Expected Obj, but got I4
		//IL_0178: Expected I, but got Obj
		//IL_0180: Expected I, but got Obj
		//IL_018d: Expected I, but got Obj
		//IL_01dc: Expected Obj, but got I
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected Obj, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected Obj, but got Unknown
		List<ScriptableRendererFeature> list = new List<ScriptableRendererFeature>();
		RenderPipelineAsset currentRenderPipeline = GraphicsSettings.currentRenderPipeline;
		nint num = (nint)typeof(UniversalRenderPipelineAsset);
		bool flag = (object)currentRenderPipeline == null;
		nint num2 = (nint)typeof(UniversalRenderPipelineAsset);
		if (!flag)
		{
			nint num3 = (nint)currentRenderPipeline;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rdx_v2 (Il2CppClass<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>)+128]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v2 (Il2CppClass<UnityEngine.Rendering.RenderPipelineAsset>)+128]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v62 @ rdx_v2 (Il2CppClass<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>)+128]");
			bool flag2 = num4 < 0;
			num2 = (nint)typeof(UniversalRenderPipelineAsset);
			if (!flag2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ r8_v2 (Il2CppClass<UnityEngine.Rendering.RenderPipelineAsset>)+A8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v138 @ rax_v13+FFFFFFF8+v75 @ rax_v12*8]");
				bool flag3 = 0 != (nint)typeof(UniversalRenderPipelineAsset);
				num2 = (nint)typeof(UniversalRenderPipelineAsset);
				if (!flag3)
				{
					object obj3 = default;
					ReadOnlySpan<ScriptableRendererData> rendererDataList = ((UniversalRenderPipelineAsset)(&obj3)).rendererDataList;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ rax_v14 (System.ReadOnlySpan`1<UnityEngine.Rendering.Universal.ScriptableRendererData>)+8]");
					if ((nint)0 <= (nint)0)
					{
						goto IL_0294;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ rax_v14 (System.ReadOnlySpan`1<UnityEngine.Rendering.Universal.ScriptableRendererData>)+8]");
					object obj4 = -0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ rax_v14 (System.ReadOnlySpan`1<UnityEngine.Rendering.Universal.ScriptableRendererData>)+8]");
					object obj5 = 0 & obj4;
					bool flag4 = (nint)obj5 < 0;
					bool flag5 = (nint)obj4 < 0;
					object obj6 = rendererDataList;
					object obj7 = 0;
					num3 = unchecked((nint)null);
					num2 = (nint)currentRenderPipeline;
					while (true)
					{
						if (flag5 != flag4)
						{
							num2 = (nint)obj6;
							if (obj6 == null || list == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ rdx_v4 (Il2CppClass<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>)+30]");
							((List<System.__Canon>)(object)list).AddRange((IEnumerable<System.__Canon>)0);
							obj7++;
							obj6 += 8;
							object obj8 = obj7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ rax_v14 (System.ReadOnlySpan`1<UnityEngine.Rendering.Universal.ScriptableRendererData>)+8]");
							object obj9 = obj8 - 0;
							object obj10 = obj7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ rax_v14 (System.ReadOnlySpan`1<UnityEngine.Rendering.Universal.ScriptableRendererData>)+8]");
							object obj11 = obj10 ^ 0;
							object obj12 = obj7 ^ obj9;
							object obj13 = obj11 & obj12;
							flag4 = (nint)obj13 < 0;
							flag5 = (nint)obj9 < 0;
							object obj14 = obj7;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ rax_v14 (System.ReadOnlySpan`1<UnityEngine.Rendering.Universal.ScriptableRendererData>)+8]");
							bool flag6 = (nint)obj14 < 0;
							num3 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ rdx_v4 (Il2CppClass<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>)+30]");
							num2 = 0;
							if (flag6)
							{
								continue;
							}
							goto IL_0294;
						}
						throw new IndexOutOfRangeException();
					}
					goto IL_0299;
				}
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
			List<ScriptableRendererFeature> result = default;
			return result;
		}
		goto IL_0299;
		IL_0294:
		return list;
		IL_0299:
		throw new NullReferenceException();
	}

	public GraphicsSettingsService()
	{
		//IL_002d: Expected I4, but got I8
		List<DisplayInfo> list = new List<DisplayInfo>();
		displays = list;
		Dictionary<ScreenSpaceAmbientOcclusion, float> dictionary = new Dictionary<ScreenSpaceAmbientOcclusion, float>();
		authoredOcclusionIntensities = dictionary;
		resolutionChangeFrame = -1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
