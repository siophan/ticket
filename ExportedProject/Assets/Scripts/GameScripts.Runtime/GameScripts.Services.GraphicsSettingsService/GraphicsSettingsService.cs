using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Rendering;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.SettingsService;
using GameScripts.Services.UpdateProvider;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GameScripts.Services.GraphicsSettingsService
{
	public class GraphicsSettingsService : IGraphicsSettingsService, IService, IInjectable
	{
		private const int IntelGraphicsVendorId = 32902;

		private const float HdrDisplayCheckInterval = 0.25f;

		private const int HdrRequestLimit = 2;

		private const float OcclusionContrast = 0.6f;

		private ISettingsService settingsService;

		private ICameraService cameraService;

		private IUpdateProvider updateProvider;

		private BrightnessConfig brightnessConfig;

		private readonly List<DisplayInfo> displays = new List<DisplayInfo>();

		private readonly Dictionary<ScreenSpaceAmbientOcclusion, float> authoredOcclusionIntensities = new Dictionary<ScreenSpaceAmbientOcclusion, float>();

		private AsyncOperation movingWindow;

		private DisplayInfo hdrDisplay;

		private float nextHdrDisplayCheck;

		private int resolutionChangeFrame = -1;

		private int hdrRequestsLeft;

		private bool useHdrOutput;

		private bool wasHdrActive;

		[CompilerGenerated]
		private Action m_OnVideoSettingsApplied;

		public float FieldOfView { get; private set; }

		public event Action OnVideoSettingsApplied
		{
			add
			{
				m_OnVideoSettingsApplied = (Action)Delegate.Combine(m_OnVideoSettingsApplied, value);
			}
			remove
			{
				m_OnVideoSettingsApplied = (Action)Delegate.Remove(m_OnVideoSettingsApplied, value);
			}
		}

		// [recovered]
		[Inject]
		private void Construct(ISettingsService settingsService, ICameraService cameraService, IConfigsProvider configsProvider, IUpdateProvider updateProvider)
		{
			this.settingsService = settingsService;
			this.cameraService = cameraService;
			this.updateProvider = updateProvider;
			brightnessConfig = configsProvider.GetConfig<BrightnessConfig>();
		}

		// [recovered]
		public void Initialize()
		{
			ApplyVideoSettings();
			updateProvider.OnUpdate -= Update;
			updateProvider.OnUpdate += Update;
			settingsService.OnSettingChanged -= ShowHdrBrightnessChange;
			settingsService.OnSettingChanged += ShowHdrBrightnessChange;
		}

		// [recovered]
		public void ApplyVideoSettings()
		{
			ApplyDisplay();
			ApplyQuality();
			ApplyBrightness();
			ApplyHdrBrightness();
			ApplyFrameRate();
			useHdrOutput = settingsService.IsOn(SettingId.HdrOutput);
			hdrRequestsLeft = HdrRequestLimit;
			nextHdrDisplayCheck = 0f;
			FieldOfView = settingsService.GetValue(SettingId.FieldOfView);
			m_OnVideoSettingsApplied?.Invoke();
		}

		// [recovered]
		public float GetBrightnessExponent(float brightness)
		{
			float sliderPosition = settingsService.GetConfig(SettingId.Brightness).GetSliderPosition(brightness);
			return brightnessConfig.GetExponent(sliderPosition);
		}

		// [recovered]
		public void SetShadowDistance(float newDistance)
		{
			QualitySettings.shadowDistance = newDistance;
		}

		// [recovered]
		public void SetFogDistance(float start, float end)
		{
			RenderSettings.fogStartDistance = start;
			RenderSettings.fogEndDistance = end;
		}

		// [recovered]
		public void SetFogColor(Color color)
		{
			RenderSettings.fogColor = color;
		}

		// [recovered:inferred] the early-out call is unresolved in Cpp2IL; taken to be Application.isEditor
		private void ApplyDisplay()
		{
			if (Application.isEditor)
			{
				return;
			}
			FullScreenMode screenMode = (FullScreenMode)(int)settingsService.GetChoiceValue(SettingId.ScreenMode);
			int monitor = (int)settingsService.GetValue(SettingId.Monitor);
			Screen.GetDisplayLayout(displays);
			if (monitor >= 0 && monitor < displays.Count && !displays[monitor].Equals(Screen.mainWindowDisplayInfo))
			{
				DisplayInfo display = displays[monitor];
				movingWindow = Screen.MoveMainWindowTo(in display, Vector2Int.zero);
				movingWindow.completed += _ => SetResolution(screenMode);
				return;
			}
			SetResolution(screenMode);
		}

		// [recovered]
		private void SetResolution(FullScreenMode screenMode)
		{
			Vector2Int resolution = GetResolution();
			// [recovered:dev] not in the original: -recoveryWindowed keeps the player in a 1600x900 window for automated play sessions
			if (Array.IndexOf(Environment.GetCommandLineArgs(), "-recoveryWindowed") >= 0)
			{
				screenMode = FullScreenMode.Windowed;
				resolution = new Vector2Int(1600, 900);
			}
			if (Screen.fullScreenMode == screenMode && Screen.width == resolution.x && Screen.height == resolution.y)
			{
				return;
			}
			Screen.SetResolution(resolution.x, resolution.y, screenMode);
			resolutionChangeFrame = Time.frameCount;
		}

		// [recovered]
		private void Update()
		{
			UpdateHdrOutput();
		}

		// [recovered]
		private void UpdateHdrOutput()
		{
			if (nextHdrDisplayCheck > Time.unscaledTime || (movingWindow != null && !movingWindow.isDone))
			{
				return;
			}
			if (Time.frameCount <= resolutionChangeFrame)
			{
				return;
			}
			nextHdrDisplayCheck = Time.unscaledTime + HdrDisplayCheckInterval;
			HDROutputSettings hdr = HDROutputSettings.main;
			bool available = hdr.available;
			bool isActive = available && hdr.active;
			if (isActive != wasHdrActive)
			{
				wasHdrActive = isActive;
				Debug.Log(isActive ? $"HDR display output active ({hdr.displayColorGamut}, {hdr.graphicsFormat})." : "HDR display output inactive.");
			}
			if (!available)
			{
				hdrRequestsLeft = HdrRequestLimit;
				return;
			}
			ApplyHdrBrightness();
			DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
			if (!mainWindowDisplayInfo.Equals(hdrDisplay) || isActive == useHdrOutput)
			{
				hdrRequestsLeft = HdrRequestLimit;
			}
			hdrDisplay = mainWindowDisplayInfo;
			if (isActive == useHdrOutput || hdrRequestsLeft == 0)
			{
				return;
			}
			if (!hdr.HDRModeChangeRequested)
			{
				hdrRequestsLeft--;
				Debug.Log(useHdrOutput ? "Requesting HDR display output." : "Requesting SDR display output.");
				hdr.RequestHDRModeChange(useHdrOutput);
			}
		}

		// [recovered:inferred] loop compare garbled: exact match wins, otherwise the largest supported resolution
		private Vector2Int GetResolution()
		{
			int width = (int)settingsService.GetValue(SettingId.ResolutionWidth);
			int height = (int)settingsService.GetValue(SettingId.ResolutionHeight);
			Vector2Int requested = new Vector2Int(width, height);
			if (width > 0 && height > 0)
			{
				Vector2Int best = Vector2Int.zero;
				foreach (Resolution resolution in Screen.resolutions)
				{
					if (resolution.width == width && resolution.height == height)
					{
						return requested;
					}
					if (resolution.width > best.x || (resolution.width == best.x && resolution.height > best.y))
					{
						best = new Vector2Int(resolution.width, resolution.height);
					}
				}
				if (best == Vector2Int.zero)
				{
					return requested;
				}
				return best;
			}
			DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
			return new Vector2Int(mainWindowDisplayInfo.width, mainWindowDisplayInfo.height);
		}

		// [recovered:inferred] setting ids of the GetValue calls are partly garbled (shadows -> render pipeline asset index)
		private void ApplyQuality()
		{
			QualitySettings.SetQualityLevel(settingsService.GetChoice(SettingId.QualityPreset), true);
			QualitySettings.renderPipeline = QualitySettings.GetRenderPipelineAssetAt((int)settingsService.GetChoiceValue(SettingId.Shadows));
			DisableGpuOcclusionCullingOnIntel();
			QualitySettings.globalTextureMipmapLimit = (int)settingsService.GetChoiceValue(SettingId.Textures);
			Camera camera = cameraService.MainCamera.Camera;
			UniversalAdditionalCameraData cameraData = camera.GetUniversalAdditionalCameraData();
			cameraData.antialiasing = (AntialiasingMode)(int)settingsService.GetChoiceValue(SettingId.AntiAliasing);
			ApplyAmbientOcclusion();
		}

		// [recovered]
		private void ApplyAmbientOcclusion()
		{
			bool isOn = settingsService.IsOn(SettingId.AmbientOcclusion);
			SetRendererFeatureActive<ScreenSpaceAmbientOcclusion>(isOn);
			SetRendererFeatureActive<ContactShadowFeature>(isOn);
			SetAmbientOcclusionAmount(settingsService.GetValue(SettingId.AmbientOcclusionAmount));
		}

		// [recovered:inferred] Pow exponent and the ContactShadowFeature call are unresolved in Cpp2IL
		private void SetAmbientOcclusionAmount(float amount)
		{
			foreach (ScriptableRendererFeature feature in GetRendererFeatures())
			{
				if (feature is ScreenSpaceAmbientOcclusion occlusion)
				{
					float authoredIntensity = GetAuthoredIntensity(occlusion);
					occlusion.SetIntensity(Mathf.Pow(amount, OcclusionContrast) * authoredIntensity);
				}
				else if (feature is ContactShadowFeature contactShadow)
				{
					contactShadow.SetStrength(amount);
				}
			}
		}

		// [recovered]
		private float GetAuthoredIntensity(ScreenSpaceAmbientOcclusion occlusion)
		{
			if (!authoredOcclusionIntensities.TryGetValue(occlusion, out float intensity))
			{
				intensity = occlusion.GetIntensity();
				authoredOcclusionIntensities[occlusion] = intensity;
			}
			return intensity;
		}

		// [recovered]
		private void DisableGpuOcclusionCullingOnIntel()
		{
			if (SystemInfo.graphicsDeviceVendorID != IntelGraphicsVendorId)
			{
				return;
			}
			UniversalRenderPipelineAsset asset = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
			if (asset.gpuResidentDrawerEnableOcclusionCullingInCameras)
			{
				asset.gpuResidentDrawerEnableOcclusionCullingInCameras = false;
			}
		}

		// [recovered]
		private void ApplyBrightness()
		{
			float brightness = settingsService.GetValue(SettingId.Brightness);
			float sliderPosition = settingsService.GetConfig(SettingId.Brightness).GetSliderPosition(brightness);
			SetBrightnessExponent(brightnessConfig.GetExponent(sliderPosition));
		}

		// [recovered]
		private void ShowHdrBrightnessChange(SettingId id)
		{
			if (id == SettingId.HdrBrightness)
			{
				ApplyHdrBrightness();
			}
		}

		// [recovered]
		private void ApplyHdrBrightness()
		{
			HDROutputSettings hdr = HDROutputSettings.main;
			if (hdr.available)
			{
				float nits = settingsService.GetValue(SettingId.HdrBrightness);
				if (!Mathf.Approximately(nits, hdr.paperWhiteNits))
				{
					hdr.paperWhiteNits = nits;
				}
			}
		}

		// [recovered:inferred] SetExponent call unresolved in Cpp2IL, implied by the BrightnessFeature type check
		private static void SetBrightnessExponent(float exponent)
		{
			foreach (ScriptableRendererFeature feature in GetRendererFeatures())
			{
				if (feature is BrightnessFeature brightnessFeature)
				{
					brightnessFeature.SetExponent(exponent);
				}
			}
		}

		// [recovered] [recovered:fix] choice settings store the choice index; the value comes from ChoiceValues
		// (FrameRateCap 30/60/120/144/240/-1, ScreenMode 1/3, Shadows 1-5): GetValue gave 2 FPS in the Mac build
		private void ApplyFrameRate()
		{
			bool vSync = settingsService.IsOn(SettingId.VSync);
			QualitySettings.vSyncCount = vSync ? 1 : 0;
			Application.targetFrameRate = vSync ? -1 : (int)settingsService.GetChoiceValue(SettingId.FrameRateCap);
		}

		// [recovered]
		private static void SetRendererFeatureActive<T>(bool isActive) where T : ScriptableRendererFeature
		{
			foreach (ScriptableRendererFeature feature in GetRendererFeatures())
			{
				if (feature is T && feature.isActive != isActive)
				{
					feature.SetActive(isActive);
				}
			}
		}

		// [recovered]
		private static List<ScriptableRendererFeature> GetRendererFeatures()
		{
			List<ScriptableRendererFeature> features = new List<ScriptableRendererFeature>();
			if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset asset)
			{
				foreach (ScriptableRendererData rendererData in asset.rendererDataList)
				{
					features.AddRange(rendererData.rendererFeatures);
				}
			}
			return features;
		}
	}
}
