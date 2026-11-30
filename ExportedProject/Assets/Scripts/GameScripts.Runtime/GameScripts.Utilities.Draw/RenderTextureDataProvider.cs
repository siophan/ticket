using System;
using System.Runtime.CompilerServices;
using GameScripts.Utilities.Extensions;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Utilities.Draw
{
	public class RenderTextureDataProvider : MonoBehaviour
	{
		[SerializeField]
		private int updateEachFrame = 1;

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
			add
			{
				m_OnPixelsUpdated = (Action)Delegate.Combine(m_OnPixelsUpdated, value);
			}
			remove
			{
				m_OnPixelsUpdated = (Action)Delegate.Remove(m_OnPixelsUpdated, value);
			}
		}

		// [recovered]
		public Color GetPixelColor(Vector2Int pixelPosition)
		{
			return Pixels[pixelPosition.y * RenderTexture.width + pixelPosition.x];
		}

		// [recovered]
		public int GetPixelsCount(Color color)
		{
			int count = 0;
			for (int i = 0; i < Pixels.Length; i++)
			{
				if (ColorExtensions.AreColorsMatch(Pixels[i], (Color32)color))
				{
					count++;
				}
			}
			return count;
		}

		// [recovered]
		public void Initialize(RenderTexture renderTexture)
		{
			RenderTexture = renderTexture;
			Pixels = new Color32[RenderTexture.width * RenderTexture.height];
			IsInitialized = true;
		}

		// [recovered]
		private void InitializePixels()
		{
			Pixels = new Color32[RenderTexture.width * RenderTexture.height];
		}

		// [recovered]
		private void UpdatePixelsColors(NativeArray<Color32> pixels)
		{
			for (int i = 0; i < pixels.Length; i++)
			{
				Pixels[i] = pixels[i];
			}
			m_OnPixelsUpdated?.Invoke();
		}

		// [recovered]
		private void Update()
		{
			if (!IsInitialized || ++currentFramesCount % updateEachFrame != 0)
			{
				return;
			}
			UpdateTexture();
			currentFramesCount = 0;
		}

		// [recovered]
		private void UpdateTexture()
		{
			if (textureAsyncGPUReadbackRequest.HasValue && !textureAsyncGPUReadbackRequest.Value.done)
			{
				return;
			}
			textureAsyncGPUReadbackRequest = AsyncGPUReadback.Request(RenderTexture, 0, delegate(AsyncGPUReadbackRequest request)
			{
				if (request.hasError)
				{
					Debug.LogError("Grass Texture2D Async GPU readback error.");
				}
				else if (RenderTexture != null)
				{
					UpdatePixelsColors(request.GetData<Color32>());
					IsReady = true;
				}
			});
		}

		// [recovered:inferred] fill colour not visible in Cpp2IL, assumed Color.clear
		public void Clear()
		{
			Color32 color = Color.clear;
			for (int i = 0; i < Pixels.Length; i++)
			{
				Pixels[i] = color;
			}
		}
	}
}
