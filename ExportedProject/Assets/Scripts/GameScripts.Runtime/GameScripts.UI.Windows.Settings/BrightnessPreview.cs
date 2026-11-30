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
		// [recovered] static initializer
		private static readonly int ExponentId = Shader.PropertyToID("_Exponent");

		[SerializeField]
		private RectTransform card;

		[SerializeField]
		private Image still;

		[SerializeField]
		private RectTransform row;

		[SerializeField]
		private RectTransform viewport;

		// [recovered] ctor initializers (gap, hideDelay, corners)
		[SerializeField]
		private float gap = 8f;

		[SerializeField]
		[Unit(Units.Second)]
		private float hideDelay = 0.6f;

		private readonly Vector3[] corners = new Vector3[4];

		private ISettingsService settingsService;

		private IGraphicsSettingsService graphicsSettingsService;

		private Material stillMaterial;

		private Tween hiding;

		[Inject]
		// [recovered]
		private void Construct(ISettingsService settingsService, IGraphicsSettingsService graphicsSettingsService)
		{
			this.settingsService = settingsService;
			this.graphicsSettingsService = graphicsSettingsService;
		}

		// [recovered]
		private void Start()
		{
			stillMaterial = new Material(still.material);
			still.material = stillMaterial;
			settingsService.OnSettingChanged += ShowWhileBrightnessChanges;
		}

		// [recovered]
		private void OnDestroy()
		{
			if (settingsService != null)
			{
				settingsService.OnSettingChanged -= ShowWhileBrightnessChanges;
			}
			hiding?.Kill();
			Object.Destroy(stillMaterial);
		}

		// [recovered]
		private void LateUpdate()
		{
			if (IsVisible)
			{
				HangBesideRow();
			}
		}

		// [recovered]
		public void Show()
		{
			PaintStill();
			HangBesideRow();
			ShowRoot();
		}

		// [recovered]
		public void Hide()
		{
			HideRoot();
		}

		// [recovered]
		private void ShowWhileBrightnessChanges(SettingId id)
		{
			if (id == SettingId.Brightness)
			{
				Show();
				hiding?.Kill();
				hiding = DOVirtual.DelayedCall(hideDelay, Hide).SetUpdate(true).SetLink(gameObject);
			}
		}

		// [recovered]
		private void PaintStill()
		{
			stillMaterial.SetFloat(ExponentId, graphicsSettingsService.GetBrightnessExponent(settingsService.GetValue(SettingId.Brightness)));
			still.SetMaterialDirty();
		}

		// [recovered] (from x86: places the card above or below the brightness row, clamped inside the viewport)
		private void HangBesideRow()
		{
			RectTransform parent = (RectTransform)transform;
			row.GetWorldCorners(corners);
			Vector3 rowTop = parent.InverseTransformPoint((corners[1] + corners[2]) * 0.5f);
			Vector3 rowBottom = parent.InverseTransformPoint((corners[0] + corners[3]) * 0.5f);
			viewport.GetWorldCorners(corners);
			Vector3 viewMin = parent.InverseTransformPoint(corners[0]);
			Vector3 viewMax = parent.InverseTransformPoint(corners[2]);
			Rect rect = card.rect;
			float spaceAbove = viewMax.y - rowTop.y - gap;
			bool above = spaceAbove >= rect.height || spaceAbove >= rowBottom.y - gap - viewMin.y;
			float x = Mathf.Clamp(rowTop.x, viewMin.x + rect.width * 0.5f, viewMax.x - rect.width * 0.5f);
			card.pivot = new Vector2(0.5f, above ? 0f : 1f);
			float y = above ? (rowTop.y + gap) : (rowBottom.y - gap);
			card.anchoredPosition = new Vector2(x, y);
		}
	}
}
