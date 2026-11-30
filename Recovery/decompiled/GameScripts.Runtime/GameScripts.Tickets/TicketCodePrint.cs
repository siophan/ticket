using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using DG.Tweening;
using GameScripts.Core.Common;
using GameScripts.Owners;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Vaults;
using TMPro;
using UnityEngine;

namespace GameScripts.Tickets;

public class TicketCodePrint : MonoBehaviour, IInjectable
{
	private static readonly int BaseMapId;

	private MeshRenderer mask;

	private TMP_Text digits;

	private float revealPunch = 0.15f;

	private float revealPunchDuration = 0.45f;

	private readonly HashSet<object> printHiders;

	private IPlayerProgressService playerProgressService;

	private OwnersConfig ownersConfig;

	private MaterialPropertyBlock maskProperties;

	private Ticket ticket;

	private int fragmentIndex;

	private Sequence punch;

	private Renderer[] printRenderers;

	private bool IsVisible__BackingField;

	public bool IsVisible
	{
		get
		{
			return IsVisible__BackingField;
		}
		private set
		{
			IsVisible__BackingField = value;
		}
	}

	public bool IsPrintHidden
	{
		get
		{
			//IL_00c2: Expected I4, but got Obj
			HashSet<object> hashSet = printHiders;
			if (printHiders != null)
			{
				int num = hashSet._count ^ hashSet._count;
				int num2 = hashSet._count & num;
				bool flag = num2 < 0;
				bool flag2 = hashSet._count < 0;
				bool flag3 = hashSet._count == 0;
				bool flag4 = flag2 == flag;
				bool flag5 = !flag3;
				return flag5 & flag4;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	private Renderer[] PrintRenderers
	{
		get
		{
			Renderer[] result = printRenderers;
			if (printRenderers == null)
			{
				result = (printRenderers = GetComponentsInChildren<Renderer>(includeInactive: true));
			}
			return result;
		}
	}

	private Ticket Ticket
	{
		get
		{
			if ((bool)ticket)
			{
				return ticket;
			}
			return ticket = GetComponentInParent<Ticket>();
		}
	}

	private CodeFragmentData Fragment
	{
		get
		{
			//IL_000d: Expected I, but got Obj
			//IL_0045: Expected Obj, but got I
			//IL_004e: Expected Obj, but got I4
			//IL_00cb: Expected Obj, but got I
			//IL_0147: Expected Obj, but got I
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Expected Obj, but got Unknown
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected Obj, but got Unknown
			IPlayerProgressService playerProgressService = this.playerProgressService;
			if (this.playerProgressService != null)
			{
				nint num = (nint)playerProgressService;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.PlayerProgressService.IPlayerProgressService>)+126]");
				if ((nint)0 >= (nint)0)
				{
					goto IL_0085;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.PlayerProgressService.IPlayerProgressService>)+90]");
				object obj = 0;
				object obj2 = 0;
				while (true)
				{
					object obj3 = obj2 + obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r8_v7+v114 @ rax_v12*8]");
					if (0 == (nint)typeof(IPlayerProgressService))
					{
						break;
					}
					obj2++;
					object obj4 = obj2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ r10_v2 (Il2CppClass<GameScripts.Services.PlayerProgressService.IPlayerProgressService>)+126]");
					if ((nint)obj4 < 0)
					{
						continue;
					}
					goto IL_0085;
				}
				object obj5 = obj2 + obj2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v111 @ r8_v7+8+v172 @ rcx_v11*8]");
				object obj6 = (nint)0 + (nint)2;
				object obj7 = obj6 + 19;
				object obj8 = obj7 << 4;
				object obj9 = obj8 + num;
				goto IL_0094;
			}
			goto IL_0175;
			IL_0094:
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v169 @ rax_v4] (should have been resolved before IL gen)");
			object obj10 = default;
			if (obj10 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rax_v5+48]");
				object obj11 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rax_v5+48]");
				if ((nint)0 != 0)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v64 @ rax_v6+10]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
						CodeFragmentData result = default;
						return result;
					}
				}
			}
			goto IL_0175;
			IL_0175:
			return (CodeFragmentData)(object)new NullReferenceException();
			IL_0085:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
			goto IL_0094;
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, IConfigsProvider configsProvider)
	{
		//IL_0013: Expected I, but got Obj
		//IL_00ab: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I4
		//IL_00f3: Expected Obj, but got I
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		this.playerProgressService = playerProgressService;
		nint num = 0;
		nint num2 = (nint)configsProvider;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_008b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+v66 @ rax_v12*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ r10_v1 (Il2CppClass<GameScripts.Services.ConfigsProvider.IConfigsProvider>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_008b;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r8_v5+8+v122 @ rdx_v9*8]");
		nint num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v45 @ rbx_v2 (Il2CppMethodInfo)+50]");
		object obj6 = num3 + 0;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num2;
		goto IL_009a;
		IL_008b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_009a;
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ rax_v4+8]");
		OwnersConfig config = ((IConfigsProvider)0).GetConfig<OwnersConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v139 @ rax_v5 (GameScripts.Owners.OwnersConfig)+8] (should have been resolved before IL gen)");
		OwnersConfig ownersConfig = default;
		this.ownersConfig = ownersConfig;
	}

	private void Awake()
	{
		if (!IsVisible__BackingField)
		{
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	private void OnEnable()
	{
		Ticket ticket = Ticket;
		Action value = FindFragment;
		ticket.ScratchSurface__BackingField.OnRevealed += value;
	}

	private void OnDisable()
	{
		Ticket ticket = Ticket;
		Action value = FindFragment;
		ticket.ScratchSurface__BackingField.OnRevealed -= value;
	}

	private void OnDestroy()
	{
		if (punch != null)
		{
			TweenExtensions.Kill(punch);
		}
	}

	public void Show(int fragmentIndex)
	{
		//IL_0081: Expected I, but got Obj
		//IL_0096: Expected Obj, but got I
		//IL_00ae: Expected I4, but got Obj
		//IL_00e5: Expected I, but got Obj
		//IL_0102: Expected Obj, but got I
		//IL_0112: Expected Obj, but got I
		while (true)
		{
			this.fragmentIndex = fragmentIndex;
			IsVisible__BackingField = true;
			GameObject gameObject = base.gameObject;
			gameObject.SetActive(value: true);
			CodeFragmentData fragment = Fragment;
			OwnersConfig.OwnerConfig config = ownersConfig.GetConfig(fragment.Owner__BackingField);
			if (maskProperties == null)
			{
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				maskProperties = materialPropertyBlock;
			}
			((Renderer)mask).Internal_GetPropertyBlock(maskProperties);
			nint num = (nint)typeof(TicketCodePrint);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v58 @ rdx_v9 (Il2CppClass<GameScripts.Tickets.TicketCodePrint>)+98]");
			object obj = 0;
			maskProperties.SetTextureImpl((int)obj, (Texture)config.Mask__BackingField);
			((Renderer)mask).Internal_SetPropertyBlock(maskProperties);
			TMP_Text tMP_Text = digits;
			CodeFragmentData fragment2 = Fragment;
			nint num2 = (nint)tMP_Text;
			string text = fragment2.Digits__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+530]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v258 @ r8_v7 (Il2CppClass<TMPro.TMP_Text>)+538]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v178 @ r9_v3 (should have been resolved before IL gen)");
		}
	}

	public void HidePrint(object source)
	{
		//IL_0021: Expected Obj, but got I4
		//IL_002a: Expected Obj, but got I4
		//IL_00a0: Expected Obj, but got I
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		bool flag = printHiders.Add(source);
		object obj = 32;
		object obj2 = 0;
		while (true)
		{
			Renderer[] array = printRenderers;
			if (printRenderers == null)
			{
				array = (printRenderers = GetComponentsInChildren<Renderer>(includeInactive: true));
			}
			if ((nint)obj2 >= array.Length)
			{
				break;
			}
			Renderer[] array2 = printRenderers;
			if (printRenderers == null)
			{
				array2 = (printRenderers = GetComponentsInChildren<Renderer>(includeInactive: true));
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r14_v3+v77 @ rbx_v8 (UnityEngine.Renderer[])]");
			((Renderer)0).forceRenderingOff = true;
			obj2++;
			obj += 8;
		}
	}

	public void ShowPrint(object source)
	{
		//IL_006b: Expected Obj, but got I4
		//IL_0074: Expected Obj, but got I4
		//IL_00ea: Expected Obj, but got I
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		if (!((HashSet<System.__Canon>)(object)printHiders).Remove((System.__Canon)source))
		{
			return;
		}
		HashSet<object> hashSet = printHiders;
		if (hashSet._count > 0)
		{
			return;
		}
		object obj = 32;
		object obj2 = 0;
		while (true)
		{
			Renderer[] array = printRenderers;
			if (printRenderers == null)
			{
				array = (printRenderers = GetComponentsInChildren<Renderer>(includeInactive: true));
			}
			if ((nint)obj2 >= array.Length)
			{
				break;
			}
			Renderer[] array2 = printRenderers;
			if (printRenderers == null)
			{
				array2 = (printRenderers = GetComponentsInChildren<Renderer>(includeInactive: true));
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v51 @ r14_v5+v78 @ rbx_v9 (UnityEngine.Renderer[])]");
			((Renderer)0).forceRenderingOff = false;
			obj2++;
			obj += 8;
		}
	}

	private void PrintMask(Texture2D texture)
	{
		//IL_0042: Expected I, but got Obj
		//IL_0057: Expected Obj, but got I
		//IL_006a: Expected I4, but got Obj
		if (maskProperties == null)
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			maskProperties = materialPropertyBlock;
		}
		((Renderer)mask).Internal_GetPropertyBlock(maskProperties);
		nint num = (nint)typeof(TicketCodePrint);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v78 @ rdx_v5 (Il2CppClass<GameScripts.Tickets.TicketCodePrint>)+98]");
		object obj = 0;
		maskProperties.SetTextureImpl((int)obj, (Texture)texture);
		((Renderer)mask).Internal_SetPropertyBlock(maskProperties);
	}

	private void FindFragment()
	{
		CodeFragmentData fragment = Fragment;
		fragment.Find();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		PunchPrint();
	}

	private unsafe void PunchPrint()
	{
		//IL_007e: Expected VT, but got Ref
		//IL_00ee: Expected VT, but got Ref
		if (punch != null)
		{
			TweenExtensions.Kill(punch, complete: true);
		}
		Sequence s = DOTween.Sequence();
		Transform target = mask.transform;
		Transform transform = mask.transform;
		Vector3 localScale = transform.localScale;
		object obj = default;
		float elasticity = default;
		Tweener t = ShortcutExtensions.DOPunchScale(target, (Vector3)(&obj), revealPunchDuration, 1, elasticity);
		Sequence s2 = TweenSettingsExtensions.Join(s, t);
		Transform target2 = digits.transform;
		Transform transform2 = digits.transform;
		Vector3 localScale2 = transform2.localScale;
		Tweener t2 = ShortcutExtensions.DOPunchScale(target2, (Vector3)(&obj), revealPunchDuration, 1, elasticity);
		Sequence sequence = TweenSettingsExtensions.Join(s2, t2);
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Sequence sequence2 = default;
		punch = sequence2;
	}

	public TicketCodePrint()
	{
		HashSet<object> hashSet = (HashSet<object>)(object)new HashSet<System.__Canon>();
		printHiders = hashSet;
		base._002Ector();
	}

	static TicketCodePrint()
	{
		//IL_0021: Expected I, but got Obj
		//IL_0031: Expected Obj, but got I
		//IL_0039: Expected Obj, but got I4
		int num = Shader.PropertyToID("_BaseMap");
		nint num2 = (nint)typeof(TicketCodePrint);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ rcx_v3 (Il2CppClass<GameScripts.Tickets.TicketCodePrint>)+98]");
		object obj = 0;
		obj = num;
	}
}
