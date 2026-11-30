using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.GraphicsSettingsService;
using GameScripts.Services.SettingsService;
using GameScripts.UI.Common;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Windows.Settings
{
	public class BrightnessPreview : UIPanel, IInjectable
	{
		private static readonly int ExponentId;

		[SerializeField]
		private RectTransform card;

		[SerializeField]
		private Image still;

		[SerializeField]
		private RectTransform row;

		[SerializeField]
		private RectTransform viewport;

		[SerializeField]
		private float gap;

		[SerializeField]
		[Unit(Units.Second)]
		private float hideDelay;

		private readonly Vector3[] corners;

		private ISettingsService settingsService;

		private IGraphicsSettingsService graphicsSettingsService;

		private Material stillMaterial;

		private Tween hiding;

		[Inject]
		private void Construct(ISettingsService settingsService, IGraphicsSettingsService graphicsSettingsService)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void LateUpdate()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		private void ShowWhileBrightnessChanges(SettingId id)
		{
		}

		private void PaintStill()
		{
		}

		private void HangBesideRow()
		{
		}
	}
}
