using System;
using System.Collections.Generic;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Services.InputService;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace GameScripts.UI.Buttons
{
	public class ButtonStateLooks : MonoBehaviour, IInjectable, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
	{
		[Serializable]
		private class LayerLook
		{
			[field: SerializeField]
			public Graphic Layer { get; private set; }

			[field: SerializeField]
			public bool IsVisible { get; private set; } = true; // [recovered] ctor

			[field: SerializeField]
			public Color Color { get; private set; } = new Color(1f, 1f, 1f, 1f); // [recovered] ctor

			public LayerLook()
			{
			}

			public LayerLook(Graphic layer, bool isVisible, Color color)
			{
				// [recovered]
				Layer = layer;
				Color = color;
				IsVisible = isVisible;
			}
		}

		[SerializeField]
		[FormerlySerializedAs("button")]
		private Selectable control;

		[SerializeField]
		private float transitionDuration = 0.1f; // [recovered] ctor

		[SerializeField]
		private LayerLook[] hoverLook = Array.Empty<LayerLook>(); // [recovered] ctor

		[SerializeField]
		private LayerLook[] pressedLook = Array.Empty<LayerLook>(); // [recovered] ctor

		[SerializeField]
		private LayerLook[] inactiveLook = Array.Empty<LayerLook>(); // [recovered] ctor

		private IInputService inputService;

		private LayerLook[] savedLook;

		private LayerLook[] inactiveHoverLook;

		private Sequence transition;

		private bool isPointerOver;

		private bool isSelected;

		private bool isPressed;

		// [recovered]
		private LayerLook[] SavedLook => savedLook ?? (savedLook = CaptureSavedLook());

		// [recovered] (AddLayersNotIn inlined)
		private LayerLook[] InactiveHoverLook => inactiveHoverLook ?? (inactiveHoverLook = AddLayersNotIn(inactiveLook, hoverLook));

		// [recovered] (Selectable vtable +0x2B0 = IsInteractable)
		private bool IsInteractive => control is BaseButton baseButton ? baseButton.isInteractive : control.IsInteractable();

		// [recovered] (IInputService slot 1 = IsUsingGamepad)
		private bool IsHovered => inputService.IsUsingGamepad ? isSelected : isPointerOver;

		[Inject]
		private void Construct(IInputService inputService)
		{
			// [recovered]
			this.inputService = inputService;
		}

		private void OnEnable()
		{
			// [recovered] (IInputService slot 3 = add_OnSchemeChanged)
			if (control is BaseButton baseButton)
			{
				baseButton.OnIntractabilityChanged += ShowInteractivityLook;
			}
			inputService.OnSchemeChanged += ShowLookForScheme;
			isSelected = (bool)EventSystem.current && EventSystem.current.currentSelectedGameObject == gameObject;
			ShowLookNow(GetCurrentLook());
		}

		private void OnDisable()
		{
			// [recovered] (IInputService slot 4 = remove_OnSchemeChanged)
			if (control is BaseButton baseButton)
			{
				baseButton.OnIntractabilityChanged -= ShowInteractivityLook;
			}
			inputService.OnSchemeChanged -= ShowLookForScheme;
			isPointerOver = false;
			isSelected = false;
			isPressed = false;
			ShowLookNow(Array.Empty<LayerLook>());
		}

		private void OnDestroy()
		{
			// [recovered]
			transition.Kill();
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			// [recovered]
			isPointerOver = true;
			ShowLook(GetCurrentLook());
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			// [recovered]
			isPointerOver = false;
			ShowLook(GetCurrentLook());
		}

		public void OnSelect(BaseEventData eventData)
		{
			// [recovered]
			isSelected = true;
			ShowLook(GetCurrentLook());
		}

		public void OnDeselect(BaseEventData eventData)
		{
			// [recovered]
			isSelected = false;
			ShowLook(GetCurrentLook());
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			// [recovered]
			isPressed = IsInteractive;
			ShowLook(GetCurrentLook());
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			// [recovered]
			isPressed = false;
			ShowLook(GetCurrentLook());
		}

		private void ShowInteractivityLook(bool isInteractive)
		{
			// [recovered]
			ShowLook(GetCurrentLook());
		}

		private void ShowLookForScheme(ControlScheme scheme)
		{
			// [recovered]
			ShowLook(GetCurrentLook());
		}

		private LayerLook[] GetCurrentLook()
		{
			// [recovered]
			if (IsInteractive)
			{
				if (isPressed)
				{
					return pressedLook;
				}
				if (IsHovered)
				{
					return hoverLook;
				}
				return Array.Empty<LayerLook>();
			}
			if (IsHovered)
			{
				return InactiveHoverLook;
			}
			return inactiveLook;
		}

		private void ShowLook(LayerLook[] look)
		{
			// [recovered] (FindLayerLook inlined)
			if (transition != null)
			{
				transition.Kill();
			}
			transition = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
			for (int i = 0; i < SavedLook.Length; i++)
			{
				LayerLook layerLook = FindLayerLook(look, SavedLook[i].Layer) ?? SavedLook[i];
				if (!layerLook.IsVisible)
				{
					if (layerLook.Layer.gameObject.activeSelf)
					{
						transition.Join(layerLook.Layer.DOFade(0f, transitionDuration));
					}
					continue;
				}
				if (!layerLook.Layer.gameObject.activeSelf)
				{
					layerLook.Layer.color = GetClear(layerLook.Color);
					layerLook.Layer.gameObject.SetActive(true);
				}
				transition.Join(layerLook.Layer.DOColor(layerLook.Color, transitionDuration));
			}
			transition.OnComplete(() => DeactivateHiddenLayers(look));
		}

		private void ShowLookNow(LayerLook[] look)
		{
			// [recovered]
			if (transition != null)
			{
				transition.Kill();
			}
			transition = null;
			for (int i = 0; i < SavedLook.Length; i++)
			{
				LayerLook layerLook = FindLayerLook(look, SavedLook[i].Layer) ?? SavedLook[i];
				layerLook.Layer.color = layerLook.Color;
				layerLook.Layer.gameObject.SetActive(layerLook.IsVisible);
			}
		}

		private void DeactivateHiddenLayers(LayerLook[] look)
		{
			// [recovered]
			for (int i = 0; i < SavedLook.Length; i++)
			{
				LayerLook layerLook = FindLayerLook(look, SavedLook[i].Layer) ?? SavedLook[i];
				if (!layerLook.IsVisible)
				{
					layerLook.Layer.gameObject.SetActive(false);
				}
			}
		}

		private LayerLook[] CaptureSavedLook()
		{
			// [recovered] (AddLayers inlined three times)
			List<Graphic> layers = new List<Graphic>();
			AddLayers(hoverLook, layers);
			AddLayers(pressedLook, layers);
			AddLayers(inactiveLook, layers);
			LayerLook[] result = new LayerLook[layers.Count];
			for (int i = 0; i < layers.Count; i++)
			{
				result[i] = new LayerLook(layers[i], layers[i].gameObject.activeSelf, layers[i].color);
			}
			return result;
		}

		private static LayerLook[] AddLayersNotIn(LayerLook[] look, LayerLook[] extra)
		{
			// [recovered]
			List<LayerLook> list = new List<LayerLook>(look);
			foreach (LayerLook layerLook in extra)
			{
				if (FindLayerLook(look, layerLook.Layer) == null)
				{
					list.Add(layerLook);
				}
			}
			return list.ToArray();
		}

		private static void AddLayers(LayerLook[] look, List<Graphic> layers)
		{
			// [recovered]
			if (look == null)
			{
				return;
			}
			foreach (LayerLook layerLook in look)
			{
				if (!layers.Contains(layerLook.Layer))
				{
					layers.Add(layerLook.Layer);
				}
			}
		}

		private static LayerLook FindLayerLook(LayerLook[] look, Graphic layer)
		{
			// [recovered]
			foreach (LayerLook layerLook in look)
			{
				if (layerLook.Layer == layer)
				{
					return layerLook;
				}
			}
			return null;
		}

		private static Color GetClear(Color color)
		{
			// [recovered]
			color.a = 0f;
			return color;
		}
	}
}
