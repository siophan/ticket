using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Utilities.Draw
{
	public class RenderTextureDataProvider : MonoBehaviour
	{
		[SerializeField]
		private int updateEachFrame;

		private AsyncGPUReadbackRequest? textureAsyncGPUReadbackRequest;

		private int currentFramesCount;

		[CompilerGenerated]
		private Action m_OnPixelsUpdated;

		public RenderTexture RenderTexture { get; private set; }

		public bool IsInitialized { get; private set; }

		public bool IsReady { get; private set; }

		public Color32[] Pixels { get; private set; }

		public event Action OnPixelsUpdated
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

		public Color GetPixelColor(Vector2Int pixelPosition)
		{
			return default;
		}

		public int GetPixelsCount(Color color)
		{
			return 0;
		}

		public void Initialize(RenderTexture renderTexture)
		{
		}

		private void InitializePixels()
		{
		}

		private void UpdatePixelsColors(NativeArray<Color32> pixels)
		{
		}

		private void Update()
		{
		}

		private void UpdateTexture()
		{
		}

		public void Clear()
		{
		}
	}
}
