using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.Common
{
	public class InvertedMaskUI : Image
	{
		public override Material materialForRendering // [recovered]
		{
			get
			{
				Material material = new Material(base.materialForRendering);
				material.SetInt("_StencilComp", 6);
				return material;
			}
		}
	}
}
