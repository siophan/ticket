using System;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common;

public class InvertedMaskUI : Image
{
	public override Material materialForRendering
	{
		get
		{
			Material source = base.materialForRendering;
			Material material = new Material(source);
			if ((object)material != null)
			{
				material.SetInt("_StencilComp", 6);
				return material;
			}
			return (Material)(object)new NullReferenceException();
		}
	}
}
