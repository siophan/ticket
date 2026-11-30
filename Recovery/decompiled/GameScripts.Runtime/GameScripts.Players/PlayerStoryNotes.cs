using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using GameScripts.Core.Common;
using GameScripts.Core.States;
using GameScripts.Services.AudioService;
using GameScripts.Services.CameraService;
using GameScripts.Services.ConfigsProvider;
using GameScripts.Services.InputService;
using GameScripts.Services.PlayerProgressService;
using GameScripts.Services.UIService;
using GameScripts.StoryNotes;
using UnityEngine;

namespace GameScripts.Players;

public class PlayerStoryNotes : MonoBehaviour, IInjectable
{
	private IPlayerProgressService playerProgressService;

	private IInputService inputService;

	private IUIService uiService;

	private IAudioService audioService;

	private ICameraService cameraService;

	private GameStateMachine gameStateMachine;

	private StoryNotesConfig config;

	private PlayerHands hands;

	private int shownExtraNote = -1;

	private Action m_OnNoteRead;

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

	private bool CanBringUpNote
	{
		get
		{
			//IL_02fc: Expected I4, but got Obj
			//IL_0062: Expected Obj, but got I
			//IL_00d6: Expected Obj, but got I
			//IL_0245: Expected I, but got Obj
			//IL_024d: Expected I, but got Obj
			//IL_025d: Expected Obj, but got I
			//IL_0299: Expected Obj, but got I
			//IL_02be: Expected Obj, but got I4
			if (playerProgressService != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
				object obj = default;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v5+50]");
					if ((nint)0 != 0)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ rax_v5+50]");
						if (((StoryNotesData)0).HasUnreadNote)
						{
							goto IL_00f7;
						}
						if (playerProgressService != null)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
							object obj2 = default;
							if (obj2 != null)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v26+50]");
								if ((nint)0 != 0)
								{
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v76 @ rax_v26+50]");
									int unreadExtraNote = ((StoryNotesData)0).UnreadExtraNote;
									if (unreadExtraNote >= 0)
									{
										goto IL_00f7;
									}
									goto IL_02e8;
								}
							}
						}
					}
				}
			}
			goto IL_02ee;
			IL_02ee:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
			IL_02e8:
			return false;
			IL_00f7:
			PlayerHands playerHands = hands;
			GameStateMachine gameStateMachine;
			IState state2;
			IState state3;
			if ((object)hands != null)
			{
				if (!(playerHands.heldTicket == null))
				{
					goto IL_02e8;
				}
				PlayerHands playerHands2 = hands;
				if ((object)hands != null)
				{
					if (playerHands2.IsHoldingNote__BackingField)
					{
						goto IL_02e8;
					}
					if (inputService != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
						object obj3 = default;
						if (obj3 == null)
						{
							goto IL_02e8;
						}
						gameStateMachine = this.gameStateMachine;
						if ((object)this.gameStateMachine != null)
						{
							IState state = gameStateMachine.CurrentState__BackingField;
							bool flag = gameStateMachine.CurrentState__BackingField == null;
							state2 = null;
							if (flag)
							{
								goto IL_0325;
							}
							nint num = (nint)typeof(LevelLoopState);
							nint num2 = (nint)state;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ r9_v2 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
							object obj4 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v371 @ r10_v2 (Il2CppClass<GameScripts.Core.States.IState>)+128]");
							nint num3 = 0;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ r9_v2 (Il2CppClass<GameScripts.Core.States.LevelLoopState>)+128]");
							if (num3 >= 0)
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v371 @ r10_v2 (Il2CppClass<GameScripts.Core.States.IState>)+A8]");
								object obj5 = 0;
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v410 @ rax_v21+FFFFFFF8+v372 @ rax_v17*8]");
								bool flag2 = 0 == (nint)typeof(LevelLoopState);
								state3 = (IState)1;
								if (flag2)
								{
									goto IL_0344;
								}
							}
							state3 = null;
							goto IL_0344;
						}
					}
				}
			}
			goto IL_02ee;
			IL_0344:
			bool flag3 = state3 == null;
			state2 = null;
			if (!flag3)
			{
				state2 = gameStateMachine.CurrentState__BackingField;
			}
			goto IL_0325;
			IL_0325:
			bool flag4 = state2 == null;
			return !flag4;
		}
	}

	public event Action OnNoteRead
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnNoteRead;
			while (true)
			{
				Delegate obj2 = Delegate.Combine(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnNoteRead;
				Delegate obj4;
				if ((object)obj == this.m_OnNoteRead)
				{
					this.m_OnNoteRead = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnNoteRead;
				}
				object obj5 = this + 104;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
		remove
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnNoteRead;
			while (true)
			{
				Delegate obj2 = Delegate.Remove(obj, value);
				bool flag = (object)obj2 == null;
				Delegate obj3 = null;
				if (!flag)
				{
					bool flag2 = (object)obj2.GetType() != typeof(Action);
					obj3 = null;
					if (!flag2)
					{
						obj3 = obj2;
					}
					if ((object)obj3 == null)
					{
						break;
					}
				}
				bool flag3 = (object)obj == this.m_OnNoteRead;
				Delegate obj4;
				if ((object)obj == this.m_OnNoteRead)
				{
					this.m_OnNoteRead = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnNoteRead;
				}
				object obj5 = this + 104;
				if (!flag3)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj = obj4;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		}
	}

	private void Construct(IPlayerProgressService playerProgressService, IInputService inputService, IUIService uiService, IAudioService audioService, ICameraService cameraService, GameStateMachine gameStateMachine, IConfigsProvider configsProvider)
	{
		//IL_00d3: Expected Obj, but got I
		//IL_0073: Expected Obj, but got I
		//IL_007c: Expected Obj, but got I4
		//IL_011b: Expected Obj, but got I
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		this.playerProgressService = playerProgressService;
		this.inputService = inputService;
		this.uiService = uiService;
		IAudioService audioService2 = default;
		this.audioService = audioService2;
		ICameraService cameraService2 = default;
		this.cameraService = cameraService2;
		GameStateMachine gameStateMachine2 = default;
		this.gameStateMachine = gameStateMachine2;
		nint num = 0;
		object obj2 = default;
		object obj = obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v1+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00b3;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v1+90]");
		object obj3 = 0;
		object obj4 = 0;
		while (true)
		{
			object obj5 = obj4 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r8_v5+v86 @ rcx_v16*8]");
			if ((nint)0 == 0)
			{
				break;
			}
			obj4++;
			object obj6 = obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ r10_v1+126]");
			if ((nint)obj6 < 0)
			{
				continue;
			}
			goto IL_00b3;
		}
		object obj7 = obj4 + obj4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v81 @ r8_v5+8+v139 @ rdx_v14*8]");
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rdi_v2 (Il2CppMethodInfo)+50]");
		object obj8 = num2 + 0;
		object obj9 = obj8 + 19;
		object obj10 = obj9 << 4;
		object obj11 = obj10 + obj;
		goto IL_00c2;
		IL_00b3:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00c2;
		IL_00c2:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ rax_v10+8]");
		StoryNotesConfig storyNotesConfig = ((IConfigsProvider)0).GetConfig<StoryNotesConfig>();
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v156 @ rax_v11 (GameScripts.StoryNotes.StoryNotesConfig)+8] (should have been resolved before IL gen)");
		StoryNotesConfig storyNotesConfig2 = default;
		config = storyNotesConfig2;
	}

	private void Awake()
	{
		PlayerHands component = GetComponent<PlayerHands>();
		hands = component;
	}

	private void OnEnable()
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected Obj, but got Unknown
		//IL_0153: Expected I, but got Obj
		PlayerHands playerHands = hands;
		Action b = ReadShownNote;
		if ((object)hands == null)
		{
			NullReferenceException ex = new NullReferenceException();
			object obj = this;
			nint num = 0;
		}
		else
		{
			Delegate obj2 = playerHands.OnNotePutAway;
			while (true)
			{
				Delegate obj3 = Delegate.Combine(obj2, b);
				bool flag = (object)obj3 == null;
				Delegate obj4 = null;
				if (!flag)
				{
					bool flag2 = (object)obj3.GetType() != typeof(Action);
					obj4 = null;
					if (!flag2)
					{
						obj4 = obj3;
					}
					bool flag3 = (object)obj4 == null;
					object obj = typeof(Action);
					nint num = unchecked((nint)null);
					NullReferenceException ex = (NullReferenceException)(object)obj3;
					if (flag3)
					{
						break;
					}
				}
				bool flag4 = (object)obj2 == playerHands.OnNotePutAway;
				Delegate obj5;
				if ((object)obj2 == playerHands.OnNotePutAway)
				{
					playerHands.OnNotePutAway = (Action)obj4;
					obj5 = obj2;
				}
				else
				{
					obj5 = playerHands.OnNotePutAway;
				}
				object obj6 = hands + 384;
				if (!flag4)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
					obj2 = obj5;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				return;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
	}

	private void OnDisable()
	{
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected Obj, but got Unknown
		//IL_022c: Expected I, but got Obj
		//IL_00d4: Expected I, but got Obj
		//IL_0150: Expected I, but got Obj
		//IL_017f: Expected I, but got Obj
		//IL_019e: Expected Obj, but got I
		PlayerHands playerHands = hands;
		Action value = ReadShownNote;
		bool flag = (object)hands == null;
		object obj = this;
		nint num = 0;
		if (flag)
		{
			goto IL_01a4;
		}
		Delegate obj2 = playerHands.OnNotePutAway;
		NullReferenceException ex;
		while (true)
		{
			Delegate obj3 = Delegate.Remove(obj2, value);
			bool flag2 = (object)obj3 == null;
			Delegate obj4 = null;
			if (!flag2)
			{
				bool flag3 = (object)obj3.GetType() != typeof(Action);
				obj4 = null;
				if (!flag3)
				{
					obj4 = obj3;
				}
				bool flag4 = (object)obj4 == null;
				obj = typeof(Action);
				num = unchecked((nint)null);
				ex = (NullReferenceException)(object)obj3;
				if (flag4)
				{
					break;
				}
			}
			bool flag5 = (object)obj2 == playerHands.OnNotePutAway;
			Delegate obj5;
			if ((object)obj2 == playerHands.OnNotePutAway)
			{
				playerHands.OnNotePutAway = (Action)obj4;
				obj5 = obj2;
			}
			else
			{
				obj5 = playerHands.OnNotePutAway;
			}
			object obj6 = hands + 384;
			if (!flag5)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
				obj2 = obj5;
				continue;
			}
			goto IL_00c0;
		}
		goto IL_0293;
		IL_01a4:
		ex = new NullReferenceException();
		goto IL_0293;
		IL_0293:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @18031EE50");
		return;
		IL_00c0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180335750");
		num = (nint)uiService;
		bool flag6 = uiService == null;
		obj = typeof(Action);
		if (!flag6)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			UnityEngine.Object obj7 = default;
			if (!(obj7 != null))
			{
				return;
			}
			bool flag7 = (object)obj7 == null;
			obj = null;
			num = unchecked((nint)null);
			if (!flag7)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ rax_v14 (UnityEngine.Object)+B0]");
				bool flag8 = (nint)0 == 0;
				obj = null;
				num = unchecked((nint)null);
				if (!flag8)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v272 @ rax_v14 (UnityEngine.Object)+B0]");
					((StoryNoteView)0).HideNow();
					return;
				}
			}
		}
		goto IL_01a4;
	}

	private void Update()
	{
		if (CanBringUpNote)
		{
			BringUpNextUnreadNote();
		}
	}

	private void BringUpNextUnreadNote()
	{
		//IL_0102: Expected Obj, but got I
		//IL_012c: Expected I4, but got I8
		//IL_0156: Expected Obj, but got I
		//IL_01fd: Expected Obj, but got I
		//IL_022c: Expected Obj, but got I
		//IL_0243: Expected I, but got Obj
		//IL_027b: Expected Obj, but got I
		//IL_0360: Expected Obj, but got I4
		//IL_02f1: Expected Obj, but got I4
		//IL_0307: Expected Obj, but got I
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected Obj, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Expected Obj, but got Unknown
		PlayerHands playerHands = hands;
		hands.ForgetAimedTarget();
		if ((object)playerHands.scratchedFoilPanel != null)
		{
			playerHands.scratchedFoilPanel = null;
			playerHands.scratchTool.StopScratching();
		}
		playerHands.isDroppingFromPocket = false;
		playerHands.IsHoldingNote__BackingField = true;
		PlayerMovement movement = playerHands.player.Movement;
		movement.IsMoveInputEnabled__BackingField = false;
		PlayerLook look = playerHands.player.Look;
		look.IsLookInputEnabled__BackingField = false;
		playerHands.depthOfField.Show(hands);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ rax_v10+50]");
		int num;
		if (((StoryNotesData)0).HasUnreadNote)
		{
			num = -1;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ rax_v37+50]");
			num = ((StoryNotesData)0).UnreadExtraNote;
		}
		shownExtraNote = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		StoryNotesConfig storyNotesConfig = config;
		if (shownExtraNote >= 0)
		{
			List<StoryNoteConfig> list = storyNotesConfig.ExtraNotes__BackingField;
			int num2 = shownExtraNote;
		}
		else
		{
			List<StoryNoteConfig> list = storyNotesConfig.Notes__BackingField;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rax_v33+50]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v101 @ rax_v34+14]");
			int num2 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180BF2360");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ rax_v13+B0]");
		StoryNoteConfig note = default;
		((StoryNoteView)0).Show(note);
		IAudioService audioService = this.audioService;
		nint num3 = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v519 @ r9_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_02bb;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v519 @ r9_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj2 = 0;
		bool flag = false;
		while (true)
		{
			object obj3 = (flag ? 1 : 0) + (flag ? 1 : 0);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v533 @ r8_v14+v538 @ rax_v25*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			flag = (byte)((flag ? 1u : 0u) + 1u) != 0;
			bool flag2 = flag;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v519 @ r9_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)(flag2 ? 1 : 0) < (nint)0)
			{
				continue;
			}
			goto IL_02bb;
		}
		object obj4 = (flag ? 1 : 0) + (flag ? 1 : 0);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v533 @ r8_v14+8+v592 @ rcx_v22*8]");
		object obj5 = (nint)0 + (nint)8;
		object obj6 = obj5 + 19;
		object obj7 = obj6 << 4;
		object obj8 = obj7 + num3;
		goto IL_02ca;
		IL_02ca:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v589 @ rax_v17] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		return;
		IL_02bb:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_02ca;
	}

	private void ReadShownNote()
	{
		//IL_0025: Expected Obj, but got I
		//IL_003c: Expected I, but got Obj
		//IL_0074: Expected Obj, but got I
		//IL_007d: Expected Obj, but got I4
		//IL_018d: Expected Obj, but got I
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_01e6: Expected Obj, but got I
		//IL_01f5: Expected I4, but got I8
		//IL_0123: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ rax_v4+B0]");
		((StoryNoteView)0).Hide();
		IAudioService audioService = this.audioService;
		nint num = (nint)audioService;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
		if ((nint)0 >= (nint)0)
		{
			goto IL_00b4;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+90]");
		object obj = 0;
		object obj2 = 0;
		while (true)
		{
			object obj3 = obj2 + obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ r8_v13+v287 @ rax_v29*8]");
			if (0 == (nint)typeof(IAudioService))
			{
				break;
			}
			obj2++;
			object obj4 = obj2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ r10_v2 (Il2CppClass<GameScripts.Services.AudioService.IAudioService>)+126]");
			if ((nint)obj4 < 0)
			{
				continue;
			}
			goto IL_00b4;
		}
		object obj5 = obj2 + obj2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v284 @ r8_v13+8+v345 @ rcx_v28*8]");
		object obj6 = (nint)0 + (nint)8;
		object obj7 = obj6 + 19;
		object obj8 = obj7 << 4;
		object obj9 = obj8 + num;
		goto IL_00c3;
		IL_00b4:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180328060");
		goto IL_00c3;
		IL_00c3:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: [v342 @ rax_v6] (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001E50");
		if (shownExtraNote < 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ rax_v18+50]");
			((StoryNotesData)0).ReadNext();
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
			Action onNoteRead = this.m_OnNoteRead;
			if (this.m_OnNoteRead != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v422.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v80 @ rax_v12+50]");
			((StoryNotesData)0).ReadExtraNote(shownExtraNote);
			shownExtraNote = -1;
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
		}
	}

	private void ReadShownExtraNote()
	{
		//IL_002b: Expected Obj, but got I
		//IL_003a: Expected I4, but got I8
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180001EE0");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v55 @ rax_v5+50]");
		((StoryNotesData)0).ReadExtraNote(shownExtraNote);
		shownExtraNote = -1;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @180002920");
	}

	public PlayerStoryNotes()
	{
		//IL_000f: Expected I4, but got I8
	}
}
