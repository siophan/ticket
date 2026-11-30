using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GameScripts.Utilities.Draw
{
	public class PixelsCounterGPU : MonoBehaviour
	{
		[SerializeField]
		private ComputeShader pixelsCounterComputeShader;

		private RenderTexture renderTexture;

		private ComputeBuffer resultBuffer;

		private Color targetColor;

		private int kernelHandle;

		private readonly uint[] resultData;

		private bool isRequested;

		private static readonly int InputTexture;

		private static readonly int TargetColor;

		private static readonly int Result;

		private int previousPixelsCount;

		[CompilerGenerated]
		private Action m_OnPixelsCountUpdated;

		public int CurrentPixelsCount { get; private set; }

		public int NewPixelsCount { get; private set; }

		public event Action OnPixelsCountUpdated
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

		public void StartDetection(RenderTexture renderTexture, Color targetColor)
		{
		}

		public void StopDetection()
		{
		}

		public void Clear()
		{
		}

		public void UpdateCount()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
