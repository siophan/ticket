using System;
using Cpp2ILInjected;
using GameScripts.Endings;
using GameScripts.Owners;
using GameScripts.TicketRooms;
using UnityEngine;

namespace GameScripts.Levels;

public class Level : MonoBehaviour
{
	private AmbientParticleField[] ambientParticleFields;

	private OwnerPortrait[] portraits;

	private LevelConfig Config__BackingField;

	private bool IsInitialized__BackingField;

	private Action m_OnInitialized;

	public TicketRoom Room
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

	public VaultEnding VaultEnding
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

	public LevelConfig Config
	{
		get
		{
			return Config__BackingField;
		}
		private set
		{
			Config__BackingField = value;
		}
	}

	public bool IsInitialized
	{
		get
		{
			return IsInitialized__BackingField;
		}
		private set
		{
			IsInitialized__BackingField = value;
		}
	}

	public event Action OnInitialized
	{
		add
		{
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Expected Obj, but got Unknown
			Delegate obj = this.m_OnInitialized;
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
				bool flag3 = (object)obj == this.m_OnInitialized;
				Delegate obj4;
				if ((object)obj == this.m_OnInitialized)
				{
					this.m_OnInitialized = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnInitialized;
				}
				object obj5 = this + 80;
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
			Delegate obj = this.m_OnInitialized;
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
				bool flag3 = (object)obj == this.m_OnInitialized;
				Delegate obj4;
				if ((object)obj == this.m_OnInitialized)
				{
					this.m_OnInitialized = (Action)obj3;
					obj4 = obj;
				}
				else
				{
					obj4 = this.m_OnInitialized;
				}
				object obj5 = this + 80;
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

	public void SetConfig(LevelConfig config)
	{
		Config__BackingField = config;
	}

	public OwnerPortrait GetPortrait(OwnerId owner)
	{
		//IL_000e: Expected Obj, but got I4
		//IL_0017: Expected Obj, but got I4
		//IL_0020: Expected Obj, but got I4
		//IL_00c6: Expected I4, but got Obj
		//IL_0056: Expected Obj, but got I
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		OwnerPortrait[] array = portraits;
		object obj = 0;
		object obj2 = 0;
		object obj3 = 32;
		object obj4 = default;
		while (true)
		{
			if ((nint)obj < array.Length)
			{
				if ((nint)obj2 >= array.Length)
				{
					break;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v32 @ r9_v1 (GameScripts.Owners.OwnerPortrait[])+v53 @ rcx_v5]");
				OwnerPortrait ownerPortrait = (OwnerPortrait)0;
				if (ownerPortrait.owner != owner)
				{
					obj2++;
					obj3 += 8;
					obj = obj2;
					continue;
				}
				return array[obj2];
			}
			string arg = name;
			object arg2 = (OwnerId)obj4;
			string message = $"{arg} has no portrait of the {arg2} owner among its portraits.";
			Debug.LogError(message, this);
			return null;
		}
		return (OwnerPortrait)(object)new IndexOutOfRangeException();
	}

	public void Initialize()
	{
		//IL_0045: Expected Obj, but got I4
		//IL_004e: Expected Obj, but got I4
		//IL_0057: Expected Obj, but got I4
		//IL_0150: Expected Obj, but got I
		//IL_008f: Expected Obj, but got I
		//IL_00b7: Expected Obj, but got I
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Obj, but got Unknown
		if (!IsInitialized__BackingField)
		{
			AmbientParticleField[] array = ambientParticleFields;
			IsInitialized__BackingField = true;
			object obj = 32;
			object obj2 = 0;
			object obj3 = 0;
			while ((nint)obj2 < array.Length)
			{
				AmbientParticleField[] array2 = ambientParticleFields;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ r14_v5+v107 @ rax_v11 (GameScripts.Levels.AmbientParticleField[])]");
				GameObject gameObject = ((Component)0).gameObject;
				gameObject.SetActive(value: true);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ r14_v5+v107 @ rax_v11 (GameScripts.Levels.AmbientParticleField[])]");
				ParticleSystemRenderer component = ((Component)0).GetComponent<ParticleSystemRenderer>();
				component.enabled = true;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v95 @ r14_v5+v107 @ rax_v11 (GameScripts.Levels.AmbientParticleField[])]");
				ParticleSystem component2 = ((Component)0).GetComponent<ParticleSystem>();
				component2.Play(withChildren: false);
				array = ambientParticleFields;
				obj3++;
				obj += 8;
				obj2 = obj3;
			}
			Action onInitialized = this.m_OnInitialized;
			if (this.m_OnInitialized != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v253.invoke_impl (System.IntPtr) (should have been resolved before IL gen)");
			}
		}
	}

	public Level()
	{
		//IL_0020: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		nint num = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ rcx_v4 (Il2CppClass<System.EmptyArray`1<GameScripts.Levels.AmbientParticleField>>)+98]");
		ambientParticleFields = (AmbientParticleField[])0;
		nint num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v100 @ rcx_v8 (Il2CppClass<System.EmptyArray`1<GameScripts.Owners.OwnerPortrait>>)+98]");
		portraits = (OwnerPortrait[])0;
		base._002Ector();
	}
}
