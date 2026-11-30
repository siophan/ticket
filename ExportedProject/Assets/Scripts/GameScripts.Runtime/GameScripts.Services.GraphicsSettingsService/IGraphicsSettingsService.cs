using System;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using UnityEngine;

namespace GameScripts.Services.GraphicsSettingsService
{
	public interface IGraphicsSettingsService : IService, IInjectable
	{
		float FieldOfView { get; }

		event Action OnVideoSettingsApplied;

		void ApplyVideoSettings();

		float GetBrightnessExponent(float brightness);

		void SetShadowDistance(float newDistance);

		void SetFogDistance(float start, float end);

		void Initialize();

		void SetFogColor(Color color);
	}
}
