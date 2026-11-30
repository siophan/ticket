using System;
using Cpp2ILInjected;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameScripts.Owners;
using GameScripts.Players;
using UnityEngine;

namespace GameScripts.Endings.TheMasks;

public class OwnerMask : MonoBehaviour
{
	private GameObject model;

	private Collider aimCollider;

	private HandsClickTarget clickTarget;

	private Action<OwnerMask> m_OnPicked;

	public OwnerId Owner
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	public Sprite EyeHoles
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	}

	private HandsClickTarget ClickTarget
	{
		get
		{
			if ((bool)clickTarget)
			{
				return clickTarget;
			}
			return clickTarget = GetComponent<HandsClickTarget>();
		}
	}

	public event Action<OwnerMask> OnPicked
	{
		add
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPicked;
			Action<OwnerMask> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				Action<OwnerMask> onPicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onPicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<OwnerMask>);
					onPicked = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnPicked;
				Delegate obj3;
				if ((object)obj == this.m_OnPicked)
				{
					this.m_OnPicked = onPicked;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnPicked;
				}
				object obj4 = this + 72;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_003e: Expected I, but got Obj
			//IL_000d: Expected I, but got Obj
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected Obj, but got Unknown
			Delegate obj = this.m_OnPicked;
			Action<OwnerMask> action = default;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				Action<OwnerMask> onPicked;
				if ((object)obj2 == null)
				{
					nint num = (nint)value;
					onPicked = null;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EDF0");
					bool flag = action == null;
					nint num = (nint)typeof(Action<OwnerMask>);
					onPicked = action;
					if (flag)
					{
						break;
					}
				}
				bool flag2 = (object)obj == this.m_OnPicked;
				Delegate obj3;
				if ((object)obj == this.m_OnPicked)
				{
					this.m_OnPicked = onPicked;
					obj3 = obj;
				}
				else
				{
					obj3 = this.m_OnPicked;
				}
				object obj4 = this + 72;
				if (!flag2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj3;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void OnEnable()
	{
		HandsClickTarget handsClickTarget = ClickTarget;
		Action value = Pick;
		handsClickTarget.OnPressed += value;
	}

	private void OnDisable()
	{
		HandsClickTarget handsClickTarget = ClickTarget;
		Action value = Pick;
		handsClickTarget.OnPressed -= value;
	}

	public void Show()
	{
		GameObject gameObject = base.gameObject;
		gameObject.SetActive(value: true);
		model.SetActive(value: true);
		aimCollider.enabled = true;
	}

	public void EnablePicking()
	{
		HandsClickTarget handsClickTarget = ClickTarget;
		handsClickTarget.EnableClicking();
	}

	public void DisablePicking()
	{
		HandsClickTarget handsClickTarget = ClickTarget;
		handsClickTarget.DisableClicking();
	}

	public unsafe void RiseToFace(Vector3 eyePosition, Quaternion eyeRotation, float faceDistance, float duration, Ease ease)
	{
		//IL_006a: Expected VT, but got Ref
		//IL_006a: Expected VT, but got Ref
		//IL_0084: Expected VT, but got Ref
		//IL_00d0: Expected VT, but got Ref
		aimCollider.enabled = false;
		Transform target = transform;
		int num = ShortcutExtensions.DOKill(target);
		Transform target2 = transform;
		float num2 = default;
		object obj = default;
		Vector3 vector = (Quaternion)(&num2) * (Vector3)(&obj);
		float duration2 = default;
		TweenerCore<Vector3, Vector3, VectorOptions> tweenerCore = ShortcutExtensions.DOMove(target2, (Vector3)(&obj), duration2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
		Transform target3 = transform;
		TweenerCore<Quaternion, Quaternion, NoOptions> tweenerCore2 = ShortcutExtensions.DORotateQuaternion(target3, (Quaternion)(&num2), duration2);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A69F10");
		GameObject gameObject2 = base.gameObject;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180A6A340");
	}

	public void HideModel()
	{
		model.SetActive(value: false);
	}

	private void Pick()
	{
		//IL_0039: Expected Obj, but got I
		//IL_0049: Expected Obj, but got I
		//IL_0059: Expected Obj, but got I
		Action<OwnerMask> onPicked = this.m_OnPicked;
		if (this.m_OnPicked != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.Endings.TheMasks.OwnerMask>)+18]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.Endings.TheMasks.OwnerMask>)+28]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ rcx_v1 (System.Action`1<GameScripts.Endings.TheMasks.OwnerMask>)+40]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v13 @ rax_v1 (should have been resolved before IL gen)");
		}
	}
}
