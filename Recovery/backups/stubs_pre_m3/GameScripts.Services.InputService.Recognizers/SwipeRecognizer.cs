using System;
using System.Runtime.CompilerServices;
using GameScripts.Configs;
using UnityEngine;

namespace GameScripts.Services.InputService.Recognizers
{
	public class SwipeRecognizer
	{
		[CompilerGenerated]
		private Action<Vector2> m_OnSwipe;

		private readonly PointerTracker pointer;

		private readonly InputConfig config;

		private bool performed;

		public event Action<Vector2> OnSwipe
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public SwipeRecognizer(PointerTracker pointer, InputConfig config)
		{
		}

		public void Update()
		{
		}
	}
}
