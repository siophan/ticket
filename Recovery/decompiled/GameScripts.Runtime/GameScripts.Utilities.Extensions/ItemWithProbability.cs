using Cpp2ILInjected;

namespace GameScripts.Utilities.Extensions;

public class ItemWithProbability<T> : IRandom
{
	public T Item
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	public float Probability
	{
		get
		{
			//IL_000d: Expected F4, but got I
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ rcx (GameScripts.Utilities.Extensions.ItemWithProbability`1<T>)+14]");
			return 0f;
		}
		set
		{
		}
	}

	public ItemWithProbability(T item, float probability)
	{
		Item__BackingField = item;
	}
}
