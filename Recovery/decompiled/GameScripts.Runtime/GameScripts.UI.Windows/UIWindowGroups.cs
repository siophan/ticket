using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace GameScripts.UI.Windows;

public class UIWindowGroups : UIWindow
{
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public CanvasGroup group;

		internal void _003CShowGroup_003Eb__0()
		{
			GameObject gameObject = group.gameObject;
			gameObject.SetActive(value: false);
		}
	}

	protected CanvasGroup[] groups;

	private Sequence sequence;

	protected void ShowGroup(int index, float time)
	{
		//IL_0050: Expected Obj, but got I4
		//IL_0059: Expected Obj, but got I4
		//IL_0062: Expected Obj, but got I4
		//IL_009a: Expected Obj, but got I
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected Obj, but got Unknown
		if (this.sequence != null)
		{
			TweenExtensions.Kill(this.sequence);
		}
		Sequence sequence = DOTween.Sequence();
		this.sequence = sequence;
		CanvasGroup[] array = groups;
		object obj = 32;
		object obj2 = 0;
		float duration = default;
		TweenerCore<float, float, FloatOptions> t = default;
		for (object obj3 = 0; (nint)obj3 < array.Length; array = groups, obj2++, obj += 8, obj3 = obj2)
		{
			_003C_003Ec__DisplayClass2_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass2_0();
			CanvasGroup[] array2 = groups;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v127 @ r12_v4+v147 @ rax_v14 (UnityEngine.CanvasGroup[])]");
			CS_0024_003C_003E8__locals11.group = (CanvasGroup)0;
			Sequence s;
			if (index != (nint)obj2)
			{
				GameObject gameObject = CS_0024_003C_003E8__locals11.group.gameObject;
				if (!gameObject.activeSelf)
				{
					continue;
				}
				CS_0024_003C_003E8__locals11.group.blocksRaycasts = false;
				CS_0024_003C_003E8__locals11.group.interactable = false;
				TweenerCore<float, float, FloatOptions> tweenerCore = DOTweenModuleUI.DOFade(CS_0024_003C_003E8__locals11.group, 0f, duration);
				TweenCallback tweenCallback = () =>
				{
					GameObject gameObject3 = CS_0024_003C_003E8__locals11.group.gameObject;
					gameObject3.SetActive(value: false);
				};
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A696A0");
				s = this.sequence;
			}
			else
			{
				GameObject gameObject2 = CS_0024_003C_003E8__locals11.group.gameObject;
				gameObject2.SetActive(value: true);
				CS_0024_003C_003E8__locals11.group.alpha = 0f;
				CS_0024_003C_003E8__locals11.group.blocksRaycasts = true;
				CS_0024_003C_003E8__locals11.group.interactable = true;
				t = DOTweenModuleUI.DOFade(CS_0024_003C_003E8__locals11.group, 1f, duration);
				s = this.sequence;
			}
			Sequence sequence2 = TweenSettingsExtensions.Join(s, t);
		}
	}

	protected void ShowGroup(int index)
	{
		//IL_004c: Expected Obj, but got I4
		//IL_0055: Expected Obj, but got I4
		//IL_005e: Expected Obj, but got I4
		//IL_00fe: Expected Obj, but got I
		//IL_010f: Expected Obj, but got I
		//IL_009f: Expected Obj, but got I
		//IL_0160: Expected Obj, but got I
		//IL_0175: Expected Obj, but got I
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_00cc: Expected Obj, but got I
		if (sequence != null)
		{
			TweenExtensions.Kill(sequence);
		}
		CanvasGroup[] array = groups;
		object obj = 32;
		object obj2 = 0;
		object obj3 = 0;
		while ((nint)obj3 < array.Length)
		{
			CanvasGroup[] array2 = groups;
			bool interactable;
			bool blocksRaycasts;
			if (index != (nint)obj2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v65 @ rbx_v5 (UnityEngine.CanvasGroup[])]");
				GameObject gameObject = ((Component)0).gameObject;
				gameObject.SetActive(value: false);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v65 @ rbx_v5 (UnityEngine.CanvasGroup[])]");
				((CanvasGroup)0).alpha = 0f;
				interactable = false;
				blocksRaycasts = false;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v65 @ rbx_v5 (UnityEngine.CanvasGroup[])]");
				((CanvasGroup)0).alpha = 1f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v65 @ rbx_v5 (UnityEngine.CanvasGroup[])]");
				GameObject gameObject2 = ((Component)0).gameObject;
				gameObject2.SetActive(value: true);
				interactable = true;
				blocksRaycasts = true;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v65 @ rbx_v5 (UnityEngine.CanvasGroup[])]");
			((CanvasGroup)0).blocksRaycasts = blocksRaycasts;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v68 @ r14_v4+v65 @ rbx_v5 (UnityEngine.CanvasGroup[])]");
			((CanvasGroup)0).interactable = interactable;
			array = groups;
			obj2++;
			obj += 8;
			obj3 = obj2;
		}
	}
}
