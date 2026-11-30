using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Utilities.Extensions;

namespace GameScripts.Levels;

public class LevelsConfig : ConfigsContainerDictionary<LevelConfig, LevelId>
{
	private List<LevelId> StartingLevels__BackingField;

	private List<LevelId> RandomLevels__BackingField;

	private readonly List<int> precalculatedRandomLevelIndices;

	private int lastPrecalculatedRandomLevelIndex;

	public List<LevelId> StartingLevels
	{
		get
		{
			return StartingLevels__BackingField;
		}
		private set
		{
			StartingLevels__BackingField = value;
		}
	}

	public List<LevelId> RandomLevels
	{
		get
		{
			return RandomLevels__BackingField;
		}
		private set
		{
			RandomLevels__BackingField = value;
		}
	}

	public int StartingLevelsCount
	{
		get
		{
			//IL_0044: Expected I4, but got Obj
			List<LevelId> list = StartingLevels__BackingField;
			if (StartingLevels__BackingField != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
				return 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public int RandomLevelsCount
	{
		get
		{
			//IL_0044: Expected I4, but got Obj
			List<LevelId> list = RandomLevels__BackingField;
			if (RandomLevels__BackingField != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
				return 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public bool IsEmpty
	{
		get
		{
			//IL_00a7: Expected I4, but got Obj
			List<LevelId> list = StartingLevels__BackingField;
			if (StartingLevels__BackingField != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rax_v1 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
				if ((nint)0 != 0)
				{
					return false;
				}
				List<LevelId> list2 = RandomLevels__BackingField;
				if (RandomLevels__BackingField != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v4 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
					return (nint)0 == 0;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void OnEnable()
	{
		//IL_009a: Expected I4, but got I8
		if (StartingLevels__BackingField == null)
		{
			List<LevelId> list = new List<LevelId>();
			StartingLevels__BackingField = list;
		}
		if (RandomLevels__BackingField == null)
		{
			List<LevelId> list2 = new List<LevelId>();
			RandomLevels__BackingField = list2;
		}
		List<int> list3 = precalculatedRandomLevelIndices;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ rcx_v4 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		lastPrecalculatedRandomLevelIndex = -1;
	}

	public bool TryGetLevelToSpawnConfig(int levelIndex, out LevelConfig levelConfig)
	{
		bool flag = levelIndex < 0;
		int levelIndex2 = 0;
		if (!flag)
		{
			levelIndex2 = levelIndex;
		}
		return TryGetLevelIdToSpawn(levelIndex2, out levelConfig);
	}

	public unsafe bool TryGetStartingLevelToSpawnConfig(int startingLevelIndex, out LevelConfig levelConfig)
	{
		//IL_009d: Expected I4, but got Obj
		ref LevelConfig reference;
		if (startingLevelIndex >= 0)
		{
			List<LevelId> list = StartingLevels__BackingField;
			if (StartingLevels__BackingField == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v5 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
			if ((nint)startingLevelIndex < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
				LevelId configId = default;
				LevelConfig config = GetConfig(configId);
				reference = ref *(LevelConfig*)config;
				return true;
			}
		}
		reference = ref *(LevelConfig*)null;
		return false;
	}

	public unsafe bool TryGetRandomLevelToSpawnConfig(int randomLevelIndex, out LevelConfig levelConfig)
	{
		//IL_009d: Expected I4, but got Obj
		ref LevelConfig reference;
		if (randomLevelIndex >= 0)
		{
			List<LevelId> list = RandomLevels__BackingField;
			if (RandomLevels__BackingField == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ rax_v5 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
			if ((nint)randomLevelIndex < (nint)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
				LevelId configId = default;
				LevelConfig config = GetConfig(configId);
				reference = ref *(LevelConfig*)config;
				return true;
			}
		}
		reference = ref *(LevelConfig*)null;
		return false;
	}

	private unsafe bool TryGetLevelIdToSpawn(int levelIndex, out LevelConfig levelConfig)
	{
		//IL_025d: Expected I4, but got Obj
		List<LevelId> list = StartingLevels__BackingField;
		ref LevelConfig reference;
		if (StartingLevels__BackingField != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
			if ((nint)0 == 0)
			{
				List<LevelId> list2 = RandomLevels__BackingField;
				if (RandomLevels__BackingField == null)
				{
					goto IL_024f;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ rax_v20 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
				if ((nint)0 == 0)
				{
					reference = ref *(LevelConfig*)null;
					return false;
				}
			}
			int num = default;
			if (num >= 0)
			{
				List<LevelId> list3 = StartingLevels__BackingField;
				int num2 = num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v19 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
				if ((nint)num2 < (nint)0)
				{
					if (list3 == null)
					{
						goto IL_024f;
					}
					List<LevelId> list4 = list3;
					goto IL_02c2;
				}
			}
			List<LevelId> list5 = RandomLevels__BackingField;
			if (RandomLevels__BackingField != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v13 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
				bool flag = (nint)0 < (nint)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ rax_v13 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
				if ((nint)0 != 0)
				{
					List<LevelId> list6 = StartingLevels__BackingField;
					int num3 = num;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v264 @ rax_v16 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
					int num4 = (int)((nint)num3 - (nint)0);
					int num5 = 0;
					if (!flag)
					{
						num5 = num4;
					}
					int requiredCount = num5 + 1;
					EnsureRandomLevelsPrecalculated(requiredCount);
					if (precalculatedRandomLevelIndices != null)
					{
						int num6 = precalculatedRandomLevelIndices.get_Item(num5);
						if (RandomLevels__BackingField != null)
						{
							num = num6;
							List<LevelId> list4 = RandomLevels__BackingField;
							goto IL_02c2;
						}
					}
				}
				else
				{
					List<LevelId> list4 = StartingLevels__BackingField;
					if (StartingLevels__BackingField != null)
					{
						int num7 = num;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v297 @ rcx_v4 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
						num = (int)((nint)num7 % (nint)0);
						goto IL_02c2;
					}
				}
			}
		}
		goto IL_024f;
		IL_02c2:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
		LevelId configId = default;
		LevelConfig config = GetConfig(configId);
		reference = ref *(LevelConfig*)config;
		return true;
		IL_024f:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void EnsureRandomLevelsPrecalculated(int requiredCount)
	{
		//IL_00df: Expected Obj, but got I
		//IL_00f4: Expected Obj, but got I
		//IL_0157: Expected Obj, but got I
		//IL_021c: Expected Obj, but got I
		//IL_0231: Expected Obj, but got I
		//IL_0286: Expected Obj, but got I
		//IL_03f9: Expected Obj, but got I
		//IL_02aa: Expected Obj, but got I
		//IL_0310: Expected Obj, but got I
		List<int> list = precalculatedRandomLevelIndices;
		int num = requiredCount;
		int num7 = default;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v233 @ rax_v2 (System.Collections.Generic.List`1<System.Int32>)+18]");
			if ((nint)0 >= (nint)requiredCount)
			{
				break;
			}
			List<LevelId> list2 = RandomLevels__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rax_v4 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v214 @ rax_v4 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
				List<int> list3 = new List<int>(0);
				List<LevelId> list4 = RandomLevels__BackingField;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v33 @ rdi_v4 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
				List<int> list5 = new List<int>(0);
				int num2 = 0;
				while (true)
				{
					List<LevelId> list6 = RandomLevels__BackingField;
					int num3 = num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ rax_v12 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
					if ((nint)num3 >= (nint)0)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+10]");
					object obj = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
					nint num4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ rdx_v22+18]");
					if (num4 >= 0)
					{
						list5.AddWithResize(num2);
						num2++;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
						object obj3 = (nint)0 + (nint)1;
						num2++;
					}
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
				if ((nint)0 > (nint)1 && lastPrecalculatedRandomLevelIndex >= 0)
				{
					bool flag = list5.Remove(lastPrecalculatedRandomLevelIndex);
					ListExtensions.Shuffle(list5);
					int item = list5.get_Item(0);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ rax_v7 (System.Collections.Generic.List`1<System.Int32>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ rax_v7 (System.Collections.Generic.List`1<System.Int32>)+10]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ rax_v7 (System.Collections.Generic.List`1<System.Int32>)+18]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ rax_v7 (System.Collections.Generic.List`1<System.Int32>)+18]");
					nint num5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rdx_v15+18]");
					if (num5 >= 0)
					{
						list3.AddWithResize(item);
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ rax_v7 (System.Collections.Generic.List`1<System.Int32>)+18]");
						object obj6 = (nint)0 + (nint)1;
					}
					list5.RemoveAt(0);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+10]");
					object obj7 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
					object obj8 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
					nint num6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ r8_v15+18]");
					if (num6 >= 0)
					{
						list5.AddWithResize(lastPrecalculatedRandomLevelIndex);
						ListExtensions.Shuffle(list5);
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v382 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
						object obj9 = (nint)0 + (nint)1;
						_ = lastPrecalculatedRandomLevelIndex;
						ListExtensions.Shuffle(list5);
					}
				}
				else
				{
					ListExtensions.Shuffle(list5);
				}
				list3.AddRange(list5);
				precalculatedRandomLevelIndices.AddRange(list3);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ rax_v7 (System.Collections.Generic.List`1<System.Int32>)+18]");
				num = (int)(-1);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C4E9A0");
				lastPrecalculatedRandomLevelIndex = num7;
			}
			list = precalculatedRandomLevelIndices;
		}
	}

	private void PrecalculateNextRandomCycle()
	{
		//IL_00b4: Expected Obj, but got I
		//IL_010e: Expected Obj, but got I
		//IL_01d2: Expected Obj, but got I
		//IL_022c: Expected Obj, but got I
		//IL_03c4: Expected Obj, but got I
		//IL_0250: Expected Obj, but got I
		//IL_02b5: Expected Obj, but got I
		List<LevelId> list = RandomLevels__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
		if ((nint)0 == 0)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rax_v2 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
		List<int> list2 = new List<int>(0);
		List<LevelId> list3 = RandomLevels__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v88 @ rbx_v6 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
		List<int> list4 = new List<int>(0);
		List<LevelId> list5 = RandomLevels__BackingField;
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v13 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
			if ((nint)num3 >= (nint)0)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ rdx_v23+18]");
			if (num4 >= 0)
			{
				list4.AddWithResize(num);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj2 = (nint)0 + (nint)1;
			}
			list5 = RandomLevels__BackingField;
			num++;
			num2 = num;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+18]");
		if ((nint)0 > (nint)1 && lastPrecalculatedRandomLevelIndex >= 0)
		{
			bool flag = list4.Remove(lastPrecalculatedRandomLevelIndex);
			ListExtensions.Shuffle(list4);
			int item = list4.get_Item(0);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ rax_v8 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ rax_v8 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ rax_v8 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v72 @ rdx_v16+18]");
			if (num5 >= 0)
			{
				list2.AddWithResize(item);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ rax_v8 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj4 = (nint)0 + (nint)1;
			}
			list4.RemoveAt(0);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj5 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+18]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ r8_v16+18]");
			if (num6 >= 0)
			{
				list4.AddWithResize(lastPrecalculatedRandomLevelIndex);
				ListExtensions.Shuffle(list4);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v355 @ rax_v10 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj7 = (nint)0 + (nint)1;
				_ = lastPrecalculatedRandomLevelIndex;
				ListExtensions.Shuffle(list4);
			}
		}
		else
		{
			ListExtensions.Shuffle(list4);
		}
		list2.AddRange(list4);
		precalculatedRandomLevelIndices.AddRange(list2);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v242 @ rax_v8 (System.Collections.Generic.List`1<System.Int32>)+18]");
		int index = (int)(-1);
		int num7 = list2.get_Item(index);
		lastPrecalculatedRandomLevelIndex = num7;
	}

	private bool IsValidStartingLevelIndex(int index)
	{
		//IL_00d5: Expected I4, but got Obj
		//IL_0064: Expected Obj, but got I
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected I4, but got Unknown
		if (index < 0)
		{
			return false;
		}
		List<LevelId> list = StartingLevels__BackingField;
		if (StartingLevels__BackingField != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rax_v1 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
			object obj = (nint)index - (nint)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rax_v1 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
			int num = (int)((nint)index ^ (nint)0);
			int num2 = index ^ obj;
			int num3 = num & num2;
			bool flag = num3 < 0;
			bool flag2 = (nint)obj < 0;
			return flag2 != flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private bool IsValidRandomLevelIndex(int index)
	{
		//IL_00d5: Expected I4, but got Obj
		//IL_0064: Expected Obj, but got I
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected I4, but got Unknown
		if (index < 0)
		{
			return false;
		}
		List<LevelId> list = RandomLevels__BackingField;
		if (RandomLevels__BackingField != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rax_v1 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
			object obj = (nint)index - (nint)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v13 @ rax_v1 (System.Collections.Generic.List`1<GameScripts.Levels.LevelId>)+18]");
			int num = (int)((nint)index ^ (nint)0);
			int num2 = index ^ obj;
			int num3 = num & num2;
			bool flag = num3 < 0;
			bool flag2 = (nint)obj < 0;
			return flag2 != flag;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private void ResetRandomLevelsCache()
	{
		//IL_0037: Expected I4, but got I8
		List<int> list = precalculatedRandomLevelIndices;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		lastPrecalculatedRandomLevelIndex = -1;
	}

	public LevelsConfig()
	{
		//IL_004b: Expected I4, but got I8
		List<LevelId> list = new List<LevelId>();
		StartingLevels__BackingField = list;
		List<LevelId> list2 = new List<LevelId>();
		RandomLevels__BackingField = list2;
		List<int> list3 = new List<int>();
		precalculatedRandomLevelIndices = list3;
		lastPrecalculatedRandomLevelIndex = -1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1804DBFB0");
	}
}
