using System;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Utilities.Draw;

public class PixelsCounterGPU : MonoBehaviour
{
	private ComputeShader pixelsCounterComputeShader;

	private RenderTexture renderTexture;

	private ComputeBuffer resultBuffer;

	private Color targetColor;

	private int kernelHandle;

	private readonly uint[] resultData = new uint[1];

	private bool isRequested;

	private static readonly int InputTexture;

	private static readonly int TargetColor;

	private static readonly int Result;

	private int previousPixelsCount;

	private int CurrentPixelsCount__BackingField;

	private int NewPixelsCount__BackingField;

	private Action m_OnPixelsCountUpdated;

	public int CurrentPixelsCount
	{
		get
		{
			return CurrentPixelsCount__BackingField;
		}
		private set
		{
			CurrentPixelsCount__BackingField = value;
		}
	}

	public int NewPixelsCount
	{
		get
		{
			return NewPixelsCount__BackingField;
		}
		private set
		{
			NewPixelsCount__BackingField = value;
		}
	}

	public event Action OnPixelsCountUpdated
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPixelsCountUpdated;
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
				bool flag3 = (object)obj == this.m_OnPixelsCountUpdated;
				Delegate obj4;
				if ((object)obj == this.m_OnPixelsCountUpdated)
				{
					this.m_OnPixelsCountUpdated = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPixelsCountUpdated;
				}
				object obj5 = this + 104;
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
			Delegate obj = this.m_OnPixelsCountUpdated;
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
				bool flag3 = (object)obj == this.m_OnPixelsCountUpdated;
				Delegate obj4;
				if ((object)obj == this.m_OnPixelsCountUpdated)
				{
					this.m_OnPixelsCountUpdated = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnPixelsCountUpdated;
				}
				object obj5 = this + 104;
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

	public void StartDetection(RenderTexture renderTexture, Color targetColor)
	{
		StopDetection();
		float num = Mathf.GammaToLinearSpace(targetColor.r);
		float num2 = Mathf.GammaToLinearSpace(targetColor.g);
		float num3 = Mathf.GammaToLinearSpace(targetColor.b);
		this.renderTexture = renderTexture;
		Color color = default;
		this.targetColor = color;
		int num4 = pixelsCounterComputeShader.FindKernel("CSMain");
		kernelHandle = num4;
		ComputeBuffer computeBuffer = new ComputeBuffer(1, 4, ComputeBufferType.Structured);
		resultBuffer = computeBuffer;
		previousPixelsCount = CurrentPixelsCount__BackingField;
	}

	public void StopDetection()
	{
		bool flag = resultBuffer == null;
		isRequested = false;
		if (!flag && resultBuffer.IsValid())
		{
			uint[] array = resultData;
			array[0] = 0u;
			resultBuffer.SetData(resultData);
			resultBuffer.Dispose();
		}
	}

	public void Clear()
	{
		CurrentPixelsCount__BackingField = previousPixelsCount;
		NewPixelsCount__BackingField = 0;
	}

	public unsafe void UpdateCount()
	{
		//IL_004b: Expected I, but got Obj
		//IL_0060: Expected Obj, but got I
		//IL_007b: Expected I4, but got Obj
		//IL_008e: Expected I, but got Obj
		//IL_009e: Expected Obj, but got I
		//IL_00d4: Expected I, but got Obj
		//IL_00e4: Expected Obj, but got I
		//IL_00ff: Expected VT, but got Ref
		//IL_0116: Expected I, but got Obj
		//IL_0159: Expected I, but got Obj
		//IL_01a2: Expected I4, but got F8
		//IL_01a2: Expected I4, but got F8
		if (isRequested)
		{
			return;
		}
		uint[] array = resultData;
		array[0] = 0u;
		resultBuffer.SetData(resultData);
		nint num = (nint)typeof(PixelsCounterGPU);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v194 @ r8_v6 (Il2CppClass<GameScripts.Utilities.Draw.PixelsCounterGPU>)+98]");
		object obj = 0;
		pixelsCounterComputeShader.SetTexture(kernelHandle, (int)obj, this.renderTexture);
		nint num2 = (nint)typeof(PixelsCounterGPU);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v383 @ rax_v11 (Il2CppClass<GameScripts.Utilities.Draw.PixelsCounterGPU>)+98]");
		object obj2 = 0;
		ComputeShader computeShader = pixelsCounterComputeShader;
		int kernelIndex = kernelHandle;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ r8_v9+8]");
		computeShader.Internal_SetBuffer(kernelIndex, 0, resultBuffer);
		nint num3 = (nint)typeof(PixelsCounterGPU);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ rax_v13 (Il2CppClass<GameScripts.Utilities.Draw.PixelsCounterGPU>)+98]");
		object obj3 = 0;
		ComputeShader computeShader2 = pixelsCounterComputeShader;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v404 @ rdx_v7+4]");
		object obj4 = default;
		computeShader2.SetVector(0, (Vector4)(&obj4));
		RenderTexture renderTexture = this.renderTexture;
		nint num4 = (nint)renderTexture;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v405 @ rdx_v9 (Il2CppClass<UnityEngine.RenderTexture>)+180] (should have been resolved before IL gen)");
		object obj5 = default;
		float num5 = (float)obj5 * 0.125f;
		double num6 = Math.Ceiling(num5);
		RenderTexture renderTexture2 = this.renderTexture;
		nint num7 = (nint)renderTexture2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v439 @ rdx_v11 (Il2CppClass<UnityEngine.RenderTexture>)+1A0] (should have been resolved before IL gen)");
		object obj6 = default;
		float num8 = (float)obj6 * 0.125f;
		double num9 = Math.Ceiling(num8);
		int threadGroupsZ = default;
		pixelsCounterComputeShader.Dispatch(kernelHandle, (int)num6, (int)num9, threadGroupsZ);
		Action<AsyncGPUReadbackRequest> callback = (AsyncGPUReadbackRequest request) =>
		{
			//IL_0082: Expected Ref, but got VT
			//IL_0021: Expected I4, but got Obj
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected I4, but got Unknown
			bool hasError = ((AsyncGPUReadbackRequest*)request)->hasError;
			if (!hasError)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180805AA0");
				object obj8 = default;
				object obj7 = obj8;
				CurrentPixelsCount__BackingField = (int)obj7;
				int num10 = obj7 - previousPixelsCount;
				NewPixelsCount__BackingField = num10;
				if ((hasError ? 1 : 0) < (false ? 1 : 0))
				{
					NewPixelsCount__BackingField = 0;
				}
				Action onPixelsCountUpdated = this.m_OnPixelsCountUpdated;
				previousPixelsCount = CurrentPixelsCount__BackingField;
				if (this.m_OnPixelsCountUpdated != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v59.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
				}
			}
			isRequested = false;
		};
		AsyncGPUReadbackRequest asyncGPUReadbackRequest = AsyncGPUReadback.Request(resultBuffer, callback);
		isRequested = true;
	}

	private void OnDestroy()
	{
		StopDetection();
	}

	static PixelsCounterGPU()
	{
		//IL_0045: Expected I, but got Obj
		//IL_0055: Expected Obj, but got I
		//IL_005d: Expected Obj, but got I4
		//IL_0079: Expected I, but got Obj
		//IL_0089: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		int num = Shader.PropertyToID("_InputTexture");
		nint num2 = (nint)typeof(PixelsCounterGPU);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.Utilities.Draw.PixelsCounterGPU>)+98]");
		object obj = 0;
		obj = num;
		int num3 = Shader.PropertyToID("_TargetColor");
		nint num4 = (nint)typeof(PixelsCounterGPU);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v5 (Il2CppClass<GameScripts.Utilities.Draw.PixelsCounterGPU>)+98]");
		object obj2 = 0;
		int num5 = Shader.PropertyToID("_Result");
		nint num6 = (nint)typeof(PixelsCounterGPU);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rcx_v7 (Il2CppClass<GameScripts.Utilities.Draw.PixelsCounterGPU>)+98]");
		object obj3 = 0;
	}

	private unsafe void _003CUpdateCount_003Eb__25_0(AsyncGPUReadbackRequest request)
	{
		//IL_0082: Expected Ref, but got VT
		//IL_0021: Expected I4, but got Obj
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		bool hasError = ((AsyncGPUReadbackRequest*)request)->hasError;
		if (!hasError)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180805AA0");
			object obj2 = default;
			object obj = obj2;
			CurrentPixelsCount__BackingField = (int)obj;
			int num = obj - previousPixelsCount;
			NewPixelsCount__BackingField = num;
			if ((hasError ? 1 : 0) < (false ? 1 : 0))
			{
				NewPixelsCount__BackingField = 0;
			}
			Action onPixelsCountUpdated = this.m_OnPixelsCountUpdated;
			previousPixelsCount = CurrentPixelsCount__BackingField;
			if (this.m_OnPixelsCountUpdated != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v59.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
		isRequested = false;
	}
}
