using System;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.AttractableParticlesUI;

public class AttractableParticleUI : MonoBehaviour
{
	private Image image;

	private Image Image
	{
		get
		{
			if ((bool)image)
			{
				return image;
			}
			return image = GetComponent<Image>();
		}
	}

	public RectTransform RectTransform
	{
		get
		{
			Image image = Image;
			if ((object)image != null)
			{
				return image.rectTransform;
			}
			return (RectTransform)(object)new NullReferenceException();
		}
	}

	public bool IsActive
	{
		get
		{
			//IL_0047: Expected I4, but got Obj
			GameObject gameObject = base.gameObject;
			if ((object)gameObject != null)
			{
				return gameObject.activeSelf;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public void SetSprite(Sprite sprite)
	{
		Image image = Image;
		image.sprite = sprite;
	}

	public void Activate()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
	}

	public void Deactivate()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}
}
