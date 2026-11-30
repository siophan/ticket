using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Services;
using GameScripts.Services.AssetsProvider;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.Audio;

public class SoundVoicePool
{
	private readonly List<SoundVoice> voices;

	private readonly SoundVoice prefab;

	private readonly Transform container;

	private readonly int capacity;

	public bool HasFreeVoice
	{
		get
		{
			//IL_0024: Expected Obj, but got I4
			//IL_002d: Expected Obj, but got I4
			//IL_0198: Expected I4, but got Obj
			//IL_0123: Expected Obj, but got I4
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Expected I4, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Expected Obj, but got Unknown
			List<SoundVoice> list = voices;
			bool flag = voices == null;
			object obj = 0;
			object obj2 = 0;
			if (!flag)
			{
				object obj3 = default;
				while (true)
				{
					List<SoundVoice> list2 = voices;
					if ((nint)obj < list._size)
					{
						if (voices == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						if (obj3 == null)
						{
							break;
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v87 @ rax_v5+48]");
						if ((nint)0 != 0)
						{
							list = voices;
							obj2++;
							if (voices == null)
							{
								break;
							}
							obj = obj2;
							continue;
						}
						return true;
					}
					if (voices == null)
					{
						break;
					}
					object obj4 = list2._size - capacity;
					int num = list2._size ^ capacity;
					int num2 = list2._size ^ obj4;
					int num3 = num & num2;
					bool flag2 = num3 < 0;
					bool flag3 = (nint)obj4 < 0;
					return flag3 != flag2;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	public SoundVoicePool(SoundVoice prefab, Transform container, int capacity)
	{
		List<SoundVoice> list = new List<SoundVoice>();
		voices = list;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @1803F12B0");
		this.prefab = prefab;
		this.container = container;
		this.capacity = capacity;
	}

	public unsafe bool TryRent(int priority, out SoundVoice voice)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_03c7: Expected Obj, but got I4
		//IL_03d0: Expected Obj, but got I4
		//IL_03d9: Expected Obj, but got I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_044d: Expected I4, but got Obj
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected Obj, but got Unknown
		//IL_0143: Expected Obj, but got I4
		//IL_01de: Invalid comparison between F4 and I
		List<SoundVoice> list = voices;
		object obj = 0;
		object obj2 = 0;
		object obj3 = default;
		float num2 = default;
		object obj7 = default;
		int num4 = default;
		while (true)
		{
			List<SoundVoice> list2 = voices;
			if ((nint)obj < list._size)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				list = voices;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v208 @ rax_v37+48]");
				if ((nint)0 != 0)
				{
					obj2++;
					obj = obj2;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				ref SoundVoice reference = ref *(SoundVoice*)obj3;
			}
			else
			{
				if (list2._size >= capacity)
				{
					ref SoundVoice reference = ref *(SoundVoice*)null;
					List<SoundVoice> list3 = voices;
					object obj4 = 0;
					object obj5 = 0;
					object obj6 = 0;
					bool flag4;
					do
					{
						float num;
						if ((nint)obj5 < list3._size)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v24+50]");
							if ((nint)0 >= (nint)priority)
							{
								if (obj4 == null)
								{
									obj4 = 1;
								}
								bool flag = voice != null;
								num = num2;
								if (flag)
								{
									SoundVoice soundVoice = voice;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v24+50]");
									bool flag2 = (nint)0 > (nint)soundVoice.Priority__BackingField;
									num = num2;
									if (!flag2)
									{
										SoundVoice soundVoice2 = voice;
										Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v24+50]");
										if ((nint)0 == soundVoice2.Priority__BackingField)
										{
											num = soundVoice2.ReservedAtTime__BackingField;
											float num3 = soundVoice2.ReservedAtTime__BackingField;
											Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v212 @ rax_v24+54]");
											bool flag3 = !(num3 > 0f);
											num2 = soundVoice2.ReservedAtTime__BackingField;
											if (!flag3)
											{
												goto IL_0202;
											}
										}
										goto IL_0217;
									}
								}
								goto IL_0202;
							}
							goto IL_0217;
						}
						if (obj4 == null)
						{
						}
						return voice != null;
						IL_0217:
						list3 = voices;
						obj6++;
						flag4 = voices != null;
						obj5 = obj6;
						continue;
						IL_0202:
						reference = ref *(SoundVoice*)obj7;
						num2 = num;
						goto IL_0217;
					}
					while (flag4);
					throw new NullReferenceException();
				}
				SoundVoice soundVoice3 = AssetsProvider.Instantiate(prefab, container, InjectionMethod.None);
				List<System.__Canon> list4 = (List<System.__Canon>)(object)voices;
				int version = list4._version + 1;
				list4._version = version;
				System.__Canon[] items = list4._items;
				if (list4._size >= items.Length)
				{
					list4.AddWithResize((System.__Canon)(object)soundVoice3);
					ref SoundVoice reference = ref *(SoundVoice*)soundVoice3;
				}
				else
				{
					int size = list4._size + 1;
					list4._size = size;
					if (list4._size >= items.Length)
					{
						break;
					}
					items[num4] = (System.__Canon)(object)soundVoice3;
					ref SoundVoice reference = ref *(SoundVoice*)soundVoice3;
				}
			}
			return true;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (byte)(int)ex != 0;
	}

	public void SetVolumeScale(SoundId soundId, float volumeScale)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		List<SoundVoice> list = voices;
		object obj = 0;
		object obj2 = 0;
		SoundVoice soundVoice = default;
		while ((nint)obj < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v131 @ rax_v3+48]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v132 @ rax_v6+4C]");
				if ((nint)0 == (nint)soundId)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					soundVoice.SetVolumeScale(volumeScale);
				}
			}
			list = voices;
			obj2++;
			obj = obj2;
		}
	}

	public void Stop(SoundId soundId)
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		List<SoundVoice> list = voices;
		object obj = 0;
		object obj2 = 0;
		SoundVoice soundVoice = default;
		while ((nint)obj < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v149 @ rax_v5+48]");
			if ((nint)0 != 0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ rax_v8+4C]");
				if ((nint)0 == (nint)soundId)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					soundVoice.Release();
				}
			}
			list = voices;
			obj2++;
			obj = obj2;
		}
	}

	public void ReleaseAll()
	{
		//IL_0013: Expected Obj, but got I4
		//IL_001c: Expected Obj, but got I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		List<SoundVoice> list = voices;
		object obj = 0;
		object obj2 = 0;
		SoundVoice soundVoice = default;
		while ((nint)obj < list._size)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			soundVoice.StopPlayback();
			_ = 0;
			_ = 0;
			_ = 0;
			soundVoice.enabled = false;
			list = voices;
			obj2++;
			obj = obj2;
		}
	}

	private unsafe bool TryFindVoiceToTakeOver(int priority, out SoundVoice voice)
	{
		//IL_0266: Expected Obj, but got I4
		//IL_026f: Expected Obj, but got I4
		//IL_0278: Expected Obj, but got I4
		//IL_0239: Expected I4, but got Obj
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_00c1: Expected Obj, but got I4
		//IL_0175: Invalid comparison between F4 and I
		ref SoundVoice reference = ref *(SoundVoice*)null;
		List<SoundVoice> list = voices;
		bool flag = voices == null;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 0;
		if (!flag)
		{
			object obj4 = default;
			float num2 = default;
			while (true)
			{
				float num;
				if ((nint)obj3 < list._size)
				{
					if (voices == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					if (obj4 == null)
					{
						break;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v10+50]");
					if ((nint)0 >= (nint)priority)
					{
						if (obj2 == null)
						{
							obj2 = 1;
						}
						bool flag2 = voice != null;
						num = num2;
						if (flag2)
						{
							SoundVoice soundVoice = voice;
							if ((object)voice == null)
							{
								break;
							}
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v10+50]");
							bool flag3 = (nint)0 > (nint)soundVoice.Priority__BackingField;
							num = num2;
							if (!flag3)
							{
								SoundVoice soundVoice2 = voice;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v10+50]");
								if ((nint)0 == soundVoice2.Priority__BackingField)
								{
									num = soundVoice2.ReservedAtTime__BackingField;
									float num3 = soundVoice2.ReservedAtTime__BackingField;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v122 @ rax_v10+54]");
									bool flag4 = !(num3 > 0f);
									num2 = soundVoice2.ReservedAtTime__BackingField;
									if (!flag4)
									{
										goto IL_0199;
									}
								}
								goto IL_01ae;
							}
						}
						goto IL_0199;
					}
					goto IL_01ae;
				}
				if (obj2 == null)
				{
				}
				return voice != null;
				IL_0199:
				reference = ref *(SoundVoice*)obj4;
				num2 = num;
				goto IL_01ae;
				IL_01ae:
				list = voices;
				obj++;
				if (voices == null)
				{
					break;
				}
				obj3 = obj;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	private SoundVoice CreateVoice()
	{
		SoundVoice soundVoice = AssetsProvider.Instantiate(prefab, container, InjectionMethod.None);
		List<System.__Canon> list = (List<System.__Canon>)(object)voices;
		int version = list._version + 1;
		list._version = version;
		System.__Canon[] items = list._items;
		if (list._size >= items.Length)
		{
			list.AddWithResize((System.__Canon)(object)soundVoice);
			return soundVoice;
		}
		int size = list._size + 1;
		list._size = size;
		if (list._size < items.Length)
		{
			int num = default;
			items[num] = (System.__Canon)(object)soundVoice;
			return soundVoice;
		}
		return (SoundVoice)(object)new IndexOutOfRangeException();
	}
}
