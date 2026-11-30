using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Currency.Common;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;

namespace GameScripts.Currency.AdaptivePriceView;

public class AdaptivePriceView : MonoBehaviour, IInjectable
{
	private AdaptivePriceViewItem itemPrefab;

	private RectTransform content;

	private readonly List<AdaptivePriceViewItem> items;

	private IConfigsProvider configsProvider;

	private void Construct(IConfigsProvider configsProvider)
	{
		this.configsProvider = configsProvider;
	}

	public void Fill(Price price)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_0072: Expected Obj, but got I
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_00c7: Expected Obj, but got I
		//IL_00fa: Expected Obj, but got I
		//IL_016a: Expected I8, but got I
		//IL_018a: Expected Obj, but got I4
		//IL_012d: Expected Obj, but got I4
		Clear();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		ConfigsContainerDictionary<CurrencyConfig, CurrencyId> configsContainerDictionary = default;
		while (true)
		{
			List<GameScripts.Currency.Common.Currency> list = price.Currencies__BackingField;
			if ((nint)obj3 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v7+10]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ rdx_v7+10]");
			CurrencyConfig config = configsContainerDictionary.GetConfig(CurrencyId.Bills);
			if (config.VisibleInViews__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v7+10]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v86 @ rdx_v11+10]");
				CurrencyConfig config2 = configsContainerDictionary.GetConfig(CurrencyId.Bills);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ rax_v7+10]");
				object obj6 = 0;
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v11+18]");
				string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(0uL);
				SpawnItem(config2.Icon__BackingField, numberWithAbbreviation);
				object obj7 = 0;
			}
			obj2++;
			obj3 = obj2;
		}
	}

	public void FillNoIcon(Price price)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_0072: Expected Obj, but got I
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_00c7: Expected Obj, but got I
		//IL_0137: Expected I8, but got I
		//IL_015a: Expected Obj, but got I4
		//IL_00fa: Expected Obj, but got I4
		Clear();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		ConfigsContainerDictionary<CurrencyConfig, CurrencyId> configsContainerDictionary = default;
		while (true)
		{
			List<GameScripts.Currency.Common.Currency> list = price.Currencies__BackingField;
			if ((nint)obj3 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v7+10]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdx_v7+10]");
			CurrencyConfig config = configsContainerDictionary.GetConfig(CurrencyId.Bills);
			if (config.VisibleInViews__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v7+10]");
				object obj5 = 0;
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v10+18]");
				string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(0uL);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rax_v10+10]");
				SpawnItem(CurrencyId.Bills, numberWithAbbreviation);
				object obj6 = 0;
			}
			obj2++;
			obj3 = obj2;
		}
	}

	public void FillNoIcon(Price price, string prefix)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_0084: Expected Obj, but got I
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_00d9: Expected Obj, but got I
		//IL_0149: Expected I8, but got I
		//IL_0179: Expected I, but got Obj
		//IL_010c: Expected Obj, but got I4
		Clear();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		ConfigsContainerDictionary<CurrencyConfig, CurrencyId> configsContainerDictionary = default;
		while (true)
		{
			List<GameScripts.Currency.Common.Currency> list = price.Currencies__BackingField;
			if ((nint)obj3 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v7+10]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rdx_v7+10]");
			CurrencyConfig config = configsContainerDictionary.GetConfig(CurrencyId.Bills);
			if (config.VisibleInViews__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ rax_v7+10]");
				object obj5 = 0;
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rax_v10+18]");
				string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(0uL);
				string text = prefix + numberWithAbbreviation;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v92 @ rax_v10+10]");
				SpawnItem(CurrencyId.Bills, text);
				nint num = unchecked((nint)null);
			}
			obj2++;
			obj3 = obj2;
		}
	}

	public void Fill(Price price, string prefix)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_0084: Expected Obj, but got I
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_00d9: Expected Obj, but got I
		//IL_010c: Expected Obj, but got I
		//IL_017c: Expected I8, but got I
		//IL_01a9: Expected I, but got Obj
		//IL_013f: Expected Obj, but got I4
		Clear();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		ConfigsContainerDictionary<CurrencyConfig, CurrencyId> configsContainerDictionary = default;
		while (true)
		{
			List<GameScripts.Currency.Common.Currency> list = price.Currencies__BackingField;
			if ((nint)obj3 >= list._size)
			{
				break;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v7+10]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rdx_v7+10]");
			CurrencyConfig config = configsContainerDictionary.GetConfig(CurrencyId.Bills);
			if (config.VisibleInViews__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v7+10]");
				object obj5 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rdx_v11+10]");
				CurrencyConfig config2 = configsContainerDictionary.GetConfig(CurrencyId.Bills);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v7+10]");
				object obj6 = 0;
				if (obj == null)
				{
					obj = 1;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rax_v11+18]");
				string numberWithAbbreviation = TextExtensions.GetNumberWithAbbreviation(0uL);
				string text = prefix + numberWithAbbreviation;
				SpawnItem(config2.Icon__BackingField, text);
				nint num = unchecked((nint)null);
			}
			obj2++;
			obj3 = obj2;
		}
	}

	public void Fill((Sprite, string)[] items)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0022: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0046: Expected Obj, but got I
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		Clear();
		object obj = items + 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < items.Length)
		{
			object icon = obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v38 @ rsi_v3+8]");
			SpawnItem((Sprite)icon, (string)0);
			obj2++;
			obj += 16;
			obj3 = obj2;
		}
	}

	public void Fill(string[] texts)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0022: Expected Obj, but got I4
		//IL_002b: Expected Obj, but got I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		Clear();
		object obj = texts + 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < texts.Length)
		{
			AdaptivePriceViewItem adaptivePriceViewItem = InstantiateItem();
			adaptivePriceViewItem.SetData((string)obj);
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}

	public void Clear()
	{
		//IL_002b: Expected Obj, but got I4
		//IL_0181: Expected Obj, but got I4
		//IL_009b: Expected I, but got Obj
		//IL_00c0: Expected Obj, but got I4
		bool flag = (nint)content < 0;
		int childCount = content.childCount;
		int num = childCount - 1;
		object obj = 0;
		if (!flag)
		{
			object obj3;
			do
			{
				Transform child = content.GetChild(num);
				GameObject obj2 = child.gameObject;
				bool flag2 = (nint)obj < 0;
				if (obj == null)
				{
					nint num2 = (nint)typeof(UnityEngine.Object);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v216 @ rcx_v13 (Il2CppClass<UnityEngine.Object>)+DC]");
					flag2 = (nint)0 < (nint)0;
					obj = 1;
				}
				UnityEngine.Object.Destroy(obj2);
				num--;
				obj3 = !flag2;
			}
			while (obj3 != null);
		}
		List<AdaptivePriceViewItem> list = items;
		int version = list._version + 1;
		list._version = version;
		list._size = 0;
		if (list._size > 0)
		{
			Array.Clear(list._items, 0, list._size);
		}
	}

	public void SetTextColor(Color color)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_0064: Expected Obj, but got I
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		List<AdaptivePriceViewItem> list = items;
		object obj = 0;
		object obj2 = 0;
		while ((nint)obj < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v5+28]");
			object obj3 = 0;
			object obj4 = obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v152 @ r8_v5+2A0] (should have been resolved before IL gen)");
			list = items;
			obj2++;
			float r = color.r;
			obj = obj2;
		}
	}

	public void SetCurrentItemsText(string newText)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_0061: Expected I, but got Obj
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		List<AdaptivePriceViewItem> list = items;
		object obj = 0;
		object obj2 = 0;
		AdaptivePriceViewItem adaptivePriceViewItem = default;
		while ((nint)obj < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			adaptivePriceViewItem.Initialize();
			TMP_Text text = adaptivePriceViewItem.text;
			nint num = (nint)text;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v204 @ r8_v5 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
			if ((bool)adaptivePriceViewItem.fitToTextSize)
			{
				adaptivePriceViewItem.fitToTextSize.UpdateSize();
			}
			if ((bool)adaptivePriceViewItem.fitToChildrenSize)
			{
				adaptivePriceViewItem.fitToChildrenSize.UpdateSize();
			}
			list = items;
			obj2++;
			obj = obj2;
		}
	}

	private void SpawnItem(Sprite icon, string text)
	{
		//IL_0040: Expected I, but got Obj
		AdaptivePriceViewItem adaptivePriceViewItem = InstantiateItem();
		adaptivePriceViewItem.Initialize();
		adaptivePriceViewItem.icon.sprite = icon;
		TMP_Text text2 = adaptivePriceViewItem.text;
		nint num = (nint)text2;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v153 @ r8_v3 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)");
		if ((bool)adaptivePriceViewItem.fitToTextSize)
		{
			adaptivePriceViewItem.fitToTextSize.UpdateSize();
		}
		if ((bool)adaptivePriceViewItem.fitToChildrenSize)
		{
			adaptivePriceViewItem.fitToChildrenSize.UpdateSize();
		}
	}

	private void SpawnItem(CurrencyId currencyId, string text)
	{
		//IL_0066: Expected I4, but got Obj
		AdaptivePriceViewItem adaptivePriceViewItem = InstantiateItem();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [183929194]");
		if ((nint)0 == 0)
		{
			_ = 1;
		}
		int textSpriteIndex = CurrenciesConfig.GetTextSpriteIndex(currencyId);
		object obj = default;
		object arg = (int)obj;
		string data = $"<sprite={arg}>{text}";
		adaptivePriceViewItem.SetData(data);
	}

	private void SpawnItem(string text)
	{
		AdaptivePriceViewItem adaptivePriceViewItem = InstantiateItem();
		adaptivePriceViewItem.SetData(text);
	}

	private AdaptivePriceViewItem InstantiateItem()
	{
		AdaptivePriceViewItem adaptivePriceViewItem = UnityEngine.Object.Instantiate(itemPrefab, content);
		List<System.__Canon> list = (List<System.__Canon>)(object)items;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] array = list._items;
		if (list._size >= array.Length)
		{
			list.AddWithResize((System.__Canon)(object)adaptivePriceViewItem);
			return adaptivePriceViewItem;
		}
		int size = list._size + 1;
		list._size = size;
		if (list._size < array.Length)
		{
			int num = default;
			array[num] = (System.__Canon)(object)adaptivePriceViewItem;
			return adaptivePriceViewItem;
		}
		return (AdaptivePriceViewItem)(object)new IndexOutOfRangeException();
	}

	public AdaptivePriceView()
	{
		List<AdaptivePriceViewItem> list = new List<AdaptivePriceViewItem>();
		items = list;
		base._002Ector();
	}
}
