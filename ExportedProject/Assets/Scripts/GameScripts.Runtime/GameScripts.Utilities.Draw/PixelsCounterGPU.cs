using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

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

		private readonly uint[] resultData = new uint[1];

		private bool isRequested;

		private static readonly int InputTexture = Shader.PropertyToID("_InputTexture");

		private static readonly int TargetColor = Shader.PropertyToID("_TargetColor");

		private static readonly int Result = Shader.PropertyToID("_Result");

		private int previousPixelsCount;

		[CompilerGenerated]
		private Action m_OnPixelsCountUpdated;

		public int CurrentPixelsCount { get; private set; }

		public int NewPixelsCount { get; private set; }

		public event Action OnPixelsCountUpdated
		{
			add
			{
				m_OnPixelsCountUpdated = (Action)Delegate.Combine(m_OnPixelsCountUpdated, value);
			}
			remove
			{
				m_OnPixelsCountUpdated = (Action)Delegate.Remove(m_OnPixelsCountUpdated, value);
			}
		}

		// [recovered]
		public void StartDetection(RenderTexture renderTexture, Color targetColor)
		{
			StopDetection();
			this.renderTexture = renderTexture;
			this.targetColor = new Color(Mathf.GammaToLinearSpace(targetColor.r), Mathf.GammaToLinearSpace(targetColor.g), Mathf.GammaToLinearSpace(targetColor.b), targetColor.a);
			kernelHandle = pixelsCounterComputeShader.FindKernel("CSMain");
			resultBuffer = new ComputeBuffer(1, 4, ComputeBufferType.Structured);
			previousPixelsCount = CurrentPixelsCount;
		}

		// [recovered]
		public void StopDetection()
		{
			isRequested = false;
			if (resultBuffer != null && resultBuffer.IsValid())
			{
				resultData[0] = 0u;
				resultBuffer.SetData(resultData);
				resultBuffer.Dispose();
			}
		}

		// [recovered]
		public void Clear()
		{
			CurrentPixelsCount = previousPixelsCount;
			NewPixelsCount = 0;
		}

		// [recovered]
		public void UpdateCount()
		{
			if (isRequested)
			{
				return;
			}
			resultData[0] = 0u;
			resultBuffer.SetData(resultData);
			pixelsCounterComputeShader.SetTexture(kernelHandle, InputTexture, renderTexture);
			pixelsCounterComputeShader.SetBuffer(kernelHandle, Result, resultBuffer);
			pixelsCounterComputeShader.SetVector(TargetColor, targetColor);
			int threadGroupsX = (int)Math.Ceiling(renderTexture.width * 0.125f);
			int threadGroupsY = (int)Math.Ceiling(renderTexture.height * 0.125f);
			pixelsCounterComputeShader.Dispatch(kernelHandle, threadGroupsX, threadGroupsY, 1);
			AsyncGPUReadback.Request(resultBuffer, delegate(AsyncGPUReadbackRequest request)
			{
				if (!request.hasError)
				{
					CurrentPixelsCount = (int)request.GetData<uint>()[0];
					NewPixelsCount = CurrentPixelsCount - previousPixelsCount;
					if (NewPixelsCount < 0)
					{
						NewPixelsCount = 0;
					}
					previousPixelsCount = CurrentPixelsCount;
					m_OnPixelsCountUpdated?.Invoke();
				}
				isRequested = false;
			});
			isRequested = true;
		}

		// [recovered]
		private void OnDestroy()
		{
			StopDetection();
		}
	}
}
