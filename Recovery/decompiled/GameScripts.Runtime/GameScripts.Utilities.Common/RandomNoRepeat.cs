using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

namespace GameScripts.Utilities.Common;

public class RandomNoRepeat
{
	private readonly List<int> randomNumbers;

	private readonly List<int> cachedNumbers;

	public int Count
	{
		get
		{
			//IL_0082: Expected I4, but got Obj
			List<int> list = randomNumbers;
			if (randomNumbers != null)
			{
				List<int> list2 = cachedNumbers;
				if (cachedNumbers != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v12 @ rax_v3 (System.Collections.Generic.List`1<System.Int32>)+18]");
					nint num = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v0 @ rdx_v1 (System.Collections.Generic.List`1<System.Int32>)+18]");
					return (int)(num + 0);
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (int)ex;
		}
	}

	public RandomNoRepeat(int itemsCount)
	{
		List<int> list = new List<int>();
		randomNumbers = list;
		List<int> list2 = new List<int>();
		cachedNumbers = list2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		Constructor(itemsCount);
	}

	public RandomNoRepeat(int[] numbers)
	{
		List<int> list = new List<int>();
		randomNumbers = list;
		List<int> list2 = new List<int>();
		cachedNumbers = list2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		ConstructorNumbers(numbers);
	}

	private void Constructor(int itemsCount)
	{
		//IL_020a: Expected Obj, but got I
		//IL_0068: Expected Obj, but got I
		//IL_00ae: Expected Obj, but got I
		//IL_0108: Expected Obj, but got I
		List<int> list = new List<int>(itemsCount);
		if (itemsCount <= 0)
		{
			return;
		}
		int num = 0;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ rdx_v4+18]");
			if (num2 >= 0)
			{
				list.AddWithResize(num);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj2 = (nint)0 + (nint)1;
			}
			num++;
		}
		while (num < itemsCount);
		int num3 = 0;
		do
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ rax_v2 (System.Collections.Generic.List`1<System.Int32>)+18]");
			int index = UnityEngine.Random.Range(0, 0);
			int item = list.get_Item(index);
			List<int> list2 = randomNumbers;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r9_v3 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r9_v3 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r9_v3 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v130 @ rdx_v9+18]");
			if (num4 >= 0)
			{
				list2.AddWithResize(item);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v75 @ r9_v3 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj4 = (nint)0 + (nint)1;
			}
			list.RemoveAt(index);
			num3++;
		}
		while (num3 < itemsCount);
	}

	private void ConstructorNumbers(int[] numbers)
	{
		//IL_010f: Expected Obj, but got I4
		//IL_0118: Expected Obj, but got I4
		//IL_0089: Expected Obj, but got I
		//IL_00e3: Expected Obj, but got I
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		List<int> list = new List<int>(numbers);
		object obj = 0;
		object obj2 = 0;
		while ((nint)obj2 < numbers.Length)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v39 @ rax_v2 (System.Collections.Generic.List`1<System.Int32>)+18]");
			int index = UnityEngine.Random.Range(0, 0);
			int item = list.get_Item(index);
			List<int> list2 = randomNumbers;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rcx_v8 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rcx_v8 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rcx_v8 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ r8_v6+18]");
			if (num >= 0)
			{
				list2.AddWithResize(item);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rcx_v8 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj4 = (nint)0 + (nint)1;
			}
			list.RemoveAt(index);
			obj++;
			obj2 = obj;
		}
	}

	public RandomNoRepeat(int[] loadedData, int fallbackItemsCount)
	{
		List<int> list = new List<int>();
		randomNumbers = list;
		List<int> list2 = new List<int>();
		cachedNumbers = list2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		if (loadedData == null)
		{
			Constructor(fallbackItemsCount);
		}
		else
		{
			LoadSaveData(loadedData);
		}
	}

	public RandomNoRepeat(int[] loadedData, int[] numbers)
	{
		List<int> list = new List<int>();
		randomNumbers = list;
		List<int> list2 = new List<int>();
		cachedNumbers = list2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		if (loadedData == null)
		{
			ConstructorNumbers(numbers);
		}
		else
		{
			LoadSaveData(loadedData);
		}
	}

	public int GetNext()
	{
		//IL_0183: Expected Obj, but got I
		//IL_01dd: Expected Obj, but got I
		//IL_00c7: Expected Obj, but got I
		//IL_03ac: Expected I4, but got Obj
		//IL_0121: Expected Obj, but got I
		//IL_023e: Expected Obj, but got I4
		//IL_02b1: Expected Obj, but got I
		//IL_030b: Expected Obj, but got I
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Expected Obj, but got Unknown
		List<int> list = randomNumbers;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rcx_v2 (System.Collections.Generic.List`1<System.Int32>)+18]");
		int index = (int)(-1);
		int num = list.get_Item(index);
		List<int> list2 = randomNumbers;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdx_v5 (System.Collections.Generic.List`1<System.Int32>)+18]");
		int index2 = (int)(-1);
		randomNumbers.RemoveAt(index2);
		List<int> list3 = randomNumbers;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
		if ((nint)0 != 0)
		{
			List<int> list4 = cachedNumbers;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rcx_v15 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rcx_v15 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rcx_v15 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r8_v18+18]");
			if (num2 >= 0)
			{
				list4.AddWithResize(num);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rcx_v15 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj2 = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rcx_v15 (System.Collections.Generic.List`1<System.Int32>)+18]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v70 @ r8_v18+18]");
				if (num3 >= 0)
				{
					goto IL_039e;
				}
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+1C]");
			_ = (nint)0 + (nint)1;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+10]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
			nint num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r8_v6+18]");
			if (num4 >= 0)
			{
				list3.AddWithResize(num);
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj4 = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rcx_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
				nint num5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ r8_v6+18]");
				if (num5 >= 0)
				{
					goto IL_039e;
				}
			}
			List<int> list5 = cachedNumbers;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rax_v11 (System.Collections.Generic.List`1<System.Int32>)+18]");
			bool flag = (nint)0 <= (nint)0;
			object obj5 = 0;
			if (!flag)
			{
				while (true)
				{
					List<int> list6 = cachedNumbers;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ rdx_v12 (System.Collections.Generic.List`1<System.Int32>)+18]");
					int index3 = UnityEngine.Random.Range(0, 0);
					int item = cachedNumbers.get_Item(index3);
					List<int> list7 = randomNumbers;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r9_v6 (System.Collections.Generic.List`1<System.Int32>)+1C]");
					_ = (nint)0 + (nint)1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r9_v6 (System.Collections.Generic.List`1<System.Int32>)+10]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r9_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
					nint num6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rdx_v15+18]");
					if (num6 >= 0)
					{
						list7.AddWithResize(item);
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r9_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
						object obj7 = (nint)0 + (nint)1;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r9_v6 (System.Collections.Generic.List`1<System.Int32>)+18]");
						nint num7 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rdx_v15+18]");
						if (num7 >= 0)
						{
							break;
						}
					}
					cachedNumbers.RemoveAt(index3);
					obj5++;
					object obj8 = obj5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rax_v11 (System.Collections.Generic.List`1<System.Int32>)+18]");
					if ((nint)obj8 < 0)
					{
						continue;
					}
					goto IL_038a;
				}
				goto IL_039e;
			}
		}
		goto IL_038a;
		IL_038a:
		return num;
		IL_039e:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
	}

	public int[] GetSaveData()
	{
		//IL_0044: Expected Obj, but got I
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_01a9: Expected Obj, but got I
		//IL_010b: Expected Obj, but got I4
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		//IL_0270: Expected Obj, but got I
		List<int> list = randomNumbers;
		if (randomNumbers != null)
		{
			List<int> list2 = cachedNumbers;
			if (cachedNumbers != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v27 @ rax_v2 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rdx_v2 (System.Collections.Generic.List`1<System.Int32>)+18]");
				object obj2 = 0 + obj;
				int[] array = new int[obj2];
				List<int> list3 = randomNumbers;
				if (randomNumbers != null)
				{
					object obj3 = array + 32;
					int num = 0;
					int num2 = 0;
					while (true)
					{
						List<int> list4 = randomNumbers;
						int num3 = num2;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rcx_v5 (System.Collections.Generic.List`1<System.Int32>)+18]");
						if ((nint)num3 < (nint)0)
						{
							if (randomNumbers == null)
							{
								break;
							}
							int num4 = randomNumbers.get_Item(num);
							if (array == null)
							{
								break;
							}
							obj3 = num4;
							num++;
							list3 = randomNumbers;
							obj3 += 4;
							if (randomNumbers == null)
							{
								break;
							}
							num2 = num;
							continue;
						}
						if (randomNumbers == null || array == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v9 (System.Collections.Generic.List`1<System.Int32>)+18]");
						object obj4 = 0;
						array[obj4] = 2147483647;
						List<int> list5 = cachedNumbers;
						bool flag = cachedNumbers == null;
						int num5 = 0;
						int num6 = 0;
						if (flag)
						{
							break;
						}
						bool flag2;
						do
						{
							int num7 = num6;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v334 @ rax_v13 (System.Collections.Generic.List`1<System.Int32>)+18]");
							if ((nint)num7 < (nint)0)
							{
								List<int> list6 = randomNumbers;
								if (randomNumbers == null || cachedNumbers == null)
								{
									break;
								}
								int num8 = cachedNumbers.get_Item(num5);
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v15 (System.Collections.Generic.List`1<System.Int32>)+18]");
								object obj5 = (nint)0 + (nint)num5;
								num5++;
								list5 = cachedNumbers;
								flag2 = cachedNumbers != null;
								num6 = num5;
								continue;
							}
							return array;
						}
						while (flag2);
						break;
					}
				}
			}
		}
		return (int[])(object)new NullReferenceException();
	}

	public void LoadSaveData(int[] data)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_006c: Expected Obj, but got I4
		//IL_0075: Expected Obj, but got I4
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0125: Expected Obj, but got I4
		//IL_00d0: Expected I4, but got Obj
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (data == null)
		{
			return;
		}
		List<int> list = randomNumbers;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rcx_v3 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		List<int> list2 = cachedNumbers;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ rcx_v5 (System.Collections.Generic.List`1<System.Int32>)+1C]");
		_ = (nint)0 + (nint)1;
		_ = 0;
		object obj = data + 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj2 < data.Length)
		{
			if ((nint)obj != 2147483647)
			{
				List<int> list3 = ((obj3 == null) ? randomNumbers : cachedNumbers);
				list3.Add((int)obj);
				obj2++;
				obj += 4;
			}
			else
			{
				obj2++;
				obj += 4;
				obj3 = 1;
			}
		}
	}
}
