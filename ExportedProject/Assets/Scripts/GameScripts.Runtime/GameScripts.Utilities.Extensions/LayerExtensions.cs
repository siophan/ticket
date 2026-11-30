using UnityEngine;

namespace GameScripts.Utilities.Extensions
{
	public static class LayerExtensions
	{
		// [recovered] true when the mask contains the layer
		public static bool LayerMaskEqualsLayer(this LayerMask layerMask, int layer)
		{
			return layerMask == (layerMask | (1 << layer));
		}
	}
}
