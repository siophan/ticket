using System;
using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.PaperDrape;
using GameScripts.Services.ConfigsProvider;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Services.PaperDrapeService
{
	public class PaperDrapeService : IPaperDrapeService, IService, IInjectable
	{
		private const int StagingSlots = 4096;

		// floats per slot (matches PaperDrapeFallbackBuffer size and the shader's _SlotStride)
		private const int SlotStride = 210;

		// [recovered]
		private static readonly int NodesId = Shader.PropertyToID("_Nodes");

		private static readonly int StagedNodesId = Shader.PropertyToID("_StagedNodes");

		private static readonly int StagedSlotsId = Shader.PropertyToID("_StagedSlots");

		private static readonly int SlotStrideId = Shader.PropertyToID("_SlotStride");

		private readonly HashSet<int> dirtySlots;

		private readonly List<Vector2Int> freeRanges;

		private readonly GraphicsBuffer stagedNodesBuffer;

		private readonly GraphicsBuffer stagedSlotsBuffer;

		private NativeArray<float> nodes;

		private NativeArray<float> stagedNodes;

		private NativeArray<int> stagedSlots;

		private GraphicsBuffer buffer;

		private int capacity;

		private bool isEverythingDirty;

		private ComputeShader uploadShader;

		private int copyKernel;

		// [recovered]
		public NativeArray<float> Nodes => nodes;

		// [recovered]
		public PaperDrapeService()
		{
			dirtySlots = new HashSet<int>();
			freeRanges = new List<Vector2Int>();
			stagedNodes = new NativeArray<float>(StagingSlots * SlotStride, Allocator.Persistent);
			stagedSlots = new NativeArray<int>(StagingSlots, Allocator.Persistent);
			stagedNodesBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, stagedNodes.Length, 4);
			stagedSlotsBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, StagingSlots, 4);
			RenderPipelineManager.beginContextRendering += Upload;
			Application.quitting += Release;
		}

		// [recovered]
		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
			uploadShader = configsProvider.GetConfig<PaperDrapeConfig>().UploadShader;
			copyKernel = uploadShader.FindKernel("CopyStagedSlots");
		}

		// [recovered] free ranges are (x = first slot, y = slot count)
		public int ReserveSlots(int count)
		{
			for (int i = 0; i < freeRanges.Count; i++)
			{
				Vector2Int range = freeRanges[i];
				if (range.y < count)
				{
					continue;
				}
				if (range.y != count)
				{
					freeRanges[i] = new Vector2Int(range.x + count, range.y - count);
				}
				else
				{
					freeRanges.RemoveAt(i);
				}
				ClearSlots(range.x, count);
				return range.x;
			}
			int firstSlot = capacity;
			Grow(firstSlot + count);
			freeRanges.Add(new Vector2Int(firstSlot + count, capacity - firstSlot - count));
			freeRanges.RemoveAll((Vector2Int range) => range.y <= 0);
			return firstSlot;
		}

		// [recovered] adds the range, sorts by start and merges touching ranges
		public void ReleaseSlots(int firstSlot, int count)
		{
			freeRanges.Add(new Vector2Int(firstSlot, count));
			freeRanges.Sort((Vector2Int a, Vector2Int b) => a.x.CompareTo(b.x));
			for (int i = freeRanges.Count - 1; i > 0; i--)
			{
				Vector2Int previous = freeRanges[i - 1];
				Vector2Int current = freeRanges[i];
				if (previous.x + previous.y == current.x)
				{
					freeRanges[i - 1] = new Vector2Int(previous.x, previous.y + current.y);
					freeRanges.RemoveAt(i);
				}
			}
		}

		// [recovered]
		public void WriteSlot(int slot, NativeArray<float> source, int sourceStart)
		{
			NativeArray<float>.Copy(source, sourceStart, nodes, slot * SlotStride, SlotStride);
			MarkDirty(slot);
		}

		// [recovered]
		public void WriteSlot(int slot, float[] source, int sourceStart)
		{
			NativeArray<float>.Copy(source, sourceStart, nodes, slot * SlotStride, SlotStride);
			MarkDirty(slot);
		}

		// [recovered]
		public void ReadSlot(int slot, float[] destination, int destinationStart)
		{
			NativeArray<float>.Copy(nodes, slot * SlotStride, destination, destinationStart, SlotStride);
		}

		// [recovered]
		public uint UserValueOf(int slot)
		{
			return (uint)(slot + 1);
		}

		// [recovered]
		private void MarkDirty(int slot)
		{
			if (!isEverythingDirty)
			{
				dirtySlots.Add(slot);
			}
		}

		// [recovered] (the original clears the float range with a memclear)
		private void ClearSlots(int firstSlot, int count)
		{
			int start = firstSlot * SlotStride;
			int end = (firstSlot + count) * SlotStride;
			for (int i = start; i < end; i++)
			{
				nodes[i] = 0f;
			}
			for (int slot = firstSlot; slot < firstSlot + count; slot++)
			{
				MarkDirty(slot);
			}
		}

		// [recovered]
		private void Grow(int neededCapacity)
		{
			int newCapacity = Mathf.Max(neededCapacity, capacity * 2, 64);
			NativeArray<float> newNodes = new NativeArray<float>(newCapacity * SlotStride, Allocator.Persistent);
			if (nodes.IsCreated)
			{
				NativeArray<float>.Copy(nodes, newNodes, nodes.Length);
				nodes.Dispose();
			}
			nodes = newNodes;
			buffer?.Dispose();
			buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, nodes.Length, 4);
			Shader.SetGlobalBuffer(PaperDrapeFallbackBuffer.NodesId, buffer);
			capacity = newCapacity;
			isEverythingDirty = true;
			dirtySlots.Clear();
		}

		// [recovered]
		private void RemoveEmptyRanges()
		{
			freeRanges.RemoveAll((Vector2Int range) => range.y <= 0);
		}

		// [recovered]
		private void Upload(ScriptableRenderContext context, List<Camera> cameras)
		{
			if (buffer == null)
			{
				return;
			}
			if (!isEverythingDirty)
			{
				if (dirtySlots.Count > 0)
				{
					CopyDirtySlots();
				}
			}
			else
			{
				buffer.SetData(nodes);
			}
			isEverythingDirty = false;
			dirtySlots.Clear();
		}

		// [recovered]
		private void CopyDirtySlots()
		{
			uploadShader.SetBuffer(copyKernel, NodesId, buffer);
			uploadShader.SetBuffer(copyKernel, StagedNodesId, stagedNodesBuffer);
			uploadShader.SetBuffer(copyKernel, StagedSlotsId, stagedSlotsBuffer);
			uploadShader.SetInt(SlotStrideId, SlotStride);
			int staged = 0;
			foreach (int slot in dirtySlots)
			{
				NativeArray<float>.Copy(nodes, slot * SlotStride, stagedNodes, staged * SlotStride, SlotStride);
				stagedSlots[staged] = slot;
				staged++;
				if (staged >= StagingSlots)
				{
					CopyStagedSlots(staged);
					staged = 0;
				}
			}
			if (staged > 0)
			{
				CopyStagedSlots(staged);
			}
		}

		// [recovered] (kernel is numthreads(64,1,1), one group per staged slot)
		private void CopyStagedSlots(int count)
		{
			stagedNodesBuffer.SetData(stagedNodes, 0, 0, count * SlotStride);
			stagedSlotsBuffer.SetData(stagedSlots, 0, 0, count);
			uploadShader.Dispatch(copyKernel, count, 1, 1);
		}

		// [recovered]
		private void Release()
		{
			RenderPipelineManager.beginContextRendering -= Upload;
			Application.quitting -= Release;
			buffer?.Dispose();
			buffer = null;
			stagedNodesBuffer.Dispose();
			stagedSlotsBuffer.Dispose();
			if (nodes.IsCreated)
			{
				nodes.Dispose();
			}
			stagedNodes.Dispose();
			stagedSlots.Dispose();
			PaperDrapeFallbackBuffer.Bind();
		}
	}
}
