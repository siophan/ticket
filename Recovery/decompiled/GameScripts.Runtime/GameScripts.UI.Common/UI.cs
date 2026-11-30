using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using UnityEngine;

namespace GameScripts.UI.Common;

public class UI : MonoBehaviour, IInjectable
{
	private Canvas Canvas__BackingField;

	private RectTransform Content__BackingField;

	private RectTransform Overlay__BackingField;

	private ICameraService cameraService;

	private RectTransform CanvasRectTransform__BackingField;

	public Canvas Canvas
	{
		get
		{
			return Canvas__BackingField;
		}
		private set
		{
			Canvas__BackingField = value;
		}
	}

	public RectTransform Content
	{
		get
		{
			return Content__BackingField;
		}
		private set
		{
			Content__BackingField = value;
		}
	}

	public MenuFocus MenuFocus
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public RectTransform Overlay
	{
		get
		{
			return Overlay__BackingField;
		}
		private set
		{
			Overlay__BackingField = value;
		}
	}

	public RectTransform CanvasRectTransform
	{
		get
		{
			return CanvasRectTransform__BackingField;
		}
		private set
		{
			CanvasRectTransform__BackingField = value;
		}
	}

	private void Construct(ICameraService cameraService)
	{
		this.cameraService = cameraService;
	}

	public void Initialize()
	{
		RectTransform component = Canvas__BackingField.GetComponent<RectTransform>();
		CanvasRectTransform__BackingField = component;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Camera worldCamera = default;
		Canvas__BackingField.worldCamera = worldCamera;
	}

	public RectTransform GetParent(UIElementParent parentType)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		object obj = parentType - 1;
		object obj2 = default;
		if (obj2 == null)
		{
			object obj3 = obj - 1;
			if (obj2 == null)
			{
				if ((nint)obj3 != 1)
				{
					return null;
				}
				return Overlay__BackingField;
			}
			return Content__BackingField;
		}
		return CanvasRectTransform__BackingField;
	}

	public void ShowBannerPlace(float bannerHeight)
	{
		Vector2 offsetMin = Content__BackingField.offsetMin;
		Vector2 vector = default;
		Content__BackingField.offsetMin = vector;
		Vector2 offsetMax = Content__BackingField.offsetMax;
		Content__BackingField.offsetMax = vector;
	}

	public void HideBannerPlace()
	{
		Vector2 offsetMin = Content__BackingField.offsetMin;
		Vector2 vector = default;
		Content__BackingField.offsetMin = vector;
		Vector2 offsetMax = Content__BackingField.offsetMax;
		Content__BackingField.offsetMax = vector;
	}
}
