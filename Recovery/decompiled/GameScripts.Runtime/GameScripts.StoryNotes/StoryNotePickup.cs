using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Core.Common;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Utilities.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace GameScripts.StoryNotes;

public class StoryNotePickup : MonoBehaviour, IInjectable
{
	private bool isExtraNote;

	private int noteIndex = 15;

	private TMP_Text writing;

	private Collider aimCollider;

	private float takeDuration = 0.2f;

	private IPlayerProgressService playerProgressService;

	private ICameraService cameraService;

	private StoryNotesConfig config;

	private bool isDemo;

	private Vector3 lyingScale;

	private StoryNotesData Notes
	{
		get
		{
			//IL_0039: Expected Obj, but got I
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ rax_v4+50]");
					return (StoryNotesData)0;
				}
			}
			return (StoryNotesData)(object)new NullReferenceException();
		}
	}

	private StoryNoteConfig Note
	{
		get
		{
			StoryNotesConfig storyNotesConfig = config;
			if ((object)config != null)
			{
				List<StoryNoteConfig> list = ((!isExtraNote) ? storyNotesConfig.Notes__BackingField : storyNotesConfig.ExtraNotes__BackingField);
				if (list != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
					StoryNoteConfig result = default;
					return result;
				}
			}
			return (StoryNoteConfig)(object)new NullReferenceException();
		}
	}

	public bool IsTaken
	{
		get
		{
			//IL_01bc: Expected I4, but got Obj
			//IL_00e1: Expected Obj, but got I
			//IL_005b: Expected Obj, but got I
			//IL_011d: Expected Obj, but got I
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Expected Obj, but got Unknown
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Expected I4, but got Unknown
			//IL_009c: Expected Obj, but got I
			if (isExtraNote)
			{
				if (playerProgressService != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
					object obj = default;
					if (obj != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v10+50]");
						object obj2 = 0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rax_v10+50]");
						if ((nint)0 != 0)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ rdi_v3+18]");
							if ((nint)0 != 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ rdi_v3+18]");
								return ((List<int>)0).Contains(noteIndex);
							}
						}
					}
				}
			}
			else if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj3 = default;
				if (obj3 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v4+50]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ rax_v4+50]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rcx_v4+10]");
						object obj5 = -noteIndex;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rcx_v4+10]");
						int num = (int)((nint)0 ^ (nint)noteIndex);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v89 @ rcx_v4+10]");
						object obj6 = 0 ^ obj5;
						int num2 = num & obj6;
						bool flag = num2 < 0;
						bool flag2 = (nint)obj5 < 0;
						bool flag3 = obj5 == null;
						bool flag4 = flag2 == flag;
						bool flag5 = !flag3;
						return flag5 & flag4;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider, ICameraService cameraService)
	{
		this.playerProgressService = playerProgressService;
		this.cameraService = cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		StoryNotesConfig storyNotesConfig = default;
		config = storyNotesConfig;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002880");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180403D80");
		bool flag = default;
		isDemo = flag;
	}

	private void Awake()
	{
		//IL_002b: Expected VT, but got F4
		Transform transform = base.transform;
		Vector3 localScale = transform.localScale;
		lyingScale = (Vector3)localScale.x;
		_ = localScale.z;
	}

	private void Start()
	{
		//IL_0077: Expected Obj, but got I
		//IL_0093: Expected Obj, but got I
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected I4, but got Unknown
		//IL_0029: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		bool flag;
		if (isExtraNote)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rax_v21+50]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rbx_v6+18]");
			flag = ((List<int>)0).Contains(noteIndex);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ rax_v15+50]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rcx_v18+10]");
			object obj3 = -noteIndex;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rcx_v18+10]");
			int num = (int)((nint)0 ^ (nint)noteIndex);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ rcx_v18+10]");
			object obj4 = 0 ^ obj3;
			int num2 = num & obj4;
			bool flag2 = num2 < 0;
			bool flag3 = (nint)obj3 < 0;
			bool flag4 = obj3 == null;
			bool flag5 = flag3 == flag2;
			bool flag6 = !flag4;
			flag = flag6 & flag5;
		}
		if (!flag)
		{
			if (isDemo != flag)
			{
				StoryNotesConfig storyNotesConfig = config;
				if (isExtraNote != flag)
				{
					List<StoryNoteConfig> list = storyNotesConfig.ExtraNotes__BackingField;
				}
				else
				{
					List<StoryNoteConfig> list = storyNotesConfig.Notes__BackingField;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ rax_v11+28]");
				if ((nint)0 == 0)
				{
					goto IL_01f2;
				}
			}
			ShowWriting();
			Action<Locale> value = ShowWritingInLanguage;
			LocalizationSettings.SelectedLocaleChanged += value;
			return;
		}
		goto IL_01f2;
		IL_01f2:
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		Action<Locale> value = ShowWritingInLanguage;
		LocalizationSettings.SelectedLocaleChanged -= value;
	}

	private void ShowWriting()
	{
		//IL_0077: Expected Obj, but got I
		//IL_008c: Expected Obj, but got I
		//IL_009d: Expected I, but got Obj
		//IL_00ad: Expected Obj, but got I
		//IL_00bd: Expected Obj, but got I
		while (true)
		{
			StoryNotesConfig storyNotesConfig = config;
			TMP_Text tMP_Text = writing;
			if (isExtraNote)
			{
				List<StoryNoteConfig> list = storyNotesConfig.ExtraNotes__BackingField;
			}
			else
			{
				List<StoryNoteConfig> list = storyNotesConfig.Notes__BackingField;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
			nint num = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v173 @ rdx_v3 (Il2CppClass<System.EmptyArray`1<System.Object>>)+98]");
			object arguments = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rax_v4+18]");
			string localizedStringOrEmpty = LocalizedStringExtensions.GetLocalizedStringOrEmpty((LocalizedString)0, (object[])arguments);
			nint num2 = (nint)tMP_Text;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ r8_v4 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v119 @ r9_v1 (should have been resolved before IL gen)");
		}
	}

	private void ShowWritingInLanguage(Locale language)
	{
		ShowWriting();
	}

	public void Take()
	{
		//IL_0048: Expected I, but got Obj
		//IL_00df: Expected Obj, but got I
		//IL_0080: Expected Obj, but got I
		//IL_0089: Expected Obj, but got I4
		//IL_01a4: Expected Obj, but got I
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected Obj, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected Obj, but got Unknown
		//IL_01f6: Expected Obj, but got I
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_012f: Expected Obj, but got I
		//IL_0217: Expected Obj, but got I
		//IL_0239: Expected Obj, but got I
		//IL_016a: Expected Obj, but got I
		//IL_0267: Expected Obj, but got I
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Expected Obj, but got Unknown
		//IL_027c: Expected Obj, but got I
		//IL_02dd: Expected Obj, but got I
		//IL_02b8: Expected Obj, but got I
		aimCollider.enabled = false;
		ICameraService cameraService = this.cameraService;
		Transform transform = base.transform;
		Vector3 position = transform.position;
		nint num = (nint)cameraService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r10_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00c0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r10_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ r9_v9+v342 @ rax_v42*8]");
			if (0 == (nint)typeof(ICameraService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ r10_v3 (Il2CppClass<GameScripts.Services.CameraService.ICameraService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00c0;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ r9_v9+8+v399 @ rcx_v38*8]");
		object obj6 = (nint)0 + (nint)10;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00cf;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00cf;
		IL_00cf:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ rax_v9+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v396 @ rax_v9] (should have been resolved before IL gen)");
		if (!isExtraNote)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v94 @ rax_v33+50]");
			object obj11 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdx_v23+10]");
			if ((nint)0 <= (nint)noteIndex)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v79 @ rdx_v23+10]");
				object obj12 = 0;
				object obj13 = default;
				obj12 = obj13;
				do
				{
					obj12++;
				}
				while ((nint)obj12 <= noteIndex);
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ rax_v24+50]");
			object obj14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rbx_v8+18]");
			if (!((List<int>)0).Contains(noteIndex))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ rbx_v8+18]");
				object obj15 = 0;
				nint num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rcx_v26+1C]");
				_ = (nint)0 + (nint)1;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rcx_v26+10]");
				obj10 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rcx_v26+18]");
				object obj16 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rcx_v26+18]");
				nint num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ r9_v5+18]");
				if (num3 >= 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v82 @ rdx_v20 (Il2CppMethodInfo)+38]");
					object obj17 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180C6C2A0");
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v106 @ rcx_v26+18]");
					object obj18 = (nint)0 + (nint)1;
					_ = noteIndex;
				}
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		Transform target = base.transform;
		int num4 = ShortcutExtensions.DOKill(target);
		Transform target2 = base.transform;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOScale(target2, 0f, takeDuration);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		TweenCallback tweenCallback = () =>
		{
			GameObject gameObject2 = base.gameObject;
			gameObject2.SetActive(value: false);
		};
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
	}

	private void _003CTake_003Eb__22_0()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: false);
	}
}
