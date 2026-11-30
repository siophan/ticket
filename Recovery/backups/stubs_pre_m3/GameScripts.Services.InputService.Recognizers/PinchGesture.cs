using GameScripts.Configs;
using UnityEngine.InputSystem.Controls;

namespace GameScripts.Services.InputService.Recognizers
{
	public class PinchGesture
	{
		private readonly InputConfig config;

		public float ScaleDelta { get; private set; }

		public PinchGesture(InputConfig config)
		{
		}

		public void Update()
		{
		}

		private static bool TryGetTwoTouches(out TouchControl first, out TouchControl second)
		{
			first = null;
			second = null;
			return false;
		}
	}
}
