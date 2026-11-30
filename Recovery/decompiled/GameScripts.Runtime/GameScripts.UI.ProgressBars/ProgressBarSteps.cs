using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace GameScripts.UI.ProgressBars;

public class ProgressBarSteps : MonoBehaviour
{
	private HorizontalLayoutGroup content;

	private ProgressBarStepsElement progressBarElementPrefab;

	private readonly List<ProgressBarStepsElement> progressBarElements;

	public void CreateBars(int count)
	{
		//IL_02c2: Expected Obj, but got I4
		//IL_0121: Expected Obj, but got I4
		//IL_015d: Expected Obj, but got I4
		//IL_019f: Expected Obj, but got I4
		//IL_00a9: Expected Obj, but got I4
		GameObject gameObject = base.gameObject;
		if (count > 1)
		{
			gameObject.SetActive(value: true);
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
			List<ProgressBarStepsElement> list = progressBarElements;
			int version = list._version + 1;
			list._version = version;
			list._size = 0;
			bool flag = list._size <= 0;
			int num3 = 0;
			object obj3 = 0;
			if (!flag)
			{
				Array.Clear(list._items, 0, list._size);
				num3 = 0;
				obj3 = 0;
			}
			int num4 = default;
			do
			{
				Transform parent = content.transform;
				if (obj3 == null)
				{
					obj3 = 1;
				}
				ProgressBarStepsElement progressBarStepsElement = UnityEngine.Object.Instantiate(progressBarElementPrefab, parent);
				List<System.__Canon> list2 = (List<System.__Canon>)(object)progressBarElements;
				int version2 = list2._version + 1;
				list2._version = version2;
				System.__Canon[] items = list2._items;
				if (list2._size >= items.Length)
				{
					list2.AddWithResize((System.__Canon)(object)progressBarStepsElement);
				}
				else
				{
					int size = list2._size + 1;
					list2._size = size;
					items[num4] = (System.__Canon)(object)progressBarStepsElement;
				}
				num3++;
			}
			while (num3 < count);
		}
		else
		{
			gameObject.SetActive(value: false);
		}
	}

	public void RemoveBars()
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
		List<ProgressBarStepsElement> list = progressBarElements;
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
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		List<ProgressBarStepsElement> list = progressBarElements;
		object obj = 0;
		object obj2 = 0;
		ProgressBarStepsElement progressBarStepsElement = default;
		while ((nint)obj < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			if ((nint)obj2 > lastCompletedElementBarIndex)
			{
				progressBarStepsElement.SetNotCompleted();
			}
			else
			{
				progressBarStepsElement.SetCompleted();
			}
			list = progressBarElements;
			obj2++;
			obj = obj2;
		}
		int num = DOTween.Kill(this);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Transform target = transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, 1.05f, 0.15f);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		Transform target2 = transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t2 = ShortcutExtensions.DOScale(target2, 1f, 0.15f);
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t2);
	}

	private void PlayPopup()
	{
		int num = DOTween.Kill(this);
		Sequence sequence = DOTween.Sequence();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A1E0");
		Transform target = transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t = ShortcutExtensions.DOScale(target, 1.05f, 0.15f);
		Sequence s2 = default;
		Sequence s = TweenSettingsExtensions.Append(s2, t);
		Transform target2 = transform;
		TweenerCore<Vector3, Vector3, VectorOptions> t2 = ShortcutExtensions.DOScale(target2, 1f, 0.15f);
		Sequence sequence2 = TweenSettingsExtensions.Append(s, t2);
	}

	public ProgressBarSteps()
	{
		List<ProgressBarStepsElement> list = new List<ProgressBarStepsElement>();
		progressBarElements = list;
		base._002Ector();
	}
}
