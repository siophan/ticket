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

		private readonly List<DisplayInfo> displays;

		private readonly Dictionary<ScreenSpaceAmbientOcclusion, float> authoredOcclusionIntensities;

		private AsyncOperation movingWindow;

		private DisplayInfo hdrDisplay;

		private float nextHdrDisplayCheck;

		private int resolutionChangeFrame;

		private int hdrRequestsLeft;

		private bool useHdrOutput;

		private bool wasHdrActive;

		[CompilerGenerated]
		private Action m_OnVideoSettingsApplied;

		public float FieldOfView { get; private set; }

		public event Action OnVideoSettingsApplied
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Inject]
		private void Construct(ISettingsService settingsService, ICameraService cameraService, IConfigsProvider configsProvider, IUpdateProvider updateProvider)
		{
		}

		public void Initialize()
		{
		}

		public void ApplyVideoSettings()
		{
		}

		public float GetBrightnessExponent(float brightness)
		{
			return 0f;
		}

		public void SetShadowDistance(float newDistance)
		{
		}

		public void SetFogDistance(float start, float end)
		{
		}

		public void SetFogColor(Color color)
		{
		}

		private void ApplyDisplay()
		{
		}

		private void SetResolution(FullScreenMode screenMode)
		{
		}

		private void Update()
		{
		}

		private void UpdateHdrOutput()
		{
		}

		private Vector2Int GetResolution()
		{
			return default;
		}

		private void ApplyQuality()
		{
		}

		private void ApplyAmbientOcclusion()
		{
		}

		private void SetAmbientOcclusionAmount(float amount)
		{
		}

		private float GetAuthoredIntensity(ScreenSpaceAmbientOcclusion occlusion)
		{
			return 0f;
		}

		private void DisableGpuOcclusionCullingOnIntel()
		{
		}

		private void ApplyBrightness()
		{
		}

		private void ShowHdrBrightnessChange(SettingId id)
		{
		}

		private void ApplyHdrBrightness()
		{
		}

		private static void SetBrightnessExponent(float exponent)
		{
		}

		private void ApplyFrameRate()
		{
		}

		private static void SetRendererFeatureActive<T>(bool isActive) where T : ScriptableRendererFeature
		{
		}

		private static List<ScriptableRendererFeature> GetRendererFeatures()
		{
			return null;
		}
	}
}
