using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.ProgressBars;

public class ProgressBarLevels : MonoBehaviour
{
	private HorizontalLayoutGroup content;

	private RectTransform bg;

	private ProgressBarStepsNumber itemPrefab;

	private readonly List<ProgressBarStepsNumber> items;

	private Vector3 initialScale;

	public void CreateBars(int count, int firstsNumber)
	{
		//IL_0361: Expected Obj, but got I4
		//IL_0161: Expected Obj, but got I4
		//IL_00a8: Expected Obj, but got I4
		//IL_01d9: Expected I, but got Obj
		//IL_01ac: Expected Obj, but got I4
		int num = 0;
		object obj = 0;
		int num2 = 0;
		Component component = content;
		while (true)
		{
			Transform transform = component.transform;
			int childCount = transform.childCount;
			if (num2 >= childCount)
			{
				break;
			}
			Transform transform2 = content.transform;
			Transform child = transform2.GetChild(num);
			GameObject obj2 = child.gameObject;
			if (obj == null)
			{
				obj = 1;
			}
			UnityEngine.Object.Destroy(obj2);
			component = content;
			num++;
			num2 = num;
		}
		List<ProgressBarStepsNumber> list = items;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
		bool flag = count <= 0;
		int num3 = 0;
		object obj3 = 0;
		if (!flag)
		{
			int num4 = default;
			int num6 = default;
			do
			{
				Transform parent = content.transform;
				if (obj3 == null)
				{
					obj3 = 1;
				}
				ProgressBarStepsNumber progressBarStepsNumber = UnityEngine.Object.Instantiate(itemPrefab, parent);
				TextMeshProUGUI text = progressBarStepsNumber.text;
				string text2 = num4.ToString();
				nint num5 = (nint)text;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v644 @ r8_v7 (Il2CppClass<TMPro.TextMeshProUGUI>)+530] (should have been resolved before IL gen)");
				List<System.__Canon> list2 = (List<System.__Canon>)(object)items;
				int version2 = list2._version + 1;
				list2._version = version2;
				System.__Canon[] array = list2._items;
				if (list2._size >= array.Length)
				{
					list2.AddWithResize((System.__Canon)(object)progressBarStepsNumber);
				}
				else
				{
					int size = list2._size + 1;
					list2._size = size;
					array[num6] = (System.__Canon)(object)progressBarStepsNumber;
				}
				num3++;
			}
			while (num3 < count);
		}
		Vector2 sizeDelta = bg.sizeDelta;
		float width = itemPrefab.Width;
		float width2 = itemPrefab.Width;
		Vector2 sizeDelta2 = default;
		bg.sizeDelta = sizeDelta2;
	}

	public void ClearBars()
	{
		//IL_0150: Expected Obj, but got I4
		//IL_00a8: Expected Obj, but got I4
		int num = 0;
		object obj = 0;
		int num2 = 0;
		Component component = content;
		while (true)
		{
			Transform transform = component.transform;
			int childCount = transform.childCount;
			if (num2 >= childCount)
			{
				break;
			}
			Transform transform2 = content.transform;
			Transform child = transform2.GetChild(num);
			GameObject obj2 = child.gameObject;
			if (obj == null)
			{
				obj = 1;
			}
			UnityEngine.Object.Destroy(obj2);
			component = content;
			num++;
			num2 = num;
		}
		List<ProgressBarStepsNumber> list = items;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
	}

	public void UpdateBarElements(int lastCompletedElementBarIndex)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_00c7: Expected Obj, but got I4
		//IL_00e7: Expected Obj, but got I
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		List<ProgressBarStepsNumber> list = items;
		object obj = 0;
		object obj2 = 0;
		ProgressBarStepsNumber progressBarStepsNumber = default;
		while ((nint)obj < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if ((nint)obj2 > lastCompletedElementBarIndex)
			{
				progressBarStepsNumber.SetNotCompleted();
			}
			else
			{
				progressBarStepsNumber.SetCompleted();
			}
			list = items;
			obj2++;
			obj = obj2;
		}
		object obj3 = lastCompletedElementBarIndex + 1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v151 @ rax_v5+38]");
		GameObject gameObject = ((Component)0).gameObject;
		gameObject.SetActive(value: true);
	}

	private void UpdateBg()
	{
		Vector2 sizeDelta = bg.sizeDelta;
		float width = itemPrefab.Width;
		float width2 = itemPrefab.Width;
		Vector2 sizeDelta2 = default;
		bg.sizeDelta = sizeDelta2;
	}

	public ProgressBarLevels()
	{
		List<ProgressBarStepsNumber> list = new List<ProgressBarStepsNumber>();
		items = list;
		base._002Ector();
	}
}
