using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.Services;
using GameScripts.Currency.Common;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.UIService;
using UnityEngine;

namespace GameScripts.Services.FlyingItemsFactory;

public class FlyingItemsFactory : IFlyingItemsFactory, IService, IInjectable
{
	private IUIService uiFactory;

	private IConfigsProvider configsProvider;

	private readonly List<FlyingItem> flyingItems;

	private unsafe void Construct(IUIService uiFactory, IConfigsProvider configsProvider)
	{
		this.configsProvider = configsProvider;
		this.uiFactory = uiFactory;
		Action<FlyingItem> action = FlyingItemOnDestroyedGlobal;
		action._002Ector((object)this, (IntPtr)(nint)__ldftn(FlyingItemsFactory.FlyingItemOnDestroyedGlobal));
		FlyingItem.OnDestroyedGlobal -= action;
		Action<FlyingItem> value = FlyingItemOnDestroyedGlobal;
		FlyingItem.OnDestroyedGlobal += value;
	}

	~FlyingItemsFactory()
	{
		object obj = default;
		Action<FlyingItem> value = ((FlyingItemsFactory)obj).FlyingItemOnDestroyedGlobal;
		FlyingItem.OnDestroyedGlobal -= value;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}

	private void FlyingItemOnDestroyedGlobal(FlyingItem flyingItem)
	{
		bool flag = ((List<System.__Canon>)(object)flyingItems).Remove((System.__Canon)(object)flyingItem);
	}

	private FlyingItem SpawnFlyingItem(FlyingItemId id)
	{
		//IL_00b6: Expected I, but got Obj
		//IL_00ee: Expected Obj, but got I
		//IL_0159: Expected Obj, but got I
		//IL_01f6: Expected Obj, but got I
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		ConfigsContainerDictionary<FlyingItemsConfig.FlyingItemConfig, FlyingItemId> configsContainerDictionary = default;
		FlyingItemsConfig.FlyingItemConfig config = configsContainerDictionary.GetConfig(id);
		FlyingItem flyingItem = config.Prefab__BackingField;
		bool flag = (object)config.Prefab__BackingField == null;
		Transform parent = null;
		if (!flag)
		{
			bool flag2 = (object)flyingItem.GetType() != typeof(FlyingItemUI);
			FlyingItem flyingItem2 = null;
			if (!flag2)
			{
				flyingItem2 = config.Prefab__BackingField;
			}
			bool flag3 = (object)flyingItem2 == null;
			parent = null;
			if (!flag3)
			{
				IUIService iUIService = uiFactory;
				nint num = (nint)iUIService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v4 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_012a;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v4 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+90]");
				object obj = 0;
				Transform transform = null;
				while (true)
				{
					object obj2 = (object)transform + (object)transform;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ r8_v13+v320 @ rax_v23*8]");
					if (0 == (nint)typeof(IUIService))
					{
						break;
					}
					transform = (Transform)(transform + 1);
					Transform transform2 = transform;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ r10_v4 (Il2CppClass<GameScripts.Services.UIService.IUIService>)+126]");
					if ((nint)transform2 < 0)
					{
						continue;
					}
					goto IL_012a;
				}
				object obj3 = (object)transform + (object)transform;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ r8_v13+8+v377 @ rcx_v19*8]");
				object obj4 = (nint)0 + (nint)6;
				object obj5 = obj4 + 19;
				object obj6 = obj5 << 4;
				object obj7 = obj6 + num;
				goto IL_0139;
			}
		}
		goto IL_0280;
		IL_0139:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v374 @ rax_v16] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rax_v17+20]");
		Transform transform3 = ((Component)0).transform;
		parent = transform3;
		goto IL_0280;
		IL_012a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_0139;
		IL_0280:
		FlyingItem flyingItem3 = GameScripts.Services.AssetsProvider.AssetsProvider.Instantiate(config.Prefab__BackingField, parent);
		List<System.__Canon> list = (List<System.__Canon>)(object)flyingItems;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] items = list._items;
		if (list._size >= items.Length)
		{
			list.AddWithResize((System.__Canon)(object)flyingItem3);
			return flyingItem3;
		}
		int size = list._size + 1;
		list._size = size;
		if (list._size < items.Length)
		{
			int num2 = default;
			items[num2] = (System.__Canon)(object)flyingItem3;
			return flyingItem3;
		}
		return (FlyingItem)(object)new IndexOutOfRangeException();
	}

	public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position)
	{
		//IL_00a7: Expected I, but got Obj
		List<FlyingItem> list = flyingItems;
		if (flyingItems != null && configsProvider != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
			object obj = default;
			if (obj != null)
			{
				int size = list._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rax_v5+20]");
				FlyingItem flyingItem;
				if ((nint)size <= (nint)0)
				{
					flyingItem = SpawnFlyingItem(id);
					if ((object)flyingItem == null)
					{
						goto IL_00c0;
					}
					nint num = (nint)flyingItem;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v173 @ r8_v4 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+170] (should have been resolved before IL gen)");
				}
				else
				{
					flyingItem = null;
				}
				return flyingItem;
			}
		}
		goto IL_00c0;
		IL_00c0:
		return (FlyingItem)(object)new NullReferenceException();
	}

	public FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, Price price)
	{
		//IL_00a7: Expected I, but got Obj
		List<FlyingItem> list = flyingItems;
		if (flyingItems != null && configsProvider != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
			object obj = default;
			if (obj != null)
			{
				int size = list._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v5+20]");
				FlyingItem flyingItem;
				if ((nint)size <= (nint)0)
				{
					flyingItem = SpawnFlyingItem(id);
					if ((object)flyingItem == null)
					{
						goto IL_00c0;
					}
					nint num = (nint)flyingItem;
					Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v182 @ r9_v2 (Il2CppClass<GameScripts.Services.FlyingItemsFactory.FlyingItem>)+190] (should have been resolved before IL gen)");
				}
				else
				{
					flyingItem = null;
				}
				return flyingItem;
			}
		}
		goto IL_00c0;
		IL_00c0:
		return (FlyingItem)(object)new NullReferenceException();
	}

	public unsafe FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text)
	{
		//IL_00b0: Expected VT, but got Ref
		List<FlyingItem> list = flyingItems;
		if (flyingItems != null && configsProvider != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
			object obj = default;
			if (obj != null)
			{
				int size = list._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v5+20]");
				FlyingItem flyingItem;
				if ((nint)size <= (nint)0)
				{
					flyingItem = SpawnFlyingItem(id);
					if ((object)flyingItem == null)
					{
						goto IL_00bf;
					}
					object obj2 = default;
					flyingItem.Play((Vector3)(&obj2), text);
				}
				else
				{
					flyingItem = null;
				}
				return flyingItem;
			}
		}
		goto IL_00bf;
		IL_00bf:
		return (FlyingItem)(object)new NullReferenceException();
	}

	public unsafe FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text, Color color)
	{
		//IL_00b4: Expected VT, but got Ref
		//IL_00b4: Expected VT, but got Ref
		List<FlyingItem> list = flyingItems;
		if (flyingItems != null && configsProvider != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
			object obj = default;
			if (obj != null)
			{
				int size = list._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v5+20]");
				FlyingItem flyingItem;
				if ((nint)size <= (nint)0)
				{
					flyingItem = SpawnFlyingItem(id);
					if ((object)flyingItem == null)
					{
						goto IL_00c3;
					}
					object obj2 = default;
					object obj3 = default;
					flyingItem.Play((Vector3)(&obj2), text, (Color)(&obj3));
				}
				else
				{
					flyingItem = null;
				}
				return flyingItem;
			}
		}
		goto IL_00c3;
		IL_00c3:
		return (FlyingItem)(object)new NullReferenceException();
	}

	public unsafe FlyingItem SpawnFlyingItem(FlyingItemId id, Vector3 position, string text, Color color, float duration)
	{
		//IL_00b8: Expected VT, but got Ref
		//IL_00b8: Expected VT, but got Ref
		List<FlyingItem> list = flyingItems;
		if (flyingItems != null && configsProvider != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
			object obj = default;
			if (obj != null)
			{
				int size = list._size;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ rax_v5+20]");
				FlyingItem flyingItem;
				if ((nint)size <= (nint)0)
				{
					flyingItem = SpawnFlyingItem(id);
					if ((object)flyingItem == null)
					{
						goto IL_00c7;
					}
					object obj2 = default;
					object obj3 = default;
					float duration2 = default;
					flyingItem.Play((Vector3)(&obj2), text, (Color)(&obj3), duration2);
				}
				else
				{
					flyingItem = null;
				}
				return flyingItem;
			}
		}
		goto IL_00c7;
		IL_00c7:
		return (FlyingItem)(object)new NullReferenceException();
	}

	public FlyingItemsFactory()
	{
		List<FlyingItem> list = new List<FlyingItem>();
		flyingItems = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
	}
}
