using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Utilities.Extensions;

public static class DrawExtensions
{
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public RenderTexture renderTexture;

		public Action<Texture2D> onComplete;

		internal unsafe void _003CToTexture2D_003Eb__0(AsyncGPUReadbackRequest request)
		{
			//IL_00e2: Expected Ref, but got VT
			//IL_0026: Expected I, but got Obj
			//IL_0047: Expected I, but got Obj
			//IL_007e: Expected VT, but got Ref
			if (!((AsyncGPUReadbackRequest*)request)->hasError)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180805AA0");
				RenderTexture renderTexture = this.renderTexture;
				nint num = (nint)renderTexture;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v92 @ rdx_v5 (Il2CppClass<UnityEngine.RenderTexture>)+180] (should have been resolved before IL gen)");
				RenderTexture renderTexture2 = this.renderTexture;
				nint num2 = (nint)renderTexture2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v152 @ rdx_v7 (Il2CppClass<UnityEngine.RenderTexture>)+1A0] (should have been resolved before IL gen)");
				int width = default;
				int height = default;
				bool mipChain = default;
				Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGBA32, mipChain);
				object obj = default;
				texture2D.LoadRawTextureData((NativeArray<Color32>)(&obj));
				texture2D.Apply(updateMipmaps: false);
				Action<Texture2D> action = onComplete;
				if (onComplete != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v217 @ rcx_v13 (System.Action`1<UnityEngine.Texture2D>)+18] (should have been resolved before IL gen)");
				}
			}
			else
			{
				Debug.LogError("GPU readback error");
			}
		}
	}

	public static bool IsColorsEqual(Color32 a, Color32 b)
	{
		//IL_000e: Expected Obj, but got VT
		//IL_001c: Expected Obj, but got VT
		//IL_0068: Expected Obj, but got VT
		//IL_0076: Expected Obj, but got VT
		//IL_00a3: Expected Obj, but got VT
		//IL_00b1: Expected Obj, but got VT
		object obj = a >> 24;
		object obj2 = b >> 24;
		if (obj == obj2 && a == b)
		{
			object obj3 = a >> 8;
			object obj4 = b >> 8;
			if (obj3 == obj4)
			{
				object obj5 = a >> 16;
				object obj6 = b >> 16;
				object obj7 = obj5 - obj6;
				return obj7 == null;
			}
		}
		return false;
	}

	public static bool IsColorsApproximatelyEqual(Color32 a, Color32 b, byte approx)
	{
		//IL_000e: Expected Obj, but got VT
		//IL_001c: Expected Obj, but got VT
		//IL_00dd: Expected I, but got Obj
		//IL_00eb: Expected I, but got Obj
		//IL_01c8: Unsupported input type for neg.
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected Obj, but got Unknown
		//IL_0048: Expected Obj, but got VT
		//IL_01f9: Unsupported input type for neg.
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		//IL_022a: Unsupported input type for neg.
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected Obj, but got Unknown
		//IL_008f: Unsupported input type for neg.
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected I4, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected I4, but got Unknown
		object obj = a >> 24;
		object obj2 = b >> 24;
		object obj3 = obj - obj2;
		nint num = (nint)typeof(Math);
		nint num2 = (nint)typeof(Math);
		object obj4 = 0 - obj3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ r8_v1 (Il2CppClass<System.Math>)+DC]");
		if ((nint)0 < (nint)0)
		{
			obj4 = obj3;
		}
		if ((nint)obj4 < (int)approx)
		{
			object obj5 = a - b;
			object obj6 = 0 - obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r8_v8 (Il2CppClass<System.Math>)+DC]");
			if ((nint)0 < (nint)0)
			{
				obj6 = obj5;
			}
			if ((nint)obj6 < (int)approx)
			{
				object obj8 = default;
				object obj9 = default;
				object obj7 = obj8 - obj9;
				object obj10 = 0 - obj7;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r8_v8 (Il2CppClass<System.Math>)+DC]");
				if ((nint)0 < (nint)0)
				{
					obj10 = obj7;
				}
				if ((nint)obj10 < (int)approx)
				{
					object obj12 = default;
					object obj13 = default;
					object obj11 = obj12 - obj13;
					object obj14 = 0 - obj11;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v168 @ r8_v8 (Il2CppClass<System.Math>)+DC]");
					if ((nint)0 < (nint)0)
					{
						obj14 = obj11;
					}
					object obj15 = obj14 - approx;
					int num3 = obj14 ^ approx;
					object obj16 = obj14 ^ obj15;
					int num4 = num3 & obj16;
					bool flag = num4 < 0;
					bool flag2 = (nint)obj15 < 0;
					return flag2 != flag;
				}
			}
		}
		return false;
	}

	public static Vector2 WorldToUV(Vector3 worldPoint, Renderer renderer)
	{
		//IL_018f: Expected VT, but got Obj
		//IL_003c: Expected Obj, but got VT
		//IL_004e: Expected Obj, but got VT
		//IL_00be: Invalid comparison between I4 and F4
		//IL_00fe: Expected Obj, but got I4
		//IL_0080: Expected Obj, but got I4
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		//IL_00de: Expected Obj, but got I4
		//IL_0115: Expected Obj, but got I4
		//IL_0152: Invalid comparison between Obj and F4
		if ((object)renderer != null)
		{
			Bounds bounds = renderer.bounds;
			Vector2 vector = default;
			object obj = bounds.m_Center - vector;
			object obj2 = vector + bounds.m_Center;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018058F176h\"");
			object obj3;
			if (obj == obj2)
			{
				obj3 = 0;
			}
			else
			{
				object obj4 = obj2 - obj;
				float num = worldPoint.x - (float)obj;
				float num2 = num / (float)obj4;
				if (0f > num2)
				{
					obj3 = 0;
				}
				else
				{
					bool flag = !(1f > num2);
					obj3 = 0;
					if (!flag)
					{
						obj3 = 0;
					}
				}
			}
			object obj6 = default;
			object obj5 = vector - obj6;
			object obj7 = vector + obj6;
			bool flag2 = obj5 == obj7;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018058F1B4h\"");
			if (!flag2)
			{
				object obj8 = obj7 - obj5;
				float num3 = worldPoint.z - (float)obj5;
				float num4 = num3 / (float)obj8;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num4) && 1f > num4)
				{
					goto IL_0181;
				}
			}
			return vector;
		}
		goto IL_0181;
		IL_0181:
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public static Vector2 World2ToUV(Vector2 worldPoint, Renderer renderer)
	{
		//IL_017d: Expected VT, but got Obj
		//IL_003c: Expected Obj, but got VT
		//IL_004e: Expected Obj, but got VT
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00e3: Invalid comparison between F4 and Obj
		//IL_00f5: Expected Obj, but got I4
		//IL_0080: Expected Obj, but got I4
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_00d5: Expected Obj, but got I4
		//IL_010c: Expected Obj, but got I4
		//IL_015d: Invalid comparison between F4 and Obj
		if ((object)renderer != null)
		{
			Bounds bounds = renderer.bounds;
			Vector2 vector = default;
			object obj = bounds.m_Center - vector;
			object obj2 = vector + bounds.m_Center;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018058EED6h\"");
			object obj3;
			if (obj == obj2)
			{
				obj3 = 0;
			}
			else
			{
				object obj4 = obj2 - obj;
				object obj5 = worldPoint - obj;
				object obj6 = obj5 / obj4;
				if (0 > (nint)obj6)
				{
					obj3 = 0;
				}
				else
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					obj3 = 0;
					if (!flag)
					{
						obj3 = 0;
					}
				}
			}
			object obj8 = default;
			object obj7 = vector - obj8;
			object obj9 = vector + obj8;
			bool flag2 = obj7 == obj9;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018058EF16h\"");
			if (!flag2)
			{
				object obj10 = obj9 - obj7;
				object obj12 = default;
				object obj11 = obj12 - obj7;
				object obj13 = obj11 / obj10;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj3) <= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
				{
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
					{
						goto IL_016f;
					}
				}
			}
			return vector;
		}
		goto IL_016f;
		IL_016f:
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public unsafe static Vector3 UVToWorld(Vector2 uv, Renderer renderer)
	{
		//IL_00fa: Expected VT, but got Obj
		//IL_005b: Invalid comparison between I4 and VT
		//IL_0089: Invalid comparison between F4 and VT
		//IL_014e: Invalid comparison between I4 and F4
		//IL_015d: Expected F4, but got I4
		//IL_007b: Expected F4, but got I4
		//IL_0182: Expected native int or pointer, but got VT
		//IL_018f: Expected native int or pointer, but got VT
		//IL_01ba: Expected native int or pointer, but got VT
		//IL_00b1: Expected F4, but got VT
		if ((object)renderer != null)
		{
			Bounds bounds = renderer.bounds;
			float num2 = default;
			float num = (float)bounds.m_Center - num2;
			float num3 = num2 + (float)bounds.m_Center;
			float num4;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0) > System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref uv))
			{
				num4 = 0f;
			}
			else
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) <= System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref uv);
				num4 = 1f;
				if (!flag)
				{
					num4 = (float)uv;
				}
			}
			float num5 = num3 - num;
			float num6 = num5 * num4;
			float x = num6 + num;
			object obj = default;
			float num7 = num2 - (float)obj;
			float num8 = num2 + (float)obj;
			float num9 = default;
			bool flag2 = 0f > num9;
			float num10 = 0f;
			if (!flag2)
			{
				bool flag3 = !(1f > num9);
				num10 = 1f;
				if (!flag3)
				{
					num10 = num9;
				}
			}
			float num11 = num8 - num7;
			Vector3 vector = default;
			((Vector3*)(nint)vector)->x = x;
			((Vector3*)(nint)vector)->y = num2;
			float num12 = num11 * num10;
			float z = num12 + num7;
			((Vector3*)(nint)vector)->z = z;
			return vector;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	public static Vector2 UVToWorld2D(Vector2 uv, Renderer renderer)
	{
		//IL_0093: Expected VT, but got Obj
		//IL_0033: Invalid comparison between I4 and VT
		//IL_0058: Invalid comparison between F4 and VT
		//IL_0073: Invalid comparison between F4 and Obj
		if ((object)renderer != null)
		{
			Bounds bounds = renderer.bounds;
			object obj = default;
			if ((System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)0) <= System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref uv) && System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) > System.Runtime.CompilerServices.Unsafe.As<Vector2, UIntPtr>(ref uv)) || 0 <= (nint)obj)
			{
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)1f) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj))
				{
					goto IL_0085;
				}
			}
			Vector2 result = default;
			return result;
		}
		goto IL_0085;
		IL_0085:
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public unsafe static Vector3 PixelToWorld(Vector2Int pixel, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_000e: Expected Obj, but got VT
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		//IL_00d8: Expected VT, but got Obj
		//IL_0082: Invalid comparison between F4 and I4
		//IL_00ff: Invalid comparison between I4 and F4
		//IL_010e: Expected F4, but got I4
		//IL_0133: Expected native int or pointer, but got VT
		//IL_015e: Expected native int or pointer, but got VT
		object obj = pixel >> 32;
		int num = (int)(pixel / textureWidth);
		object obj2 = default;
		float num2 = (float)obj / (float)obj2;
		float num3 = default;
		float num4 = default;
		float num5 = default;
		float num6;
		if ((object)renderer != null)
		{
			Bounds bounds = renderer.bounds;
			if (0 > num || !(1f > (float)num))
			{
				object obj3 = default;
				num3 = num4 - (float)obj3;
				num5 = num4 + (float)obj3;
				bool flag = 0f > num2;
				num6 = 0f;
				if (flag)
				{
					goto IL_011c;
				}
			}
			bool flag2 = !(1f > num2);
			num6 = 1f;
			if (!flag2)
			{
				num6 = num2;
			}
			goto IL_011c;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_011c:
		float num7 = num5 - num3;
		Vector3 vector = default;
		((Vector3*)(nint)vector)->x = num4;
		float num8 = num7 * num6;
		float z = num8 + num3;
		((Vector3*)(nint)vector)->z = z;
		return vector;
	}

	public static Vector2 PixelToWorld2D(Vector2Int pixel, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_000e: Expected Obj, but got VT
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected I4, but got Unknown
		//IL_00bb: Expected VT, but got Obj
		//IL_0080: Invalid comparison between F4 and I4
		//IL_009b: Invalid comparison between F4 and I4
		object obj = pixel >> 32;
		int num = (int)(pixel / textureWidth);
		int num2 = obj / textureHeight;
		if ((object)renderer != null)
		{
			Bounds bounds = renderer.bounds;
			Vector2 result = default;
			if (((0 > num || !(1f > (float)num)) && 0 > num2) || !(1f > (float)num2))
			{
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2)ex;
	}

	public static Vector2Int WorldToPixel(Vector3 worldPoint, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_01fb: Expected VT, but got Obj
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_00e3: Invalid comparison between I4 and F4
		//IL_012c: Expected F4, but got I4
		//IL_00a3: Expected F4, but got I4
		//IL_00ac: Expected F4, but got I4
		//IL_0103: Expected F4, but got I4
		//IL_010c: Expected F4, but got I4
		//IL_014c: Expected F4, but got I4
		//IL_01ed: Expected VT, but got F8
		_ = worldPoint.x;
		if ((object)renderer != null)
		{
			Bounds bounds = renderer.bounds;
			object obj2 = default;
			object obj = bounds.m_Center - obj2;
			object obj3 = obj2 + bounds.m_Center;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018058EFCAh\"");
			float num;
			float num2;
			if (obj == obj3)
			{
				num = 0f;
				num2 = 0f;
			}
			else
			{
				object obj4 = obj3 - obj;
				object obj6 = default;
				object obj5 = obj6 - obj;
				float num3 = (float)obj5 / (float)obj4;
				if (0f > num3)
				{
					num = 0f;
					num2 = 0f;
				}
				else
				{
					bool flag = !(1f > num3);
					num = 0f;
					num2 = 1f;
					if (!flag)
					{
						num = 0f;
						num2 = num3;
					}
				}
			}
			object obj8 = default;
			object obj7 = obj2 - obj8;
			object obj9 = obj2 + obj8;
			bool flag2 = obj7 == obj9;
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 000000018058F00Ah\"");
			if (!flag2)
			{
				object obj10 = obj9 - obj7;
				float num4 = worldPoint.z - (float)obj7;
				float num5 = num4 / (float)obj10;
				if (!(num > num5))
				{
					bool flag3 = !(1f > num5);
					num = 1f;
					if (!flag3)
					{
						num = num5;
					}
				}
			}
			float num6 = (float)textureWidth * num2;
			double num7 = Math.Floor(num6);
			float num8 = (float)textureHeight * num;
			double num9 = Math.Floor(num8);
			return (Vector2Int)num7;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector2Int)ex;
	}

	public static Vector2Int World2ToPixel(Vector2 worldPoint, Renderer renderer, int textureWidth, int textureHeight)
	{
		//IL_0037: Expected VT, but got F8
		Vector2 vector = World2ToUV(worldPoint, renderer);
		double d = (double)textureWidth * (double)vector;
		double num = Math.Floor(d);
		object obj = default;
		double d2 = (double)textureHeight * (double)obj;
		double num2 = Math.Floor(d2);
		return (Vector2Int)num;
	}

	public unsafe static void ToTexture2D(RenderTexture renderTexture, Action<Texture2D> onComplete)
	{
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals7 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals7.renderTexture = renderTexture;
		CS_0024_003C_003E8__locals7.onComplete = onComplete;
		Action<AsyncGPUReadbackRequest> callback = (AsyncGPUReadbackRequest request) =>
		{
			//IL_00e2: Expected Ref, but got VT
			//IL_0026: Expected I, but got Obj
			//IL_0047: Expected I, but got Obj
			//IL_007e: Expected VT, but got Ref
			if (!((AsyncGPUReadbackRequest*)request)->hasError)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180805AA0");
				RenderTexture renderTexture2 = CS_0024_003C_003E8__locals7.renderTexture;
				nint num = (nint)renderTexture2;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v92 @ rdx_v5 (Il2CppClass<UnityEngine.RenderTexture>)+180] (should have been resolved before IL gen)");
				RenderTexture renderTexture3 = CS_0024_003C_003E8__locals7.renderTexture;
				nint num2 = (nint)renderTexture3;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v152 @ rdx_v7 (Il2CppClass<UnityEngine.RenderTexture>)+1A0] (should have been resolved before IL gen)");
				int width = default;
				int height = default;
				bool mipChain = default;
				Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGBA32, mipChain);
				object obj = default;
				texture2D.LoadRawTextureData((NativeArray<Color32>)(&obj));
				texture2D.Apply(updateMipmaps: false);
				Action<Texture2D> onComplete2 = CS_0024_003C_003E8__locals7.onComplete;
				if (CS_0024_003C_003E8__locals7.onComplete != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v217 @ rcx_v13 (System.Action`1<UnityEngine.Texture2D>)+18] (should have been resolved before IL gen)");
				}
			}
			else
			{
				Debug.LogError("GPU readback error");
			}
		};
		AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.Request(CS_0024_003C_003E8__locals7.renderTexture, 0, callback);
	}
}
