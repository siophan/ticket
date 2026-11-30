using System.Collections.Generic;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Services.ConfigsProvider;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Services.PaperDrapeService
{
	public class PaperDrapeService : IPaperDrapeService, IService, IInjectable
	{
		private const int StagingSlots = 4096;

		private static readonly int NodesId;

		private static readonly int StagedNodesId;

		private static readonly int StagedSlotsId;

		private static readonly int SlotStrideId;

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

		public NativeArray<float> Nodes => default;

		[Inject]
		private void Construct(IConfigsProvider configsProvider)
		{
		}

		public int ReserveSlots(int count)
		{
			return 0;
		}

		public void ReleaseSlots(int firstSlot, int count)
		{
		}

		public void WriteSlot(int slot, NativeArray<float> source, int sourceStart)
		{
		}

		public void WriteSlot(int slot, float[] source, int sourceStart)
		{
		}

		public void ReadSlot(int slot, float[] destination, int destinationStart)
		{
		}

		public uint UserValueOf(int slot)
		{
			return 0u;
		}

		private void MarkDirty(int slot)
		{
		}

		private void ClearSlots(int firstSlot, int count)
		{
		}

		private void Grow(int neededCapacity)
		{
		}

		private void RemoveEmptyRanges()
		{
		}

		private void Upload(ScriptableRenderContext context, List<Camera> cameras)
		{
		}

		private void CopyDirtySlots()
		{
		}

		private void CopyStagedSlots(int count)
		{
		}

		private void Release()
		{
		}
	}
}
