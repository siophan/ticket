using Cpp2ILInjected;
using GameScripts.Services.ConfigsProvider;
using UnityEngine;

namespace GameScripts.TicketTiers;

public class HeightLuckConfig : ScriptableObject, IConfig
{
	private float StartHeight__BackingField = 4f;

	private float TopHeight__BackingField = 25f;

	private float LuckAtTop__BackingField = 5f;

	public float StartHeight
	{
		get
		{
			return StartHeight__BackingField;
		}
		private set
		{
			StartHeight__BackingField = value;
		}
	}

	public float TopHeight
	{
		get
		{
			return TopHeight__BackingField;
		}
		private set
		{
			TopHeight__BackingField = value;
		}
	}

	public float LuckAtTop
	{
		get
		{
			return LuckAtTop__BackingField;
		}
		private set
		{
			LuckAtTop__BackingField = value;
		}
	}

	public float GetLuck(float height)
	{
		//IL_0080: Invalid comparison between I4 and F4
		//IL_008f: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"jp short 0000000180660F1Ah\"");
		if (StartHeight__BackingField == TopHeight__BackingField)
		{
			return 0f * LuckAtTop__BackingField;
		}
		float num = TopHeight__BackingField - StartHeight__BackingField;
		float num2 = height - StartHeight__BackingField;
		float num3 = num2 / num;
		bool flag = 0f > num3;
		float num4 = 0f;
		if (!flag)
		{
			bool flag2 = !(1f > num3);
			num4 = 1f;
			if (!flag2)
			{
				num4 = num3;
			}
		}
		return num4 * LuckAtTop__BackingField;
	}
}
