using System;
using GameScripts.Owners;

namespace GameScripts.Vaults;

[Serializable]
public class CodeFragmentData
{
	private bool IsHandedOut__BackingField;

	private bool IsFound__BackingField;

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

	public string Digits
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

	public int CodePosition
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

	public int HandOutScan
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

	public bool IsHandedOut
	{
		get
		{
			return IsHandedOut__BackingField;
		}
		private set
		{
			IsHandedOut__BackingField = value;
		}
	}

	public bool IsFound
	{
		get
		{
			return IsFound__BackingField;
		}
		private set
		{
			IsFound__BackingField = value;
		}
	}

	public CodeFragmentData(OwnerId owner, string digits, int codePosition, int handOutScan)
	{
		Owner__BackingField = owner;
		Digits__BackingField = digits;
		CodePosition__BackingField = codePosition;
		int num = default;
		HandOutScan__BackingField = num;
	}

	public void HandOut()
	{
		IsHandedOut__BackingField = true;
	}

	public void Find()
	{
		IsFound__BackingField = true;
	}
}
