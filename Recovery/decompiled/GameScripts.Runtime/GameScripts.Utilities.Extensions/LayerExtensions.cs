using UnityEngine;

namespace GameScripts.Utilities.Extensions;

public static class LayerExtensions
{
	public static bool LayerMaskEqualsLayer(LayerMask layerMask, int layer)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I4, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		int num = layer & 0x1F;
		int num2 = 1 << num;
		int num3 = layerMask | num2;
		object obj = layerMask - num3;
		return obj == null;
	}
}
