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
			public bool IsVisible { get; private set; }

			[field: SerializeField]
			public Color Color { get; private set; }

			public LayerLook()
			{
			}

			public LayerLook(Graphic layer, bool isVisible, Color color)
			{
			}
		}

		[SerializeField]
		[FormerlySerializedAs("button")]
		private Selectable control;

		[SerializeField]
		private float transitionDuration;

		[SerializeField]
		private LayerLook[] hoverLook;

		[SerializeField]
		private LayerLook[] pressedLook;

		[SerializeField]
		private LayerLook[] inactiveLook;

		private IInputService inputService;

		private LayerLook[] savedLook;

		private LayerLook[] inactiveHoverLook;

		private Sequence transition;

		private bool isPointerOver;

		private bool isSelected;

		private bool isPressed;

		private LayerLook[] SavedLook => null;

		private LayerLook[] InactiveHoverLook => null;

		private bool IsInteractive => false;

		private bool IsHovered => false;

		[Inject]
		private void Construct(IInputService inputService)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnSelect(BaseEventData eventData)
		{
		}

		public void OnDeselect(BaseEventData eventData)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		private void ShowInteractivityLook(bool isInteractive)
		{
		}

		private void ShowLookForScheme(ControlScheme scheme)
		{
		}

		private LayerLook[] GetCurrentLook()
		{
			return null;
		}

		private void ShowLook(LayerLook[] look)
		{
		}

		private void ShowLookNow(LayerLook[] look)
		{
		}

		private void DeactivateHiddenLayers(LayerLook[] look)
		{
		}

		private LayerLook[] CaptureSavedLook()
		{
			return null;
		}

		private static LayerLook[] AddLayersNotIn(LayerLook[] look, LayerLook[] extra)
		{
			return null;
		}

		private static void AddLayers(LayerLook[] look, List<Graphic> layers)
		{
		}

		private static LayerLook FindLayerLook(LayerLook[] look, Graphic layer)
		{
			return null;
		}

		private static Color GetClear(Color color)
		{
			return default;
		}
	}
}
