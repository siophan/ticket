using UnityEngine;

namespace GameScripts.TicketPiles;

public class TicketPileCoreLining : MonoBehaviour
{
	public PileTicket[] CardVariants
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

	public float Spacing
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.18f;

	public float Inset
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.2f;

	public float TiltRange
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 12f;

	public int Seed
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 1;

	public unsafe void Lower(float distance)
	{
		//IL_001f: Expected VT, but got Ref
		Transform transform = base.transform;
		object obj = default;
		transform.localPosition = (Vector3)(&obj);
	}
}
