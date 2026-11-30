using UnityEngine;

namespace GameScripts.TicketPiles;

public class TicketPilePour : MonoBehaviour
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

	public int CardCount
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 100;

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

	public TicketPileSpread Spread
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

	public bool IsRound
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

	public float DropHeight
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.3f;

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
	} = 45f;

	public float Spin
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 180f;

	public float FaceGap
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.005f;

	public float EdgeGap
	{
		get
		{
			return field;
		}
		private set
		{
			field = value;
		}
	} = 0.015f;

	public float Grip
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

	private unsafe void OnDrawGizmos()
	{
		//IL_0025: Expected VT, but got Ref
		//IL_0034: Expected VT, but got Ref
		//IL_0041: Expected VT, but got Ref
		//IL_0041: Expected VT, but got Ref
		Transform transform = base.transform;
		Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
		object obj = default;
		Gizmos.matrix = (Matrix4x4)(&obj);
		object obj2 = default;
		Gizmos.color = (Color)(&obj2);
		object obj3 = default;
		Gizmos.DrawWireCube((Vector3)(&obj2), (Vector3)(&obj3));
	}
}
