using System;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Services.AudioService;
using UnityEngine;

namespace GameScripts.UI.Popups;

public class PopupSounds : MonoBehaviour, IInjectable
{
	private UIPopup popup;

	private SoundId openSound;

	private SoundId closeSound;

	private IAudioService audioService;

	private bool isOpenHeard;

	private void Construct(IAudioService audioService)
	{
		this.audioService = audioService;
	}

	private void OnEnable()
	{
		//IL_016c: Expected Obj, but got I4
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_01b8: Expected Obj, but got I4
		//IL_01bd: Expected I, but got Obj
		//IL_00ff: Expected Obj, but got I4
		UIPopup uIPopup = popup;
		Action b = PlayOpen;
		bool flag = (object)popup == null;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_0123;
		}
		Delegate obj3 = uIPopup.OnOpened;
		NullReferenceException ex;
		while (true)
		{
			Delegate obj4 = Delegate.Combine(obj3, b);
			bool flag2 = (object)obj4 == null;
			Delegate obj5 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj4.GetType() != typeof(Action);
				obj5 = null;
				if (!flag3)
				{
					obj5 = obj4;
				}
				bool flag4 = (object)obj5 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj4;
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == uIPopup.OnOpened;
			Delegate obj6;
			if ((object)obj3 == uIPopup.OnOpened)
			{
				uIPopup.OnOpened = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = uIPopup.OnOpened;
			}
			object obj7 = popup + 96;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00c0;
		}
		goto IL_0224;
		IL_0123:
		ex = new NullReferenceException();
		goto IL_0224;
		IL_0224:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		Action value = PlayClose;
		bool flag6 = (object)popup == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (!flag6)
		{
			popup.OnClosed += value;
			return;
		}
		goto IL_0123;
	}

	private void OnDisable()
	{
		//IL_0177: Expected Obj, but got I4
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_01c3: Expected Obj, but got I4
		//IL_01c8: Expected I, but got Obj
		//IL_00ff: Expected Obj, but got I4
		UIPopup uIPopup = popup;
		Action value = PlayOpen;
		bool flag = (object)popup == null;
		object obj = this;
		object obj2 = 0;
		nint num = 0;
		if (flag)
		{
			goto IL_012e;
		}
		Delegate obj3 = uIPopup.OnOpened;
		NullReferenceException ex;
		while (true)
		{
			Delegate obj4 = Delegate.Remove(obj3, value);
			bool flag2 = (object)obj4 == null;
			Delegate obj5 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj4.GetType() != typeof(Action);
				obj5 = null;
				if (!flag3)
				{
					obj5 = obj4;
				}
				bool flag4 = (object)obj5 == null;
				obj = typeof(Action);
				obj2 = 0;
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj4;
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj3 == uIPopup.OnOpened;
			Delegate obj6;
			if ((object)obj3 == uIPopup.OnOpened)
			{
				uIPopup.OnOpened = (Action)obj5;
				obj6 = obj3;
			}
			else
			{
				obj6 = uIPopup.OnOpened;
			}
			object obj7 = popup + 96;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj3 = obj6;
				continue;
			}
			goto IL_00c0;
		}
		goto IL_022f;
		IL_012e:
		ex = new NullReferenceException();
		goto IL_022f;
		IL_022f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		Action value2 = PlayClose;
		bool flag6 = (object)popup == null;
		obj = this;
		obj2 = 0;
		num = 0;
		if (!flag6)
		{
			popup.OnClosed -= value2;
			isOpenHeard = false;
			return;
		}
		goto IL_012e;
	}

	private void PlayOpen()
	{
		isOpenHeard = true;
		Cpp2ILHelpers.NoteDecompilerIssue("Invalid instruction: 3 Invalid \"Jump target not found in method: 0x18061D9B0\"");
	}

	private void PlayClose()
	{
		if (isOpenHeard)
		{
			isOpenHeard = false;
			Play(closeSound);
		}
	}

	private void Play(SoundId sound)
	{
		if (sound != SoundId.None)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180015690");
		}
	}
}
