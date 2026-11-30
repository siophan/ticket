using System;
using Cpp2ILInjected;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Utilities.Draw;

public class RenderTextureDataProvider : MonoBehaviour
{
	private int updateEachFrame = 1;

	private AsyncGPUReadbackRequest? textureAsyncGPUReadbackRequest;

	private int currentFramesCount;

	private RenderTexture RenderTexture__BackingField;

	private bool IsInitialized__BackingField;

	private bool IsReady__BackingField;

	private Color32[] Pixels__BackingField;

	private Action m_OnPixelsUpdated;

	public RenderTexture RenderTexture
	{
		get
		{
			return RenderTexture__BackingField;
		}
		private set
		{
			RenderTexture__BackingField = value;
		}
	}

	public bool IsInitialized
	{
		get
		{
			return IsInitialized__BackingField;
		}
		private set
		{
			IsInitialized__BackingField = value;
		}
	}

	public bool IsReady
	{
		get
		{
			return IsReady__BackingField;
		}
		private set
		{
			IsReady__BackingField = value;
		}
	}

	public Color32[] Pixels
	{
		get
		{
			return Pixels__BackingField;
		}
		private set
		{
			Pixels__BackingField = value;
		}
	}

	public event Action OnPixelsUpdated
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPixelsUpdated;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnPixelsUpdated;
				Delegate obj4;
				if ((object)obj == this.m_OnPixelsUpdated)
				{
					this.m_OnPixelsUpdated = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPixelsUpdated;
				}
				object obj5 = this + 96;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPixelsUpdated;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnPixelsUpdated;
				Delegate obj4;
				if ((object)obj == this.m_OnPixelsUpdated)
				{
					this.m_OnPixelsUpdated = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPixelsUpdated;
				}
				object obj5 = this + 96;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	public unsafe Color GetPixelColor(Vector2Int pixelPosition)
	{
		//IL_0021: Expected I, but got Obj
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_008b: Expected VT, but got Obj
		//IL_0073: Expected native int or pointer, but got VT
		Color32[] array = Pixels__BackingField;
		RenderTexture renderTexture = RenderTexture__BackingField;
		nint num = (nint)renderTexture;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v24 @ rdx_v3 (Il2CppClass<UnityEngine.RenderTexture>)+180] (should have been resolved before IL gen)");
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 * obj3;
		object obj4 = obj + pixelPosition;
		if ((nint)obj4 < array.Length)
		{
			Color color = default;
			float r = default;
			((Color*)(nint)color)->r = r;
			return color;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (Color)ex;
	}

	public int GetPixelsCount(Color color)
	{
		//IL_0029: Expected Obj, but got I4
		//IL_0032: Expected Obj, but got I4
		//IL_0207: Expected I4, but got Obj
		//IL_007a: Invalid comparison between I4 and F4
		//IL_009a: Expected F4, but got I4
		//IL_0234: Invalid comparison between I4 and F4
		//IL_0278: Invalid comparison between I4 and F4
		//IL_00ed: Expected F4, but got I4
		//IL_02bc: Invalid comparison between I4 and F4
		//IL_0131: Expected F4, but got I4
		//IL_0175: Expected F4, but got I4
		//IL_032f: Expected Obj, but got I4
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Expected Obj, but got Unknown
		//IL_01e0: Expected I4, but got Obj
		//IL_01cb: Expected Obj, but got I4
		//IL_01be: Expected Obj, but got I4
		Color32[] array = Pixels__BackingField;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		object obj = 0;
		object obj2 = 32;
		RenderTextureDataProvider renderTextureDataProvider = this;
		float num6 = default;
		object obj3 = default;
		while (true)
		{
			if (num < array.Length)
			{
				Color32[] array2 = Pixels__BackingField;
				if (num3 >= array2.Length)
				{
					break;
				}
				float num4;
				if (0f > color.r)
				{
					num4 = 0f;
				}
				else
				{
					num4 = ((!(color.r > 1f)) ? color.r : 1f);
				}
				float num5 = num4 * 255f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				float num7;
				if (0f > num6)
				{
					num7 = 0f;
				}
				else
				{
					bool flag = !(num6 > 1f);
					num7 = num6;
					if (!flag)
					{
						num7 = 1f;
					}
				}
				float num8 = num7 * 255f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				float num9;
				if (0f > num6)
				{
					num9 = 0f;
				}
				else
				{
					bool flag2 = !(num6 > 1f);
					num9 = num6;
					if (!flag2)
					{
						num9 = 1f;
					}
				}
				float num10 = num9 * 255f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				float num11;
				if (0f > num6)
				{
					num11 = 0f;
				}
				else
				{
					bool flag3 = !(num6 > 1f);
					num11 = num6;
					if (!flag3)
					{
						num11 = 1f;
					}
				}
				float num12 = num11 * 255f;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1800020E0");
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"cvttss2si eax,xmm0\"");
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180567410");
				renderTextureDataProvider = (RenderTextureDataProvider)(num2 + 1);
				array = Pixels__BackingField;
				if (obj3 == null)
				{
					renderTextureDataProvider = (RenderTextureDataProvider)num2;
				}
				num3++;
				obj2 += 4;
				num = num3;
				num2 = (int)renderTextureDataProvider;
				continue;
			}
			return num2;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
	}

	public void Initialize(RenderTexture renderTexture)
	{
		//IL_0017: Expected I, but got Obj
		//IL_0038: Expected I, but got Obj
		RenderTexture__BackingField = renderTexture;
		RenderTexture renderTexture2 = RenderTexture__BackingField;
		nint num = (nint)renderTexture2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v41 @ rdx_v2 (Il2CppClass<UnityEngine.RenderTexture>)+180] (should have been resolved before IL gen)");
		RenderTexture renderTexture3 = RenderTexture__BackingField;
		nint num2 = (nint)renderTexture3;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v72 @ rdx_v4 (Il2CppClass<UnityEngine.RenderTexture>)+1A0] (should have been resolved before IL gen)");
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 * obj3;
		Color32[] array = new Color32[obj];
		Pixels__BackingField = array;
		IsInitialized__BackingField = true;
	}

	private void InitializePixels()
	{
		//IL_000d: Expected I, but got Obj
		//IL_002e: Expected I, but got Obj
		RenderTexture renderTexture = RenderTexture__BackingField;
		nint num = (nint)renderTexture;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v40 @ rdx_v2 (Il2CppClass<UnityEngine.RenderTexture>)+180] (should have been resolved before IL gen)");
		RenderTexture renderTexture2 = RenderTexture__BackingField;
		nint num2 = (nint)renderTexture2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v71 @ rdx_v4 (Il2CppClass<UnityEngine.RenderTexture>)+1A0] (should have been resolved before IL gen)");
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 * obj3;
		Color32[] array = new Color32[obj];
		Pixels__BackingField = array;
	}

	private void UpdatePixelsColors(NativeArray<Color32> pixels)
	{
		//IL_001f: Expected I, but got Obj
		//IL_0032: Expected I, but got Obj
		//IL_003f: Expected Obj, but got VT
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [pixels @ rdx (Unity.Collections.NativeArray`1<UnityEngine.Color32>)+8]");
		bool flag = (nint)0 <= (nint)0;
		nint num = unchecked((nint)null);
		if (!flag)
		{
			nint num2 = unchecked((nint)null);
			nint num3;
			do
			{
				Color32[] array = Pixels__BackingField;
				object obj = pixels;
				num = 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rax_v7+v70 @ r8_v3 (Il2CppMethodInfo)*4]");
				_ = 0;
				num3 = num2 + 1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [pixels @ rdx (Unity.Collections.NativeArray`1<UnityEngine.Color32>)+8]");
			}
			while (num3 < 0);
		}
		Action onPixelsUpdated = this.m_OnPixelsUpdated;
		if (this.m_OnPixelsUpdated != null)
		{
			IntPtr invoke_impl = ((Delegate)onPixelsUpdated).invoke_impl;
			IntPtr method = ((Delegate)onPixelsUpdated).method;
			IntPtr method_code = ((Delegate)onPixelsUpdated).method_code;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v93 @ rax_v2 (System.IntPtr) (should have been resolved before IL gen)");
		}
	}

	private unsafe void Update()
	{
		//IL_010c: Invalid comparison between VT and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_00f5: Expected VT, but got I4
		if (!IsInitialized__BackingField || ++currentFramesCount % updateEachFrame != 0)
		{
			return;
		}
		if ((AsyncGPUReadbackRequest)textureAsyncGPUReadbackRequest != (AsyncGPUReadbackRequest)(object)0)
		{
			object obj = this + 40;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DFC0");
			AsyncGPUReadbackRequest asyncGPUReadbackRequest = default;
			if (!asyncGPUReadbackRequest.done)
			{
				goto IL_0120;
			}
		}
		Action<AsyncGPUReadbackRequest> callback = (AsyncGPUReadbackRequest request) =>
		{
			//IL_0133: Expected Ref, but got VT
			//IL_003a: Expected I, but got Obj
			//IL_0063: Expected Obj, but got I4
			//IL_007a: Expected Obj, but got I4
			//IL_0083: Expected Obj, but got I4
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected Obj, but got Unknown
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected Obj, but got Unknown
			//IL_00cf: Expected I, but got Obj
			if (!((AsyncGPUReadbackRequest*)request)->hasError)
			{
				if (RenderTexture__BackingField != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180805AA0");
					object obj2 = default;
					nint num = (nint)obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v9+8]");
					bool flag = (nint)0 <= (nint)0;
					nint num2 = 0;
					object obj3 = 0;
					if (!flag)
					{
						object obj4 = 0;
						object obj5 = 32;
						bool flag2;
						do
						{
							Color32[] array = Pixels__BackingField;
							obj4++;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v6+FFFFFFE0+v127 @ xmm1_v1 (Il2CppMethodInfo)]");
							_ = 0;
							obj3 = obj5 + 4;
							object obj6 = obj4;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v9+8]");
							flag2 = (nint)obj6 < 0;
							num2 = (nint)obj2;
						}
						while (flag2);
					}
					Action onPixelsUpdated = this.m_OnPixelsUpdated;
					if (this.m_OnPixelsUpdated != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v227.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
					}
					IsReady__BackingField = true;
				}
			}
			else
			{
				Debug.LogError("Grass Texture2D Async GPU readback error.");
			}
		};
		AsyncGPUReadbackRequest asyncGPUReadbackRequest2 = AsyncGPUReadback.Request(RenderTexture__BackingField, 0, callback);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DCD0");
		textureAsyncGPUReadbackRequest = (AsyncGPUReadbackRequest?)(object)0;
		_ = 0;
		goto IL_0120;
		IL_0120:
		currentFramesCount = 0;
	}

	private unsafe void UpdateTexture()
	{
		//IL_00a3: Invalid comparison between VT and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_008d: Expected VT, but got I4
		if ((AsyncGPUReadbackRequest)textureAsyncGPUReadbackRequest != (AsyncGPUReadbackRequest)(object)0)
		{
			object obj = this + 40;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DFC0");
			AsyncGPUReadbackRequest asyncGPUReadbackRequest = default;
			if (!asyncGPUReadbackRequest.done)
			{
				return;
			}
		}
		Action<AsyncGPUReadbackRequest> callback = (AsyncGPUReadbackRequest request) =>
		{
			//IL_0133: Expected Ref, but got VT
			//IL_003a: Expected I, but got Obj
			//IL_0063: Expected Obj, but got I4
			//IL_007a: Expected Obj, but got I4
			//IL_0083: Expected Obj, but got I4
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected Obj, but got Unknown
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected Obj, but got Unknown
			//IL_00cf: Expected I, but got Obj
			if (!((AsyncGPUReadbackRequest*)request)->hasError)
			{
				if (RenderTexture__BackingField != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180805AA0");
					object obj2 = default;
					nint num = (nint)obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v9+8]");
					bool flag = (nint)0 <= (nint)0;
					nint num2 = 0;
					object obj3 = 0;
					if (!flag)
					{
						object obj4 = 0;
						object obj5 = 32;
						bool flag2;
						do
						{
							Color32[] array = Pixels__BackingField;
							obj4++;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v6+FFFFFFE0+v127 @ xmm1_v1 (Il2CppMethodInfo)]");
							_ = 0;
							obj3 = obj5 + 4;
							object obj6 = obj4;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v9+8]");
							flag2 = (nint)obj6 < 0;
							num2 = (nint)obj2;
						}
						while (flag2);
					}
					Action onPixelsUpdated = this.m_OnPixelsUpdated;
					if (this.m_OnPixelsUpdated != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v227.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
					}
					IsReady__BackingField = true;
				}
			}
			else
			{
				Debug.LogError("Grass Texture2D Async GPU readback error.");
			}
		};
		AsyncGPUReadbackRequest asyncGPUReadbackRequest2 = AsyncGPUReadback.Request(RenderTexture__BackingField, 0, callback);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180E5DCD0");
		textureAsyncGPUReadbackRequest = (AsyncGPUReadbackRequest?)(object)0;
		_ = 0;
	}

	public unsafe void Clear()
	{
		//IL_0018: Expected VT, but got Ref
		//IL_0047: Expected Obj, but got I4
		//IL_0050: Expected Obj, but got I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		Color32[] array = Pixels__BackingField;
		object obj = default;
		Color32 color = (Color)(&obj);
		if (array.Length > 0)
		{
			object obj2 = 32;
			object obj3 = 0;
			do
			{
				Color32[] array2 = Pixels__BackingField;
				obj2 += 4;
				obj3++;
			}
			while ((nint)obj3 < array.Length);
		}
	}

	private unsafe void _003CUpdateTexture_003Eb__28_0(AsyncGPUReadbackRequest request)
	{
		//IL_0133: Expected Ref, but got VT
		//IL_003a: Expected I, but got Obj
		//IL_0063: Expected Obj, but got I4
		//IL_007a: Expected Obj, but got I4
		//IL_0083: Expected Obj, but got I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00cf: Expected I, but got Obj
		if (!((AsyncGPUReadbackRequest*)request)->hasError)
		{
			if (!(RenderTexture__BackingField != null))
			{
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180805AA0");
			object obj = default;
			nint num = (nint)obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v9+8]");
			bool flag = (nint)0 <= (nint)0;
			nint num2 = 0;
			object obj2 = 0;
			if (!flag)
			{
				object obj3 = 0;
				object obj4 = 32;
				bool flag2;
				do
				{
					Color32[] array = Pixels__BackingField;
					obj3++;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v139 @ r8_v6+FFFFFFE0+v127 @ xmm1_v1 (Il2CppMethodInfo)]");
					_ = 0;
					obj2 = obj4 + 4;
					object obj5 = obj3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rax_v9+8]");
					flag2 = (nint)obj5 < 0;
					num2 = (nint)obj;
				}
				while (flag2);
			}
			Action onPixelsUpdated = this.m_OnPixelsUpdated;
			if (this.m_OnPixelsUpdated != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v227.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
			IsReady__BackingField = true;
		}
		else
		{
			Debug.LogError("Grass Texture2D Async GPU readback error.");
		}
	}
}
