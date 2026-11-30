using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Utilities.Extensions
{
	public static class DrawExtensions
	{
		// [recovered]
		public static bool IsColorsEqual(Color32 a, Color32 b)
		{
			return a.a == b.a && a.r == b.r && a.g == b.g && a.b == b.b;
		}

		// [recovered]
		public static bool IsColorsApproximatelyEqual(Color32 a, Color32 b, byte approx)
		{
			return Mathf.Abs(a.a - b.a) < approx && Mathf.Abs(a.r - b.r) < approx && Mathf.Abs(a.g - b.g) < approx && Mathf.Abs(a.b - b.b) < approx;
		}

		// [recovered] uv from the renderer's world bounds on the XZ plane
		public static Vector2 WorldToUV(Vector3 worldPoint, Renderer renderer)
		{
			Bounds bounds = renderer.bounds;
			float u = Mathf.InverseLerp(bounds.min.x, bounds.max.x, worldPoint.x);
			float v = Mathf.InverseLerp(bounds.min.z, bounds.max.z, worldPoint.z);
			return new Vector2(u, v);
		}

		// [recovered] 2D point: x against bounds x, y against bounds z
		public static Vector2 World2ToUV(Vector2 worldPoint, Renderer renderer)
		{
			Bounds bounds = renderer.bounds;
			float u = Mathf.InverseLerp(bounds.min.x, bounds.max.x, worldPoint.x);
			float v = Mathf.InverseLerp(bounds.min.z, bounds.max.z, worldPoint.y);
			return new Vector2(u, v);
		}

		// [recovered]
		public static Vector3 UVToWorld(Vector2 uv, Renderer renderer)
		{
			Bounds bounds = renderer.bounds;
			float x = Mathf.Lerp(bounds.min.x, bounds.max.x, uv.x);
			float z = Mathf.Lerp(bounds.min.z, bounds.max.z, uv.y);
			return new Vector3(x, bounds.center.y, z);
		}

		// [recovered]
		public static Vector2 UVToWorld2D(Vector2 uv, Renderer renderer)
		{
			Bounds bounds = renderer.bounds;
			float x = Mathf.Lerp(bounds.min.x, bounds.max.x, uv.x);
			float y = Mathf.Lerp(bounds.min.z, bounds.max.z, uv.y);
			return new Vector2(x, y);
		}

		// [recovered]
		public static Vector3 PixelToWorld(Vector2Int pixel, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2 uv = new Vector2((float)pixel.x / (float)textureWidth, (float)pixel.y / (float)textureHeight);
			return UVToWorld(uv, renderer);
		}

		// [recovered]
		public static Vector2 PixelToWorld2D(Vector2Int pixel, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2 uv = new Vector2((float)pixel.x / (float)textureWidth, (float)pixel.y / (float)textureHeight);
			return UVToWorld2D(uv, renderer);
		}

		// [recovered]
		public static Vector2Int WorldToPixel(Vector3 worldPoint, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2 uv = WorldToUV(worldPoint, renderer);
			return new Vector2Int((int)Math.Floor(textureWidth * uv.x), (int)Math.Floor(textureHeight * uv.y));
		}

		// [recovered]
		public static Vector2Int World2ToPixel(Vector2 worldPoint, Renderer renderer, int textureWidth, int textureHeight)
		{
			Vector2 uv = World2ToUV(worldPoint, renderer);
			return new Vector2Int((int)Math.Floor(textureWidth * uv.x), (int)Math.Floor(textureHeight * uv.y));
		}

		// [recovered]
		public static void ToTexture2D(this RenderTexture renderTexture, Action<Texture2D> onComplete)
		{
			AsyncGPUReadback.Request(renderTexture, 0, delegate(AsyncGPUReadbackRequest request)
			{
				if (request.hasError)
				{
					Debug.LogError("GPU readback error");
					return;
				}
				Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, false);
				texture2D.LoadRawTextureData(request.GetData<Color32>());
				texture2D.Apply(false);
				onComplete?.Invoke(texture2D);
			});
		}
	}
}
