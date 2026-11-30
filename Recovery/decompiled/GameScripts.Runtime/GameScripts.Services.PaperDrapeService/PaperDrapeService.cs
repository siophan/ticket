using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.PaperDrape;
using GameScripts.Services.ConfigsProvider;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameScripts.Services.PaperDrapeService;

public class PaperDrapeService : IPaperDrapeService, IService, IInjectable
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<Vector2Int> _003C_003E9__22_0;

		public static Predicate<Vector2Int> _003C_003E9__30_0;

		static _003C_003Ec()
		{
			//IL_001e: Expected I, but got Obj
			//IL_002e: Expected Obj, but got I
			_003C_003Ec obj = new _003C_003Ec();
			nint num = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ rcx_v4 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService+<>c>)+98]");
			object obj2 = 0;
			obj2 = obj;
		}

		internal int _003CReleaseSlots_003Eb__22_0(Vector2Int a, Vector2Int b)
		{
			//IL_000d: Expected I4, but got VT
			int num = default;
			return num.CompareTo((int)b);
		}

		internal bool _003CRemoveEmptyRanges_003Eb__30_0(Vector2Int range)
		{
			//IL_000e: Expected Obj, but got VT
			object obj = range >> 32;
			object obj2 = obj ^ obj;
			object obj3 = obj & obj2;
			bool flag = (nint)obj3 < 0;
			bool flag2 = (nint)obj < 0;
			bool flag3 = obj == null;
			bool flag4 = flag2 != flag;
			return flag4 | flag3;
		}
	}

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

	public NativeArray<float> Nodes
	{
		get
		{
			//IL_0010: Expected Obj, but got I
			//IL_0012: Expected VT, but got Obj
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [methodInfo @ rdx (Il2CppMethodInfo)+30]");
			PaperDrapeService paperDrapeService = (PaperDrapeService)0;
			return (NativeArray<float>)this;
		}
	}

	public PaperDrapeService()
	{
		//IL_0042: Expected VT, but got I4
		//IL_005c: Expected VT, but got I4
		HashSet<int> hashSet = new HashSet<int>();
		dirtySlots = hashSet;
		List<Vector2Int> list = new List<Vector2Int>();
		freeRanges = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		stagedNodes = (NativeArray<float>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		stagedSlots = (NativeArray<int>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.PaperDrapeService.PaperDrapeService)+48]");
		GraphicsBuffer graphicsBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 0, 4);
		stagedNodesBuffer = graphicsBuffer;
		GraphicsBuffer graphicsBuffer2 = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 4096, 4);
		stagedSlotsBuffer = graphicsBuffer2;
		Action<ScriptableRenderContext, List<Camera>> value = Upload;
		RenderPipelineManager.beginContextRendering += value;
		Action value2 = Release;
		Application.quitting += value2;
	}

	private void Construct(IConfigsProvider configsProvider)
	{
		//IL_000d: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00d0: Expected Obj, but got I
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		nint num = (nint)configsProvider;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r8_v7+v117 @ rax_v13*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v42 @ r10_v2 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ r8_v7+8+v172 @ rdx_v10*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rsi_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rax_v4+8]");
		PaperDrapeConfig config = ((IConfigsProvider)0).GetConfig<PaperDrapeConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v188 @ rax_v5 (GameScripts.PaperDrape.PaperDrapeConfig)+8] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v6+40]");
		uploadShader = (ComputeShader)0;
		int num4 = uploadShader.FindKernel("CopyStagedSlots");
		copyKernel = num4;
	}

	public int ReserveSlots(int count)
	{
		//IL_0143: Expected VT, but got I4
		//IL_016c: Expected Obj, but got I
		//IL_003f: Expected I4, but got VT
		//IL_01c6: Expected Obj, but got I
		//IL_02a3: Expected I4, but got Obj
		//IL_00cd: Expected VT, but got I4
		//IL_02fe: Expected I, but got Obj
		//IL_02b3: Expected Obj, but got I
		//IL_02c3: Expected Obj, but got I
		//IL_022b: Expected I, but got Obj
		//IL_023b: Expected Obj, but got I
		List<Vector2Int> list = freeRanges;
		int num = 0;
		int num2 = 0;
		int num4;
		while (true)
		{
			int num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rcx_v5 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
			if ((nint)num3 < (nint)0)
			{
				num4 = (int)freeRanges.get_Item(num);
				list = freeRanges;
				int num5 = num4 >> 32;
				if (num5 < count)
				{
					num++;
					num2 = num;
					continue;
				}
				int num6 = num4 >> 32;
				if (num6 != count)
				{
					Vector2Int value = (Vector2Int)(num4 + count);
					freeRanges.set_Item(num, value);
				}
				else
				{
					freeRanges.RemoveAt(num);
				}
				ClearSlots(num4, count);
				break;
			}
			int neededCapacity = count + capacity;
			Grow(neededCapacity);
			List<Vector2Int> list2 = freeRanges;
			Vector2Int item = (Vector2Int)(capacity + count);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rcx_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rcx_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rcx_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
			nint num7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r8_v6+18]");
			if (num7 >= 0)
			{
				list2.AddWithResize(item);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rcx_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
				object obj2 = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rcx_v8 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
				nint num8 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r8_v6+18]");
				if (num8 >= 0)
				{
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					return (int)ex;
				}
			}
			nint num9 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ rcx_v11 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService+<>c>)+98]");
			object CS_0024_003C_003E8__locals0 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v416 @ rax_v17+10]");
			Predicate<Vector2Int> match = (Predicate<Vector2Int>)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v416 @ rax_v17+10]");
			if ((nint)0 == 0)
			{
				Predicate<Vector2Int> predicate = (Vector2Int range) =>
				{
					//IL_000e: Expected Obj, but got VT
					object obj4 = range >> 32;
					object obj5 = obj4 ^ obj4;
					object obj6 = obj4 & obj5;
					bool flag = (nint)obj6 < 0;
					bool flag2 = (nint)obj4 < 0;
					bool flag3 = obj4 == null;
					bool flag4 = flag2 != flag;
					return flag4 | flag3;
				};
				nint num10 = (nint)typeof(_003C_003Ec);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ rax_v23 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService+<>c>)+98]");
				object obj3 = 0;
				match = predicate;
			}
			int num11 = freeRanges.RemoveAll(match);
			num4 = capacity;
			break;
		}
		return num4;
	}

	public void ReleaseSlots(int firstSlot, int count)
	{
		//IL_0029: Expected Obj, but got I
		//IL_0083: Expected Obj, but got I
		//IL_0068: Expected VT, but got I4
		//IL_0238: Expected I, but got Obj
		//IL_024d: Expected Obj, but got I
		//IL_025d: Expected Obj, but got I
		//IL_00be: Expected I, but got Obj
		//IL_00ce: Expected Obj, but got I
		//IL_015b: Expected I4, but got VT
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		//IL_0188: Invalid comparison between Obj and VT
		//IL_01c7: Expected VT, but got I4
		List<Vector2Int> list = freeRanges;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+1C]");
		_ = (nint)0 + (nint)1;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+10]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r8_v3+18]");
		if (num >= 0)
		{
			list.AddWithResize((Vector2Int)firstSlot);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rcx_v2 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
			object obj2 = (nint)0 + (nint)1;
		}
		nint num2 = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v339 @ rcx_v6 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v341 @ rax_v8+8]");
		Comparison<Vector2Int> comparison = (Comparison<Vector2Int>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v341 @ rax_v8+8]");
		if ((nint)0 == 0)
		{
			Comparison<Vector2Int> comparison2 = (Vector2Int a, Vector2Int b) =>
			{
				//IL_000d: Expected I4, but got VT
				int num7 = default;
				return num7.CompareTo((int)b);
			};
			nint num3 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v364 @ rax_v23 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService+<>c>)+98]");
			object obj3 = 0;
			comparison = comparison2;
		}
		freeRanges.Sort(comparison);
		List<Vector2Int> list2 = freeRanges;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v125 @ rdi_v6 (System.Collections.Generic.List`1<UnityEngine.Vector2Int>)+18]");
		int num4 = (int)(-1);
		if (num4 <= 0)
		{
			return;
		}
		int num5 = num4 - 1;
		object obj5 = default;
		do
		{
			int num6 = (int)freeRanges.get_Item(num5);
			Vector2Int vector2Int = freeRanges.get_Item(num4);
			object obj4 = obj5 + num6;
			if (obj4 == (object)vector2Int)
			{
				Vector2Int vector2Int2 = freeRanges.get_Item(num4);
				freeRanges.set_Item(num5, (Vector2Int)num6);
				freeRanges.RemoveAt(num4);
			}
			num4--;
			num5--;
		}
		while (num4 > 0);
	}

	public void WriteSlot(int slot, NativeArray<float> source, int sourceStart)
	{
		//IL_000e: Expected Obj, but got I4
		object obj = slot * 210;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD6090");
		if (!isEverythingDirty)
		{
			bool flag = dirtySlots.Add(slot);
		}
	}

	public void WriteSlot(int slot, float[] source, int sourceStart)
	{
		//IL_000f: Expected Obj, but got I4
		object obj = slot * 210;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD5EA0");
		if (!isEverythingDirty)
		{
			bool flag = dirtySlots.Add(slot);
		}
	}

	public void ReadSlot(int slot, float[] destination, int destinationStart)
	{
		//IL_000e: Expected Obj, but got I4
		object obj = slot * 210;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD5F90");
	}

	public uint UserValueOf(int slot)
	{
		return (uint)(slot + 1);
	}

	private void MarkDirty(int slot)
	{
		if (!isEverythingDirty)
		{
			bool flag = dirtySlots.Add(slot);
		}
	}

	private void ClearSlots(int firstSlot, int count)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_001b: Expected Obj, but got I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_00c2: Expected Obj, but got I4
		HashSet<int> hashSet = (HashSet<int>)(firstSlot * 210);
		object obj = firstSlot + count;
		nint num = (nint)(obj * 210);
		bool flag = (nint)hashSet >= num;
		HashSet<int> hashSet2 = hashSet;
		if (!flag)
		{
			object obj2 = hashSet * 4;
			hashSet2 = (HashSet<int>)(object)(nodes + obj2);
			bool flag2 = hashSet2.Add(0);
		}
		bool flag3 = (byte)(firstSlot + count) != 0;
		if (firstSlot >= (flag3 ? 1 : 0))
		{
			return;
		}
		object obj3 = count + firstSlot;
		int num2 = firstSlot;
		do
		{
			if (!isEverythingDirty)
			{
				flag3 = dirtySlots.Add(num2);
			}
			num2++;
		}
		while (num2 < (nint)obj3);
	}

	private unsafe void Grow(int neededCapacity)
	{
		//IL_0016: Expected Obj, but got I4
		//IL_004d: Expected I4, but got Obj
		//IL_01c4: Expected Obj, but got I4
		//IL_01d9: Invalid comparison between VT and I4
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected VT, but got Unknown
		//IL_012b: Expected Ref, but got VT
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00c8: Expected Obj, but got I4
		//IL_01a6: Expected I, but got Obj
		//IL_0238: Expected Obj, but got I
		//IL_0247: Expected I4, but got Obj
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected Obj, but got Unknown
		//IL_00f5: Expected I4, but got Obj
		object obj = capacity + capacity;
		int[] array = new int[3]
		{
			neededCapacity,
			(int)obj,
			64
		};
		int num;
		if (array.Length != 0)
		{
			bool flag = array.Length <= 1;
			num = neededCapacity;
			if (!flag)
			{
				object obj2 = array + 36;
				num = neededCapacity;
				object obj3 = 1;
				do
				{
					if ((nint)obj2 > num)
					{
						num = (int)obj2;
					}
					obj3++;
					obj2 += 4;
				}
				while ((nint)obj3 < array.Length);
			}
		}
		else
		{
			num = 0;
		}
		object obj4 = num * 210;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DDA9F0");
		if (nodes != (NativeArray<float>)(object)0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD6520");
			NativeArray<float> nativeArray = (NativeArray<float>)(this + 48);
			((NativeArray<float>*)nativeArray)->Dispose();
		}
		NativeArray<float> nativeArray2 = default;
		nodes = nativeArray2;
		if (buffer != null)
		{
			buffer.Dispose();
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Services.PaperDrapeService.PaperDrapeService)+38]");
		GraphicsBuffer graphicsBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 0, 4);
		buffer = graphicsBuffer;
		nint num2 = (nint)typeof(PaperDrapeFallbackBuffer);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v398 @ rcx_v15 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeFallbackBuffer>)+98]");
		object obj5 = 0;
		Shader.SetGlobalGraphicsBufferImpl((int)obj5, buffer);
		capacity = num;
		isEverythingDirty = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818FF890");
	}

	private void RemoveEmptyRanges()
	{
		//IL_0070: Expected I, but got Obj
		//IL_0085: Expected Obj, but got I
		//IL_0095: Expected Obj, but got I
		//IL_002c: Expected I, but got Obj
		//IL_003c: Expected Obj, but got I
		nint num = (nint)typeof(_003C_003Ec);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v48 @ rcx_v3 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService+<>c>)+98]");
		object CS_0024_003C_003E8__locals0 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rax_v3+10]");
		Predicate<Vector2Int> match = (Predicate<Vector2Int>)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rax_v3+10]");
		if ((nint)0 == 0)
		{
			Predicate<Vector2Int> predicate = (Vector2Int range) =>
			{
				//IL_000e: Expected Obj, but got VT
				object obj2 = range >> 32;
				object obj3 = obj2 ^ obj2;
				object obj4 = obj2 & obj3;
				bool flag = (nint)obj4 < 0;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = obj2 == null;
				bool flag4 = flag2 != flag;
				return flag4 | flag3;
			};
			nint num2 = (nint)typeof(_003C_003Ec);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rax_v10 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService+<>c>)+98]");
			object obj = 0;
			match = predicate;
		}
		int num3 = freeRanges.RemoveAll(match);
	}

	private void Upload(ScriptableRenderContext context, List<Camera> cameras)
	{
		if (buffer == null)
		{
			return;
		}
		if (!isEverythingDirty)
		{
			HashSet<int> hashSet = dirtySlots;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v26 @ rax_v6 (System.Collections.Generic.HashSet`1<System.Int32>)+20]");
			if ((nint)0 > (nint)0)
			{
				CopyDirtySlots();
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180950C30");
		}
		isEverythingDirty = false;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818FF890");
	}

	private unsafe void CopyDirtySlots()
	{
		//IL_0257: Expected I, but got Obj
		//IL_02c3: Expected Obj, but got I
		//IL_0020: Expected I4, but got Obj
		//IL_002e: Expected I, but got Obj
		//IL_003e: Expected Obj, but got I
		//IL_008e: Expected I, but got Obj
		//IL_009e: Expected Obj, but got I
		//IL_00ee: Expected I, but got Obj
		//IL_00fe: Expected Obj, but got I
		//IL_0175: Expected Obj, but got I4
		//IL_017e: Expected Obj, but got I4
		//IL_0193: Expected Obj, but got I4
		//IL_01a9: Expected Obj, but got I
		//IL_01ef: Expected Obj, but got Ref
		//IL_0219: Expected Obj, but got I4
		nint num = (nint)typeof(PaperDrapeService);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rax_v4 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService>)+98]");
		object obj = 0;
		if ((object)uploadShader != null)
		{
			uploadShader.Internal_SetGraphicsBuffer(copyKernel, (int)obj, buffer);
			nint num2 = (nint)typeof(PaperDrapeService);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rax_v11 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService>)+98]");
			object obj2 = 0;
			if ((object)uploadShader != null)
			{
				ComputeShader computeShader = uploadShader;
				int kernelIndex = copyKernel;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ r8_v3+4]");
				computeShader.Internal_SetGraphicsBuffer(kernelIndex, 0, stagedNodesBuffer);
				nint num3 = (nint)typeof(PaperDrapeService);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ rax_v13 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService>)+98]");
				object obj3 = 0;
				if ((object)uploadShader != null)
				{
					ComputeShader computeShader2 = uploadShader;
					int kernelIndex2 = copyKernel;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ r8_v5+8]");
					computeShader2.Internal_SetGraphicsBuffer(kernelIndex2, 0, stagedSlotsBuffer);
					nint num4 = (nint)typeof(PaperDrapeService);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ rax_v15 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService>)+98]");
					object obj4 = 0;
					if ((object)uploadShader != null)
					{
						ComputeShader computeShader3 = uploadShader;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rdx_v5+C]");
						computeShader3.SetInt(0, 210);
						if (dirtySlots != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1818E9740");
							int num5 = 0;
							object obj5 = 0;
							object obj6 = 0;
							HashSet<int>.Enumerator enumerator = default;
							NativeArray<float> nativeArray2 = default;
							while (enumerator.MoveNext())
							{
								obj6 = num5 * 210;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rax_v17+10]");
								object obj7 = (nint)0 * (nint)210;
								Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180DD6090");
								NativeArray<int> nativeArray = stagedSlots;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v247 @ rax_v17+10]");
								_ = 0;
								num5++;
								bool flag = num5 < 4096;
								obj5 = (object)(&nativeArray2);
								if (!flag)
								{
									CopyStagedSlots(num5);
									num5 = 0;
									obj5 = 0;
								}
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
							if (num5 > 0)
							{
								CopyStagedSlots(num5);
							}
							return;
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	private void CopyStagedSlots(int count)
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180950D30");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180950D30");
		int threadGroupsZ = default;
		uploadShader.Dispatch(copyKernel, count, 1, threadGroupsZ);
	}

	private unsafe void Release()
	{
		//IL_008a: Invalid comparison between VT and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected VT, but got Unknown
		//IL_00cb: Expected Ref, but got VT
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected VT, but got Unknown
		//IL_00df: Expected Ref, but got VT
		//IL_00f2: Expected I, but got Obj
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected VT, but got Unknown
		//IL_00b2: Expected Ref, but got VT
		//IL_017f: Expected Obj, but got I
		//IL_01c4: Expected Obj, but got I
		//IL_01d9: Expected Obj, but got I
		//IL_01d9: Expected I4, but got Obj
		//IL_0123: Expected I, but got Obj
		//IL_0133: Expected Obj, but got I
		//IL_0146: Expected I, but got Obj
		Action<ScriptableRenderContext, List<Camera>> value = Upload;
		RenderPipelineManager.beginContextRendering -= value;
		Action value2 = Release;
		Application.quitting -= value2;
		if (buffer != null)
		{
			buffer.Dispose();
		}
		buffer = null;
		stagedNodesBuffer.Dispose();
		stagedSlotsBuffer.Dispose();
		if (nodes != (NativeArray<float>)(object)0)
		{
			NativeArray<float> nativeArray = (NativeArray<float>)(this + 48);
			((NativeArray<float>*)nativeArray)->Dispose();
		}
		NativeArray<float> nativeArray2 = (NativeArray<float>)(this + 64);
		((NativeArray<float>*)nativeArray2)->Dispose();
		NativeArray<int> nativeArray3 = (NativeArray<int>)(this + 80);
		((NativeArray<int>*)nativeArray3)->Dispose();
		nint num = (nint)typeof(PaperDrapeFallbackBuffer);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ rcx_v20 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeFallbackBuffer>)+98]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v244 @ rax_v21+8]");
		bool flag = (nint)0 != 0;
		nint num2 = num;
		if (!flag)
		{
			GraphicsBuffer graphicsBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 210, 4);
			nint num3 = (nint)typeof(PaperDrapeFallbackBuffer);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v263 @ rcx_v25 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeFallbackBuffer>)+98]");
			object obj2 = 0;
			num2 = (nint)typeof(PaperDrapeFallbackBuffer);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v257 @ rcx_v21 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeFallbackBuffer>)+98]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ rdx_v14+8]");
		Shader.SetGlobalGraphicsBufferImpl((int)obj3, (GraphicsBuffer)0);
	}

	static PaperDrapeService()
	{
		//IL_0076: Expected I, but got Obj
		//IL_0086: Expected Obj, but got I
		//IL_008e: Expected Obj, but got I4
		//IL_00aa: Expected I, but got Obj
		//IL_00ba: Expected Obj, but got I
		//IL_0013: Expected I, but got Obj
		//IL_0023: Expected Obj, but got I
		//IL_0044: Expected I, but got Obj
		//IL_0054: Expected Obj, but got I
		int num = Shader.PropertyToID("_Nodes");
		nint num2 = (nint)typeof(PaperDrapeService);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v31 @ rcx_v3 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService>)+98]");
		object obj = 0;
		obj = num;
		int num3 = Shader.PropertyToID("_StagedNodes");
		nint num4 = (nint)typeof(PaperDrapeService);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rcx_v5 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService>)+98]");
		object obj2 = 0;
		int num5 = Shader.PropertyToID("_StagedSlots");
		nint num6 = (nint)typeof(PaperDrapeService);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rcx_v7 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService>)+98]");
		object obj3 = 0;
		int num7 = Shader.PropertyToID("_SlotStride");
		nint num8 = (nint)typeof(PaperDrapeService);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ rcx_v9 (Il2CppClass<GameScripts.Services.PaperDrapeService.PaperDrapeService>)+98]");
		object obj4 = 0;
	}
}
